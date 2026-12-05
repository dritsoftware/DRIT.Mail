using System;
using System.IO;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Write
{
    /// <summary>
    /// Serializes a <see cref="HeaderModel"/> back to a 512-byte header
    /// in a stream, per MS-CFB section 2.
    /// </summary>
    internal static class HeaderSerializer
    {
        /// <summary>
        /// Writes the header to the stream at the current position.
        /// For v4, pads the remaining sector space with zeros.
        /// </summary>
        /// <param name="header">Specifies the header value.</param>
        /// <param name="stream">The stream used to read or write the data.</param>
        internal static void Serialize(HeaderModel header, Stream stream)
        {
            if (header == null)
                throw new ArgumentNullException(nameof(header));
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            // ---- Header Signature (8 bytes) ----
            stream.WriteUInt64Le(header.Signature);

            // ---- Header CLSID (16 bytes) ----
            stream.WriteGuidLe(header.Clsid);

            // ---- Minor Version (2 bytes) ----
            stream.WriteUInt16Le(header.MinorVersion);

            // ---- Major Version (2 bytes) ----
            stream.WriteUInt16Le(header.MajorVersion);

            // ---- Byte Order (2 bytes) ----
            stream.WriteUInt16Le(header.ByteOrder);

            // ---- Sector Shift (2 bytes) ----
            stream.WriteUInt16Le(header.SectorSizePower);

            // ---- Mini Sector Shift (2 bytes) ----
            stream.WriteUInt16Le(header.MiniSectorSizePower);

            // ---- Reserved (6 bytes) ----
            stream.Write(header.Reserved, 0, header.Reserved.Length);

            // ---- Number of Directory Sectors (4 bytes) ----
            stream.WriteInt32Le(header.DirectorySectorCount);

            // ---- Number of FAT Sectors (4 bytes) ----
            stream.WriteInt32Le(header.FatSectorCount);

            // ---- First Directory Sector Location (4 bytes) ----
            stream.WriteInt32Le(header.DirectoryFirstSector);

            // ---- Transaction Signature Number (4 bytes) ----
            stream.WriteUInt32Le(header.TransactionSignature);

            // ---- Mini Stream Cutoff Size (4 bytes) ----
            stream.WriteInt32Le(header.MiniStreamCutoff);

            // ---- First Mini FAT Sector Location (4 bytes) ----
            stream.WriteInt32Le(header.MiniFatFirstSector);

            // ---- Number of Mini FAT Sectors (4 bytes) ----
            stream.WriteInt32Le(header.MiniFatSectorCount);

            // ---- First DIFAT Sector Location (4 bytes) ----
            stream.WriteInt32Le(header.DifatFirstSector);

            // ---- Number of DIFAT Sectors (4 bytes) ----
            stream.WriteInt32Le(header.DifatSectorCount);

            // ---- DIFAT / Header FAT entries (109 × 4 = 436 bytes) ----
            for (int i = 0; i < SectorMath.HeaderFatEntryCount; i++)
            {
                stream.WriteInt32Le(header.HeaderFatEntries[i]);
            }

            // ---- For v4, pad the rest of the first sector with zeros ----
            int sectorSize = header.SectorSize;
            if (sectorSize > 512)
            {
                int paddingSize = sectorSize - 512;
                byte[] padding = new byte[paddingSize];
                stream.Write(padding, 0, paddingSize);
            }
        }
    }
}
