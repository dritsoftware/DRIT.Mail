using System.Collections.Generic;

namespace DRIT.Mail.Msg.Office.Compound.Model
{
    /// <summary>
    /// In-memory representation of a parsed compound file.
    /// </summary>
    internal sealed class CompoundFileModel
    {
        internal CompoundFileModel(
            HeaderModel header,
            IReadOnlyList<int> fat,
            IReadOnlyList<int>? difat,
            IReadOnlyList<DirectoryEntryModel> directoryEntries,
            IReadOnlyList<int>? miniFat,
            byte[]? miniStream)
        {
            Header = header;
            Fat = fat;
            Difat = difat;
            DirectoryEntries = directoryEntries;
            MiniFat = miniFat;
            MiniStream = miniStream;
            StreamData = new Dictionary<int, byte[]>();
        }

        /// <summary>The parsed header.</summary>
        internal HeaderModel Header { get; }

        /// <summary>The full File Allocation Table (flat array of SID values).</summary>
        internal IReadOnlyList<int> Fat { get; }

        /// <summary>The DIFAT chain (list of FAT sector locations). Null if no DIFAT sectors needed.</summary>
        internal IReadOnlyList<int>? Difat { get; }

        /// <summary>All directory entries (flat list, index 0 is root).</summary>
        internal IReadOnlyList<DirectoryEntryModel> DirectoryEntries { get; }

        /// <summary>The Mini FAT chain. Null if no mini FAT exists.</summary>
        internal IReadOnlyList<int>? MiniFat { get; }

        /// <summary>The raw mini stream data. Null if no mini stream exists.</summary>
        internal byte[]? MiniStream { get; }

        /// <summary>Stream data keyed by directory entry SID, used during write operations.</summary>
        internal Dictionary<int, byte[]> StreamData { get; }
    }
}
