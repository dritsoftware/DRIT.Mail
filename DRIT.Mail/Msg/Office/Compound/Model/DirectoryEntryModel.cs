using System;
using DRIT.Mail.Msg.Office.Compound.Core;

namespace DRIT.Mail.Msg.Office.Compound.Model
{
    /// <summary>
    /// Object type of a directory entry.
    /// </summary>
    internal enum DirectoryEntryType : byte
    {
        /// <summary>Unused directory entry.</summary>
        Unused = 0,

        /// <summary>Storage entry (can contain child entries).</summary>
        Storage = 1,

        /// <summary>Stream entry (contains data).</summary>
        Stream = 2,

        /// <summary>Root storage entry (always first entry).</summary>
        Root = 5,
    }

    /// <summary>
    /// Node color for the red-black tree of sibling directory entries.
    /// </summary>
    internal enum NodeColor : byte
    {
        /// <summary>
        /// Stores the red value used by this type.
        /// </summary>
        Red = 0,
        /// <summary>
        /// Stores the black value used by this type.
        /// </summary>
        Black = 1,
    }

    /// <summary>
    /// Immutable model of a 128-byte directory entry.
    /// </summary>
    internal sealed class DirectoryEntryModel
    {
        internal DirectoryEntryModel(
            string name,
            ushort nameSize,
            DirectoryEntryType objectType,
            NodeColor color,
            int leftSibling,
            int rightSibling,
            int child,
            Guid clsid,
            uint stateBits,
            long creationTime,
            long modifiedTime,
            int startingSector,
            long streamSize)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            NameSize = nameSize;
            ObjectType = objectType;
            Color = color;
            LeftSibling = leftSibling;
            RightSibling = rightSibling;
            Child = child;
            Clsid = clsid;
            StateBits = stateBits;
            CreationTime = creationTime;
            ModifiedTime = modifiedTime;
            StartingSector = startingSector;
            StreamSize = streamSize;
        }

        /// <summary>64 bytes (UTF-16LE, null-terminated).</summary>
        internal string Name { get; }

        /// <summary>2 bytes: size of the name in bytes (including null terminator).</summary>
        internal ushort NameSize { get; }

        /// <summary>1 byte: object type.</summary>
        internal DirectoryEntryType ObjectType { get; }

        /// <summary>1 byte: red-black tree color.</summary>
        internal NodeColor Color { get; }

        /// <summary>4 bytes: left sibling DIREntry index (NOSTREAM = -1 if none).</summary>
        internal int LeftSibling { get; }

        /// <summary>4 bytes: right sibling DIREntry index (NOSTREAM = -1 if none).</summary>
        internal int RightSibling { get; }

        /// <summary>4 bytes: child DIREntry index (NOSTREAM = -1 if none).</summary>
        internal int Child { get; }

        /// <summary>16 bytes: CLSID (storage only).</summary>
        internal Guid Clsid { get; }

        /// <summary>4 bytes: user-defined state bits.</summary>
        internal uint StateBits { get; }

        /// <summary>8 bytes: creation timestamp (FILETIME).</summary>
        internal long CreationTime { get; }

        /// <summary>8 bytes: last modified timestamp (FILETIME).</summary>
        internal long ModifiedTime { get; }

        /// <summary>4 bytes: starting sector of the stream.</summary>
        internal int StartingSector { get; }

        /// <summary>8 bytes: size of the stream in bytes (unsigned 64-bit, but practical limit is 32-bit for v3).</summary>
        internal long StreamSize { get; }

        /// <summary>Whether this entry has no associated stream data.</summary>
        internal bool IsNoStream => StartingSector == SidConstants.NOSTREAM;

        /// <summary>Whether this entry is unused.</summary>
        internal bool IsUnused => ObjectType == DirectoryEntryType.Unused;

        /// <summary>Whether this entry is a storage (including root).</summary>
        internal bool IsStorage => ObjectType == DirectoryEntryType.Storage || ObjectType == DirectoryEntryType.Root;

        /// <summary>Whether this entry is the root storage.</summary>
        internal bool IsRoot => ObjectType == DirectoryEntryType.Root;
    }
}
