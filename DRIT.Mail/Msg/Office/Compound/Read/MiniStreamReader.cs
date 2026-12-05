using System;
using System.Collections.Generic;
using System.IO;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Reads the mini stream data and resolves stream data for entries
    /// whose size is below the mini stream cutoff (4096 bytes).
    /// </summary>
    internal sealed class MiniStreamReader
    {
        private readonly Stream _stream;
        private readonly HeaderModel _header;
        private readonly int[] _fat;
        private readonly int[]? _miniFat;
        private readonly IReadOnlyList<DirectoryEntryModel> _directoryEntries;

        private byte[]? _cachedMiniStreamData;
        private bool _miniStreamRead;

        internal MiniStreamReader(
            Stream stream,
            HeaderModel header,
            int[] fat,
            int[]? miniFat,
            IReadOnlyList<DirectoryEntryModel> directoryEntries)
        {
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
            _header = header ?? throw new ArgumentNullException(nameof(header));
            _fat = fat ?? throw new ArgumentNullException(nameof(fat));
            _miniFat = miniFat;
            _directoryEntries = directoryEntries ?? throw new ArgumentNullException(nameof(directoryEntries));
        }

        /// <summary>
        /// Reads the raw mini stream data from the compound file.
        /// The mini stream location and size come from the root directory entry (index 0).
        /// Returns null if no mini stream exists.
        /// </summary>
        internal byte[]? ReadMiniStream()
        {
            if (_directoryEntries.Count == 0)
                return null;

            DirectoryEntryModel rootEntry = _directoryEntries[0];
            if (!rootEntry.IsRoot)
                return null;

            int startingSector = rootEntry.StartingSector;
            long streamSize = rootEntry.StreamSize;

            if (startingSector == SidConstants.NOSTREAM || startingSector == SidConstants.ENDOFCHAIN || streamSize <= 0)
                return null;

            // Follow the FAT chain for the mini stream
            var chainResolver = new ChainResolver(_fat, _fat.Length);
            List<int> chain = chainResolver.TraverseChain(startingSector);

            int sectorSize = _header.SectorSize;
            var data = new byte[chain.Count * sectorSize];

            for (int i = 0; i < chain.Count; i++)
            {
                long sectorOffset = SectorMath.SectorOffset(chain[i], _header.Version);
                byte[] sectorData = SectorReader.Read(_stream, sectorOffset, sectorSize);
                Buffer.BlockCopy(sectorData, 0, data, i * sectorSize, sectorSize);
            }

            // Trim to actual stream size
            if (data.Length > streamSize)
            {
                var trimmed = new byte[streamSize];
                Buffer.BlockCopy(data, 0, trimmed, 0, (int)streamSize);
                return trimmed;
            }

            return data;
        }

        /// <summary>
        /// Determines whether a stream should use the mini stream based on its size.
        /// </summary>
        /// <param name="streamSize">The stream size used by the operation.</param>
        internal static bool UsesMiniStream(long streamSize)
        {
            return streamSize > 0 && streamSize < SectorMath.MiniStreamCutoff;
        }

        /// <summary>
        /// Reads stream data for a given directory entry.
        /// Automatically selects mini stream or regular FAT chain based on stream size.
        /// A file that has no mini stream at all has the small streams in regular sectors.
        /// </summary>
        /// <param name="entry">The entry to process.</param>
        internal byte[] ReadStreamData(DirectoryEntryModel entry)
        {
            if (entry == null)
                throw new ArgumentNullException(nameof(entry));

            long streamSize = entry.StreamSize;
            if (streamSize == 0)
                return Array.Empty<byte>();

            if (UsesMiniStream(streamSize) && _miniFat != null && GetMiniStream() != null)
                return ReadMiniStreamData(entry);

            return ReadRegularStreamData(entry);
        }

        private byte[]? GetMiniStream()
        {
            // The mini stream is read once: every small stream is cut out of it.
            if (!_miniStreamRead)
            {
                _cachedMiniStreamData = ReadMiniStream();
                _miniStreamRead = true;
            }

            return _cachedMiniStreamData;
        }

        /// <summary>
        /// Reads stream data from the mini stream using the Mini FAT chain.
        /// </summary>
        /// <param name="entry">The entry to process.</param>
        private byte[] ReadMiniStreamData(DirectoryEntryModel entry)
        {
            byte[] miniStream = GetMiniStream() ?? throw new CompoundException(
                CompoundErrorCode.InvalidMiniFat,
                "Failed to read mini stream data.");

            int startingSector = entry.StartingSector;
            if (startingSector == SidConstants.NOSTREAM || startingSector == SidConstants.ENDOFCHAIN)
                return Array.Empty<byte>();

            // Traverse the Mini FAT chain
            var chainResolver = new ChainResolver(_miniFat!, _miniFat!.Length);
            List<int> chain = chainResolver.TraverseChain(startingSector);

            int miniSectorSize = SectorMath.MiniSectorSize;
            long streamSize = entry.StreamSize;

            if (streamSize < 0 || streamSize > int.MaxValue)
                throw new CompoundException(
                    CompoundErrorCode.FileTooLarge,
                    "The stream has " + streamSize + " bytes, which is more than can be read into memory.");

            // The chain has to hold the stream, which is checked before the bytes are allocated for it.
            if ((long)chain.Count * miniSectorSize < streamSize)
                throw new CompoundException(
                    CompoundErrorCode.ChainTerminationError,
                    "The chain of the stream has " + chain.Count + " mini sectors, too few for the " + streamSize + " bytes that the stream has.");

            var data = new byte[(int)streamSize];
            long bytesRemaining = streamSize;
            int destOffset = 0;

            for (int i = 0; i < chain.Count && bytesRemaining > 0; i++)
            {
                long miniSectorOffset = SectorMath.MiniSectorOffset(chain[i]);
                int bytesToCopy = (int)Math.Min(miniSectorSize, bytesRemaining);
                if (miniSectorOffset + bytesToCopy > miniStream.Length)
                    throw new CompoundException(
                        CompoundErrorCode.SectorOutOfRange,
                        "The mini sector " + chain[i] + " is not in the mini stream, which has " + miniStream.Length + " bytes.");

                Buffer.BlockCopy(miniStream, (int)miniSectorOffset, data, destOffset, bytesToCopy);
                destOffset += bytesToCopy;
                bytesRemaining -= bytesToCopy;
            }

            return data;
        }

        /// <summary>
        /// Reads stream data from regular FAT sectors.
        /// </summary>
        /// <param name="entry">The entry to process.</param>
        private byte[] ReadRegularStreamData(DirectoryEntryModel entry)
        {
            int startingSector = entry.StartingSector;
            if (startingSector == SidConstants.NOSTREAM || startingSector == SidConstants.ENDOFCHAIN)
                return Array.Empty<byte>();

            var chainResolver = new ChainResolver(_fat, _fat.Length);
            List<int> chain = chainResolver.TraverseChain(startingSector);

            int sectorSize = _header.SectorSize;
            long streamSize = entry.StreamSize;

            if (streamSize < 0 || streamSize > int.MaxValue)
                throw new CompoundException(
                    CompoundErrorCode.FileTooLarge,
                    "The stream has " + streamSize + " bytes, which is more than can be read into memory.");

            // The chain has to hold the stream, which is checked before the bytes are allocated for it (a size that the
            // file cannot have is not allocated).
            if ((long)chain.Count * sectorSize < streamSize)
                throw new CompoundException(
                    CompoundErrorCode.ChainTerminationError,
                    "The chain of the stream has " + chain.Count + " sectors, too few for the " + streamSize + " bytes that the stream has.");

            var data = new byte[(int)streamSize];
            long bytesRemaining = streamSize;
            int destOffset = 0;

            for (int i = 0; i < chain.Count && bytesRemaining > 0; i++)
            {
                long sectorOffset = SectorMath.SectorOffset(chain[i], _header.Version);
                byte[] sectorData = SectorReader.Read(_stream, sectorOffset, sectorSize);

                int bytesToCopy = (int)Math.Min(sectorSize, bytesRemaining);
                Buffer.BlockCopy(sectorData, 0, data, destOffset, bytesToCopy);
                destOffset += bytesToCopy;
                bytesRemaining -= bytesToCopy;
            }

            return data;
        }
    }
}
