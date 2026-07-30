using System;
using System.Collections.Generic;
using System.IO;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Reads the mini stream data and resolves stream data for entries
    /// whose size is at or below the mini stream cutoff (4096 bytes).
    /// </summary>
    internal sealed class MiniStreamReader
    {
        private readonly Stream _stream;
        private readonly HeaderModel _header;
        private readonly int[] _fat;
        private readonly int[]? _miniFat;
        private readonly IReadOnlyList<DirectoryEntryModel> _directoryEntries;

        private byte[]? _cachedMiniStreamData;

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

            if (startingSector == SidConstants.NOSTREAM || streamSize <= 0)
                return null;

            // Follow the FAT chain for the mini stream
            var chainResolver = new ChainResolver(_fat, _fat.Length);
            List<int> chain = chainResolver.TraverseChain(startingSector);

            int sectorSize = _header.SectorSize;
            var data = new byte[chain.Count * sectorSize];

            for (int i = 0; i < chain.Count; i++)
            {
                long sectorOffset = SectorMath.SectorOffset(chain[i], _header.Version);
                _stream.Position = sectorOffset;
                byte[] sectorData = _stream.ReadExact(sectorSize);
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
        internal static bool UsesMiniStream(long streamSize)
        {
            return streamSize > 0 && streamSize < SectorMath.MiniStreamCutoff;
        }

        /// <summary>
        /// Reads stream data for a given directory entry.
        /// Automatically selects mini stream or regular FAT chain based on stream size.
        /// Falls back to regular FAT if mini stream is not available.
        /// </summary>
        internal byte[] ReadStreamData(DirectoryEntryModel entry)
        {
            if (entry == null)
                throw new ArgumentNullException(nameof(entry));

            long streamSize = entry.StreamSize;
            if (streamSize == 0)
                return Array.Empty<byte>();

            if (UsesMiniStream(streamSize) && _miniFat != null)
            {
                try
                {
                    return ReadMiniStreamData(entry);
                }
                catch (CompoundException)
                {
                    // Mini stream unavailable — fall back to regular FAT chain.
                    // Some files have a Mini FAT header but no actual mini stream data.
                }
            }

            return ReadRegularStreamData(entry);
        }

        /// <summary>
        /// Reads stream data from the mini stream using the Mini FAT chain.
        /// </summary>
        private byte[] ReadMiniStreamData(DirectoryEntryModel entry)
        {
            if (_miniFat == null)
                throw new CompoundException(
                    CompoundErrorCode.InvalidMiniFat,
                    "Mini FAT is null but stream requires mini stream access.");

            // Ensure mini stream data is loaded
            if (_cachedMiniStreamData == null)
            {
                _cachedMiniStreamData = ReadMiniStream()
                    ?? throw new CompoundException(
                        CompoundErrorCode.InvalidMiniFat,
                        "Failed to read mini stream data.");
            }

            int startingSector = entry.StartingSector;
            if (startingSector == SidConstants.NOSTREAM)
                return Array.Empty<byte>();

            // Traverse the Mini FAT chain
            var chainResolver = new ChainResolver(_miniFat, _miniFat.Length);
            List<int> chain = chainResolver.TraverseChain(startingSector);

            int miniSectorSize = SectorMath.MiniSectorSize;
            long streamSize = entry.StreamSize;

            // Guard against corrupted or unreasonable stream sizes that would
            // cause an OverflowException when allocating the buffer.
            if (streamSize < 0 || streamSize > int.MaxValue)
                return Array.Empty<byte>();

            var data = new byte[(int)streamSize];
            long bytesRemaining = streamSize;
            int destOffset = 0;

            for (int i = 0; i < chain.Count && bytesRemaining > 0; i++)
            {
                int miniSectorIndex = chain[i];
                long miniSectorOffset = SectorMath.MiniSectorOffset(miniSectorIndex);

                if (miniSectorOffset >= _cachedMiniStreamData.Length)
                    break;

                int bytesToCopy = (int)Math.Min(miniSectorSize, bytesRemaining);
                int srcOffset = (int)miniSectorOffset;

                if (srcOffset + bytesToCopy > _cachedMiniStreamData.Length)
                    bytesToCopy = _cachedMiniStreamData.Length - srcOffset;

                if (bytesToCopy <= 0)
                    break;

                Buffer.BlockCopy(_cachedMiniStreamData, srcOffset, data, destOffset, bytesToCopy);
                destOffset += bytesToCopy;
                bytesRemaining -= bytesToCopy;
            }

            return data;
        }

        /// <summary>
        /// Reads stream data from regular FAT sectors.
        /// </summary>
        private byte[] ReadRegularStreamData(DirectoryEntryModel entry)
        {
            int startingSector = entry.StartingSector;
            if (startingSector == SidConstants.NOSTREAM)
                return Array.Empty<byte>();

            var chainResolver = new ChainResolver(_fat, _fat.Length);
            List<int> chain = chainResolver.TraverseChain(startingSector);

            int sectorSize = _header.SectorSize;
            long streamSize = entry.StreamSize;

            // Guard against corrupted or unreasonable stream sizes that would
            // cause an OverflowException when allocating the buffer.
            if (streamSize < 0 || streamSize > int.MaxValue)
                return Array.Empty<byte>();

            var data = new byte[(int)streamSize];
            long bytesRemaining = streamSize;
            int destOffset = 0;

            for (int i = 0; i < chain.Count && bytesRemaining > 0; i++)
            {
                long sectorOffset = SectorMath.SectorOffset(chain[i], _header.Version);
                if (_stream.CanSeek)
                    _stream.Position = sectorOffset;
                byte[] sectorData = _stream.ReadExact(sectorSize);

                int bytesToCopy = (int)Math.Min(sectorSize, bytesRemaining);
                Buffer.BlockCopy(sectorData, 0, data, destOffset, bytesToCopy);
                destOffset += bytesToCopy;
                bytesRemaining -= bytesToCopy;
            }

            return data;
        }
    }
}