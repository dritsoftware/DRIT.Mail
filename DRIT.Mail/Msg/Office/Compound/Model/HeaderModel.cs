using System;
using DRIT.Mail.Msg.Office.Compound.Core;

namespace DRIT.Mail.Msg.Office.Compound.Model
{
    /// <summary>
    /// Immutable model of the compound file header (512 bytes).
    /// </summary>
    internal sealed class HeaderModel
    {
        /// <summary>Compound file signature: D0 CF 11 E0 A1 B1 1A E1.</summary>
        internal static readonly ulong ExpectedSignature = 0xE11AB1A1E011CFD0;

        /// <summary>The CLSID that must be zero for standard compound files.</summary>
        internal static readonly Guid ExpectedClsid = Guid.Empty;

        internal HeaderModel(
            ulong signature,
            Guid clsid,
            ushort minorVersion,
            CompoundVersion version,
            ushort byteOrder,
            ushort sectorSizePower,
            ushort miniSectorSizePower,
            byte[] reserved,
            int directorySectorCount,
            int fatSectorCount,
            int directoryFirstSector,
            uint transactionSignature,
            int miniStreamCutoff,
            int miniFatFirstSector,
            int miniFatSectorCount,
            int difatFirstSector,
            int difatSectorCount,
            int[] headerFatEntries)
        {
            Signature = signature;
            Clsid = clsid;
            MinorVersion = minorVersion;
            Version = version;
            ByteOrder = byteOrder;
            SectorSizePower = sectorSizePower;
            MiniSectorSizePower = miniSectorSizePower;
            Reserved = reserved ?? throw new ArgumentNullException(nameof(reserved));
            DirectorySectorCount = directorySectorCount;
            FatSectorCount = fatSectorCount;
            DirectoryFirstSector = directoryFirstSector;
            TransactionSignature = transactionSignature;
            MiniStreamCutoff = miniStreamCutoff;
            MiniFatFirstSector = miniFatFirstSector;
            MiniFatSectorCount = miniFatSectorCount;
            DifatFirstSector = difatFirstSector;
            DifatSectorCount = difatSectorCount;
            HeaderFatEntries = headerFatEntries ?? throw new ArgumentNullException(nameof(headerFatEntries));
        }

        // ---- Header fields ----

        /// <summary>8 bytes: signature.</summary>
        internal ulong Signature { get; }

        /// <summary>16 bytes: CLSID (must be zero).</summary>
        internal Guid Clsid { get; }

        /// <summary>2 bytes: minor version.</summary>
        internal ushort MinorVersion { get; }

        /// <summary>2 bytes: major version (determines v3 or v4).</summary>
        internal ushort MajorVersion => (ushort)Version;

        /// <summary>2 bytes: version enum.</summary>
        internal CompoundVersion Version { get; }

        /// <summary>2 bytes: byte order mark (0xFFFE = little-endian).</summary>
        internal ushort ByteOrder { get; }

        /// <summary>2 bytes: sector size as power of 2 (9 for v3=512, 12 for v4=4096).</summary>
        internal ushort SectorSizePower { get; }

        /// <summary>2 bytes: mini sector size as power of 2 (always 6 = 64 bytes).</summary>
        internal ushort MiniSectorSizePower { get; }

        /// <summary>6 bytes: reserved (must be zero).</summary>
        internal byte[] Reserved { get; }

        // ---- Directory and FAT fields ----

        /// <summary>4 bytes: total number of directory sectors.</summary>
        internal int DirectorySectorCount { get; }

        /// <summary>4 bytes: total number of FAT sectors.</summary>
        internal int FatSectorCount { get; }

        /// <summary>4 bytes: starting sector of the directory stream.</summary>
        internal int DirectoryFirstSector { get; }

        /// <summary>4 bytes: transaction signature number.</summary>
        internal uint TransactionSignature { get; }

        /// <summary>4 bytes: mini stream cutoff size (always 4096).</summary>
        internal int MiniStreamCutoff { get; }

        /// <summary>4 bytes: starting sector of the mini FAT.</summary>
        internal int MiniFatFirstSector { get; }

        /// <summary>4 bytes: total number of mini FAT sectors.</summary>
        internal int MiniFatSectorCount { get; }

        /// <summary>4 bytes: starting sector of the DIFAT.</summary>
        internal int DifatFirstSector { get; }

        /// <summary>4 bytes: total number of DIFAT sectors.</summary>
        internal int DifatSectorCount { get; }

        /// <summary>109 × 4 bytes: initial FAT entries stored in the header.</summary>
        internal int[] HeaderFatEntries { get; }

        // ---- Derived properties ----

        /// <summary>Size of a regular sector in bytes.</summary>
        internal int SectorSize => SectorMath.GetSectorSize(Version);

        /// <summary>Size of a mini sector in bytes (always 64).</summary>
        internal int MiniSectorSize => SectorMath.MiniSectorSize;

        /// <summary>Whether the signature is valid.</summary>
        internal bool IsSignatureValid => Signature == ExpectedSignature;

        /// <summary>Whether the CLSID is null (all zeros).</summary>
        internal bool IsClsidNull => Clsid == ExpectedClsid;

        /// <summary>Whether the byte order indicates little-endian (0xFFFE).</summary>
        internal bool IsLittleEndian => ByteOrder == 0xFFFE;
    }
}
