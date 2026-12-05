using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Reads and parses directory entries from the directory stream of a compound file.
    /// Each directory entry is exactly 128 bytes.
    /// </summary>
    internal sealed class DirectoryEntryReader
    {
        private readonly Stream _stream;
        private readonly HeaderModel _header;
        private readonly int[] _fat;

        internal DirectoryEntryReader(Stream stream, HeaderModel header, int[] fat)
        {
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
            _header = header ?? throw new ArgumentNullException(nameof(header));
            _fat = fat ?? throw new ArgumentNullException(nameof(fat));
        }

        /// <summary>
        /// Reads all directory entries from the directory stream.
        /// Returns a list where index = stream ID.
        /// </summary>
        internal List<DirectoryEntryModel> ReadDirectoryEntries()
        {
            byte[] directoryData = ReadDirectoryStream();
            int entryCount = directoryData.Length / 128;
            var entries = new List<DirectoryEntryModel>(entryCount);

            for (int i = 0; i < entryCount; i++)
            {
                entries.Add(ParseEntry(directoryData, i * 128, i, _header.Version == CompoundVersion.V3));
            }

            return entries;
        }

        /// <summary>
        /// Reads the raw directory stream by following the directory sector chain.
        /// </summary>
        private byte[] ReadDirectoryStream()
        {
            int directoryFirstSector = _header.DirectoryFirstSector;
            if (directoryFirstSector == SidConstants.ENDOFCHAIN ||
                directoryFirstSector == SidConstants.FREESECT)
            {
                return Array.Empty<byte>();
            }

            var chainResolver = new ChainResolver(_fat, _fat.Length);
            List<int> chain = chainResolver.TraverseChain(directoryFirstSector);

            int sectorSize = _header.SectorSize;
            var data = new byte[chain.Count * sectorSize];

            for (int i = 0; i < chain.Count; i++)
            {
                long sectorOffset = SectorMath.SectorOffset(chain[i], _header.Version);
                byte[] sectorData = SectorReader.Read(_stream, sectorOffset, sectorSize);
                Buffer.BlockCopy(sectorData, 0, data, i * sectorSize, sectorSize);
            }

            return data;
        }

        /// <summary>
        /// Parses a single 128-byte directory entry from raw data at the given offset.
        /// </summary>
        /// <param name="data">The data to process.</param>
        /// <param name="offset">The offset within the data.</param>
        /// <param name="streamId">The stream id identifier.</param>
        internal static DirectoryEntryModel ParseEntry(byte[] data, int offset, int streamId, bool ignoreHighSizeBits = false)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (offset < 0 || offset + 128 > data.Length)
                throw new ArgumentOutOfRangeException(nameof(offset));

            string name = ReadName(data, offset);
            ushort nameSize = (ushort)(data[offset + 64] | (data[offset + 65] << 8));
            DirectoryEntryType objectType = (DirectoryEntryType)data[offset + 66];
            NodeColor color = (NodeColor)data[offset + 67];
            int leftSibling = ReadInt32Le(data, offset + 68);
            int rightSibling = ReadInt32Le(data, offset + 72);
            int child = ReadInt32Le(data, offset + 76);
            Guid clsid = ReadGuid(data, offset + 80);
            uint stateBits = (uint)ReadInt32Le(data, offset + 96);
            long creationTime = ReadInt64Le(data, offset + 100);
            long modifiedTime = ReadInt64Le(data, offset + 108);
            int startingSector = ReadInt32Le(data, offset + 116);
            long streamSize = ReadInt64Le(data, offset + 120);

            // In a file with 512 byte sectors the upper 32 bits of the size must be ignored (MS-CFB 2.6.1): some writers
            // leave other values in them.
            if (ignoreHighSizeBits)
                streamSize &= 0xFFFFFFFFL;

            return new DirectoryEntryModel(
                name: name,
                nameSize: nameSize,
                objectType: objectType,
                color: color,
                leftSibling: leftSibling,
                rightSibling: rightSibling,
                child: child,
                clsid: clsid,
                stateBits: stateBits,
                creationTime: creationTime,
                modifiedTime: modifiedTime,
                startingSector: startingSector,
                streamSize: streamSize);
        }

        private static string ReadName(byte[] data, int offset)
        {
            int nameEnd = offset;
            int maxEnd = offset + 64;
            while (nameEnd < maxEnd - 1)
            {
                if (data[nameEnd] == 0 && data[nameEnd + 1] == 0)
                    break;
                nameEnd += 2;
            }

            int nameLength = nameEnd - offset;
            if (nameLength <= 0)
                return string.Empty;

            return Encoding.Unicode.GetString(data, offset, nameLength);
        }

        private static int ReadInt32Le(byte[] data, int offset)
        {
            return data[offset] | (data[offset + 1] << 8)
                 | (data[offset + 2] << 16) | (data[offset + 3] << 24);
        }

        private static long ReadInt64Le(byte[] data, int offset)
        {
            uint lo = (uint)ReadInt32Le(data, offset);
            int hi = ReadInt32Le(data, offset + 4);
            return (long)((ulong)hi << 32 | lo);
        }

        private static Guid ReadGuid(byte[] data, int offset)
        {
            int a = ReadInt32Le(data, offset);
            short b = (short)ReadInt32Le(data, offset + 4);
            short c = (short)(data[offset + 6] | (data[offset + 7] << 8));
            return new Guid(a, b, c,
                data[offset + 8], data[offset + 9], data[offset + 10],
                data[offset + 11], data[offset + 12], data[offset + 13],
                data[offset + 14], data[offset + 15]);
        }
    }
}
