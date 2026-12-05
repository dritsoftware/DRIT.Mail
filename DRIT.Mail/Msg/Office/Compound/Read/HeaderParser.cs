using System;
using System.IO;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Parses the 512-byte compound file header from a stream.
    /// Performs strict invariant validation per MS-CFB section 2.
    /// </summary>
    internal sealed class HeaderParser
    {
        private readonly Stream _stream;

        internal HeaderParser(Stream stream)
        {
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
        }

        /// <summary>
        /// Parses the header at the current stream position (expected offset 0).
        /// Returns a validated <see cref="HeaderModel"/>.
        /// </summary>
        internal HeaderModel Parse()
        {
            long startPos = _stream.Position;

            // ---- Header Signature (8 bytes) ----
            ulong signature = _stream.ReadUInt64Le();

            // ---- Header CLSID (16 bytes) ----
            Guid clsid = _stream.ReadGuidLe();

            // ---- Minor Version (2 bytes) ----
            ushort minorVersion = _stream.ReadUInt16Le();

            // ---- Major Version (2 bytes) ----
            ushort majorVersion = _stream.ReadUInt16Le();

            // ---- Byte Order (2 bytes) ----
            ushort byteOrder = _stream.ReadUInt16Le();

            // ---- Sector Shift (2 bytes) ----
            ushort sectorShift = _stream.ReadUInt16Le();

            // ---- Mini Sector Shift (2 bytes) ----
            ushort miniSectorShift = _stream.ReadUInt16Le();

            // ---- Reserved (6 bytes) ----
            byte[] reserved = _stream.ReadExact(6);

            // ---- Number of Directory Sectors (4 bytes) ----
            int directorySectorCount = _stream.ReadInt32Le();

            // ---- Number of FAT Sectors (4 bytes) ----
            int fatSectorCount = _stream.ReadInt32Le();

            // ---- First Directory Sector Location (4 bytes) ----
            int directoryFirstSector = _stream.ReadInt32Le();

            // ---- Transaction Signature Number (4 bytes) ----
            uint transactionSignature = _stream.ReadUInt32Le();

            // ---- Mini Stream Cutoff Size (4 bytes) ----
            int miniStreamCutoff = _stream.ReadInt32Le();

            // ---- First Mini FAT Sector Location (4 bytes) ----
            int miniFatFirstSector = _stream.ReadInt32Le();

            // ---- Number of Mini FAT Sectors (4 bytes) ----
            int miniFatSectorCount = _stream.ReadInt32Le();

            // ---- First DIFAT Sector Location (4 bytes) ----
            int difatFirstSector = _stream.ReadInt32Le();

            // ---- Number of DIFAT Sectors (4 bytes) ----
            int difatSectorCount = _stream.ReadInt32Le();

            // ---- DIFAT / Header FAT entries (109 × 4 = 436 bytes) ----
            int[] headerFatEntries = new int[SectorMath.HeaderFatEntryCount];
            for (int i = 0; i < SectorMath.HeaderFatEntryCount; i++)
            {
                headerFatEntries[i] = _stream.ReadInt32Le();
            }

            // ---- Validate signature first (before version parsing) ----
            if (signature != HeaderModel.ExpectedSignature)
                throw new CompoundException(
                    CompoundErrorCode.InvalidSignature,
                    $"Invalid header signature: 0x{signature:X016}. Expected 0x{HeaderModel.ExpectedSignature:X016}.");

            // ---- Validate and derive version ----
            CompoundVersion version = ValidateAndDeriveVersion(majorVersion, sectorShift, miniSectorShift);

            // ---- Build the model ----
            var header = new HeaderModel(
                signature: signature,
                clsid: clsid,
                minorVersion: minorVersion,
                version: version,
                byteOrder: byteOrder,
                sectorSizePower: sectorShift,
                miniSectorSizePower: miniSectorShift,
                reserved: reserved,
                directorySectorCount: directorySectorCount,
                fatSectorCount: fatSectorCount,
                directoryFirstSector: directoryFirstSector,
                transactionSignature: transactionSignature,
                miniStreamCutoff: miniStreamCutoff,
                miniFatFirstSector: miniFatFirstSector,
                miniFatSectorCount: miniFatSectorCount,
                difatFirstSector: difatFirstSector,
                difatSectorCount: difatSectorCount,
                headerFatEntries: headerFatEntries);

            // ---- Run invariant validation ----
            ValidateInvariants(header);

            return header;
        }

        /// <summary>
        /// Derives the CompoundVersion from major version and validates
        /// sector shift / mini sector shift consistency.
        /// </summary>
        private static CompoundVersion ValidateAndDeriveVersion(
            ushort majorVersion, ushort sectorShift, ushort miniSectorShift)
        {
            if (majorVersion != 3 && majorVersion != 4)
                throw new CompoundException(
                    CompoundErrorCode.UnsupportedVersion,
                    $"Major version {majorVersion} is not supported. Only version 3 (0x0003) and version 4 (0x0004) are valid.");

            CompoundVersion version = (CompoundVersion)majorVersion;

            // Validate sector shift matches version
            ushort expectedShift = version == CompoundVersion.V4 ? (ushort)12 : (ushort)9;
            if (sectorShift != expectedShift)
                throw new CompoundException(
                    CompoundErrorCode.InvalidHeader,
                    $"Sector shift {sectorShift} is invalid for version {majorVersion}. Expected {expectedShift}.");

            // Validate mini sector shift (always 6 = 64 bytes)
            if (miniSectorShift != 6)
                throw new CompoundException(
                    CompoundErrorCode.InvalidHeader,
                    $"Mini sector shift {miniSectorShift} is invalid. Expected 6 (64 bytes).");

            return version;
        }

        /// <summary>
        /// Validates header invariants per MS-CFB spec.
        /// Throws <see cref="CompoundException"/> on first violation.
        /// </summary>
        /// <param name="header">Specifies the header value.</param>
        internal static void ValidateInvariants(HeaderModel header)
        {
            // CLSID must be null (all zeros)
            if (!header.IsClsidNull)
                throw new CompoundException(
                    CompoundErrorCode.InvalidHeader,
                    "Header CLSID must be all zeroes (CLSID_NULL).");

            // Byte order must be little-endian (0xFFFE)
            if (!header.IsLittleEndian)
                throw new CompoundException(
                    CompoundErrorCode.UnsupportedByteOrder,
                    $"Byte order 0x{header.ByteOrder:X4} is not supported. Expected 0xFFFE (little-endian).");

            // Reserved must be all zeros
            for (int i = 0; i < header.Reserved.Length; i++)
            {
                if (header.Reserved[i] != 0)
                    throw new CompoundException(
                        CompoundErrorCode.InvalidHeader,
                        $"Reserved field byte {i} is 0x{header.Reserved[i]:X2}, must be 0x00.");
            }

            // Mini stream cutoff must be 4096
            if (header.MiniStreamCutoff != SectorMath.MiniStreamCutoff)
                throw new CompoundException(
                    CompoundErrorCode.InvalidHeader,
                    $"Mini stream cutoff size is {header.MiniStreamCutoff}, expected {SectorMath.MiniStreamCutoff}.");

            // For v3, directory sector count must be 0 (not supported)
            if (header.Version == CompoundVersion.V3 && header.DirectorySectorCount != 0)
                throw new CompoundException(
                    CompoundErrorCode.InvalidHeader,
                    $"Version 3 compound files must have DirectorySectorCount = 0, but got {header.DirectorySectorCount}.");

            // FAT sector count must be positive if there are any FAT entries
            if (header.FatSectorCount < 0)
                throw new CompoundException(
                    CompoundErrorCode.InvalidHeader,
                    $"Number of FAT sectors ({header.FatSectorCount}) must not be negative.");
        }
    }
}
