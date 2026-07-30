namespace DRIT.Mail.Msg.Office.Compound.Core
{
    /// <summary>
    /// Error codes for compound file operations.
    /// </summary>
    internal enum CompoundErrorCode
    {
        /// <summary>Operation completed successfully.</summary>
        None = 0,

        /// <summary>An unspecified error occurred.</summary>
        Unknown,

        /// <summary>The input argument is invalid.</summary>
        InvalidArgument,

        /// <summary>The stream or array is too short for the requested read.</summary>
        UnexpectedEndOfData,

        /// <summary>The compound file signature is invalid or missing.</summary>
        InvalidSignature,

        /// <summary>The header is malformed or contains invalid values.</summary>
        InvalidHeader,

        /// <summary>The byte order mark indicates an unsupported endianness.</summary>
        UnsupportedByteOrder,

        /// <summary>The sector size or mini sector size is invalid.</summary>
        InvalidSectorSize,

        /// <summary>The version is not supported.</summary>
        UnsupportedVersion,

        /// <summary>A sector reference is out of range.</summary>
        SectorOutOfRange,

        /// <summary>A cycle was detected in a sector chain.</summary>
        ChainCycleDetected,

        /// <summary>A chain terminates unexpectedly.</summary>
        ChainTerminationError,

        /// <summary>The DIFAT structure is malformed.</summary>
        InvalidDifat,

        /// <summary>The FAT structure is malformed.</summary>
        InvalidFat,

        /// <summary>The MiniFAT structure is malformed.</summary>
        InvalidMiniFat,

        /// <summary>A directory entry is malformed.</summary>
        InvalidDirectoryEntry,

        /// <summary>The directory tree violates structural invariants.</summary>
        InvalidDirectoryTree,

        /// <summary>A storage or stream name is invalid.</summary>
        InvalidName,

        /// <summary>The requested storage or stream was not found.</summary>
        EntryNotFound,

        /// <summary>A duplicate entry name exists in the same storage.</summary>
        DuplicateEntry,

        /// <summary>The operation is not supported in the current mode.</summary>
        NotSupported,

        /// <summary>The compound file is in an inconsistent state.</summary>
        CorruptedState,

        /// <summary>An I/O error occurred.</summary>
        IoError,

        /// <summary>Insufficient space to complete the operation.</summary>
        InsufficientSpace,

        /// <summary>The file is too large for the requested operation.</summary>
        FileTooLarge,
    }
}