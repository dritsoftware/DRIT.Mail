using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;
using DRIT.Mail.Msg.Office.Compound.Read;

namespace DRIT.Mail.Msg.Office.Compound.Write
{
    /// <summary>
    /// Writes a compound file model to a stream.
    /// </summary>
    /// <remarks>
    ///     The whole file is laid out again from the model: the data of every stream must be in <see cref="CompoundFileModel.StreamData"/>
    ///     (a stream whose data is not there is refused, because writing it would write zeros). A stream with fewer than
    ///     4096 bytes is stored in the mini stream and chained in the mini FAT, a longer one in a chain of sectors, as
    ///     MS-CFB 2.6.1 requires.
    /// </remarks>
    internal sealed class CompoundFileWriter
    {
        /// <summary>The longest name that a directory entry can have (64 bytes with the terminator).</summary>
        internal const int MaximumNameLength = 31;

        internal CompoundFileWriter()
        {
        }

        /// <summary>
        /// Writes a compound file (v3 or v4) to the given stream, which has to be empty or is made as long as the file.
        /// </summary>
        /// <param name="model">Specifies the model value.</param>
        /// <param name="output">Specifies the output value.</param>
        internal void Write(CompoundFileModel model, Stream output)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (output == null)
                throw new ArgumentNullException(nameof(output));

            CompoundVersion version = model.Header.Version;
            int sectorSize = model.Header.SectorSize;
            var entries = model.DirectoryEntries;

            // Step 1: the data of every stream, and the entries that are streams in the mini stream
            var data = new byte[entries.Count][];
            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                if (entry.ObjectType != DirectoryEntryType.Stream)
                    continue;

                if (!model.StreamData.TryGetValue(i, out byte[]? streamData) || streamData == null)
                {
                    if (entry.StreamSize > 0)
                        throw new CompoundException(
                            CompoundErrorCode.CorruptedState,
                            "The data of the stream '" + entry.Name + "' is not available, so the file cannot be written without losing it.");
                    streamData = Array.Empty<byte>();
                }

                data[i] = streamData;
            }

            ValidateNames(entries);

            // The entries of each storage are written as a red-black tree, as MS-CFB 2.6.4 describes it: balanced, with the
            // entries on the last level red and all the others black.
            entries = RebuildTrees(entries);

            var miniFat = new List<int>();
            var miniStream = new MemoryStream();
            var miniStart = new int[entries.Count];
            for (int i = 0; i < entries.Count; i++)
            {
                miniStart[i] = SidConstants.ENDOFCHAIN;
                if (data[i] == null || data[i].Length == 0 || data[i].Length >= SectorMath.MiniStreamCutoff)
                    continue;

                int miniSectors = (data[i].Length + SectorMath.MiniSectorSize - 1) / SectorMath.MiniSectorSize;
                int first = miniFat.Count;
                for (int k = 0; k < miniSectors; k++)
                    miniFat.Add(k == miniSectors - 1 ? SidConstants.ENDOFCHAIN : first + k + 1);
                miniStart[i] = first;
                miniStream.Write(data[i], 0, data[i].Length);
                miniStream.Write(new byte[miniSectors * SectorMath.MiniSectorSize - data[i].Length], 0, miniSectors * SectorMath.MiniSectorSize - data[i].Length);
            }

            // Step 2: plan the sectors: the streams, the directory, the mini stream, the mini FAT, then the FAT and the DIFAT
            var allocator = new SectorAllocator(version);
            var chains = new List<int>[entries.Count];
            var regularStart = new int[entries.Count];
            for (int i = 0; i < entries.Count; i++)
            {
                regularStart[i] = SidConstants.ENDOFCHAIN;
                if (data[i] != null && data[i].Length >= SectorMath.MiniStreamCutoff)
                {
                    regularStart[i] = allocator.AllocateChain(data[i].Length, out List<int> chain);
                    chains[i] = chain;
                }
            }

            int dirSectorCount = Math.Max(1, (entries.Count + sectorSize / 128 - 1) / (sectorSize / 128));
            int dirFirstSector = allocator.AllocateChain((long)dirSectorCount * sectorSize, out List<int> dirChain);

            byte[] miniStreamBytes = miniStream.ToArray();
            int miniStreamFirstSector = SidConstants.ENDOFCHAIN;
            List<int> miniStreamChain = new List<int>();
            if (miniStreamBytes.Length > 0)
                miniStreamFirstSector = allocator.AllocateChain(miniStreamBytes.Length, out miniStreamChain);

            List<int> miniFatSectors = allocator.AllocateMiniFatChain(miniFat.Count);
            allocator.AllocateFatAndDifatSectors(out List<int> fatSectors, out List<int> difatSectors);
            int[] fat = allocator.BuildFatArray();

            // Step 3: the header
            var header = new HeaderModel(
                signature: HeaderModel.ExpectedSignature,
                clsid: Guid.Empty,
                minorVersion: 0x003E,
                version: version,
                byteOrder: 0xFFFE,
                sectorSizePower: (ushort)(version == CompoundVersion.V4 ? 12 : 9),
                miniSectorSizePower: 6,
                reserved: new byte[6],
                directorySectorCount: version == CompoundVersion.V4 ? dirSectorCount : 0,
                fatSectorCount: fatSectors.Count,
                directoryFirstSector: dirFirstSector,
                transactionSignature: 0,
                miniStreamCutoff: SectorMath.MiniStreamCutoff,
                miniFatFirstSector: miniFatSectors.Count > 0 ? miniFatSectors[0] : SidConstants.ENDOFCHAIN,
                miniFatSectorCount: miniFatSectors.Count,
                difatFirstSector: difatSectors.Count > 0 ? difatSectors[0] : SidConstants.ENDOFCHAIN,
                difatSectorCount: difatSectors.Count,
                headerFatEntries: DifatSerializer.ComputeHeaderDifatEntries(fatSectors));

            // Step 4: write everything
            output.Position = 0;
            HeaderSerializer.Serialize(header, output);

            // the FAT
            int entriesPerFatSector = sectorSize / 4;
            for (int i = 0; i < fatSectors.Count; i++)
            {
                var sector = new byte[sectorSize];
                for (int j = 0; j < entriesPerFatSector; j++)
                {
                    int index = i * entriesPerFatSector + j;
                    PutInt32(sector, j * 4, index < fat.Length ? fat[index] : SidConstants.FREESECT);
                }

                WriteSector(output, version, fatSectors[i], sector, 0, sectorSize);
            }

            // the DIFAT
            int entriesPerDifat = SectorMath.DifatEntriesPerSector(version);
            int sourceIndex = SectorMath.HeaderFatEntryCount;
            for (int d = 0; d < difatSectors.Count; d++)
            {
                var sector = new byte[sectorSize];
                for (int j = 0; j < entriesPerDifat; j++)
                    PutInt32(sector, j * 4, sourceIndex < fatSectors.Count ? fatSectors[sourceIndex++] : SidConstants.FREESECT);
                PutInt32(sector, entriesPerDifat * 4, d < difatSectors.Count - 1 ? difatSectors[d + 1] : SidConstants.ENDOFCHAIN);
                WriteSector(output, version, difatSectors[d], sector, 0, sectorSize);
            }

            // the directory
            var directory = new byte[dirSectorCount * sectorSize];
            for (int i = 0; i < dirSectorCount * (sectorSize / 128); i++)
            {
                if (i < entries.Count)
                {
                    var entry = entries[i];
                    int start;
                    long size;
                    if (entry.ObjectType == DirectoryEntryType.Root)
                    {
                        start = miniStreamFirstSector;
                        size = miniStreamBytes.Length;
                    }
                    else if (entry.ObjectType == DirectoryEntryType.Stream)
                    {
                        size = data[i].Length;
                        start = size == 0 ? SidConstants.ENDOFCHAIN : (size < SectorMath.MiniStreamCutoff ? miniStart[i] : regularStart[i]);
                    }
                    else
                    {
                        start = 0;
                        size = 0;
                    }

                    PutDirectoryEntry(directory, i * 128, entry, start, size);
                }
                else
                {
                    PutUnusedDirectoryEntry(directory, i * 128);
                }
            }

            WriteChain(output, version, dirChain, directory);
            if (miniStreamBytes.Length > 0)
                WriteChain(output, version, miniStreamChain, miniStreamBytes);

            // the mini FAT
            if (miniFatSectors.Count > 0)
            {
                var miniFatBytes = new byte[miniFatSectors.Count * sectorSize];
                for (int j = 0; j < miniFatBytes.Length / 4; j++)
                    PutInt32(miniFatBytes, j * 4, j < miniFat.Count ? miniFat[j] : SidConstants.FREESECT);
                WriteChain(output, version, miniFatSectors, miniFatBytes);
            }

            // the streams that are not in the mini stream
            for (int i = 0; i < entries.Count; i++)
            {
                if (chains[i] != null)
                    WriteChain(output, version, chains[i], data[i]);
            }

            // the file is as long as its last sector
            output.SetLength(((long)allocator.TotalSectors + 1) * sectorSize);
        }

        private static IReadOnlyList<DirectoryEntryModel> RebuildTrees(IReadOnlyList<DirectoryEntryModel> entries)
        {
            var result = entries.ToArray();
            for (int i = 0; i < result.Length; i++)
            {
                if (!entries[i].IsStorage)
                    continue;

                var children = new List<int>();
                CollectInOrder(entries, entries[i].Child, children);

                // ordered by name (an entry that is before another one with the same name stays before it)
                var ordered = children.Select((sid, position) => new { sid, position })
                    .OrderBy(x => entries[x.sid].Name, NameComparer.Instance)
                    .ThenBy(x => x.position)
                    .Select(x => x.sid)
                    .ToList();

                int levels = 0;
                while ((1L << (levels + 1)) <= ordered.Count)
                    levels++;
                bool perfect = ordered.Count == (1L << (levels + 1)) - 1;

                int root = BuildTree(result, ordered, 0, ordered.Count - 1, 0, levels, perfect);
                var storage = result[i];
                result[i] = new DirectoryEntryModel(storage.Name, storage.NameSize, storage.ObjectType, storage.Color,
                    storage.LeftSibling, storage.RightSibling, root, storage.Clsid, storage.StateBits, storage.CreationTime,
                    storage.ModifiedTime, storage.StartingSector, storage.StreamSize);
            }

            return result;
        }

        private static int BuildTree(DirectoryEntryModel[] entries, List<int> sorted, int low, int high, int depth, int levels, bool perfect)
        {
            if (low > high)
                return SidConstants.NOSTREAM;

            int middle = (low + high) / 2;
            int sid = sorted[middle];
            int left = BuildTree(entries, sorted, low, middle - 1, depth + 1, levels, perfect);
            int right = BuildTree(entries, sorted, middle + 1, high, depth + 1, levels, perfect);

            var entry = entries[sid];
            entries[sid] = new DirectoryEntryModel(entry.Name, entry.NameSize, entry.ObjectType,
                !perfect && depth == levels ? NodeColor.Red : NodeColor.Black,
                left, right, entry.Child, entry.Clsid, entry.StateBits, entry.CreationTime, entry.ModifiedTime,
                entry.StartingSector, entry.StreamSize);
            return sid;
        }

        /// <summary>The entries of a tree in order, without the free ones; an entry that is reached twice is taken once.</summary>
        private static void CollectInOrder(IReadOnlyList<DirectoryEntryModel> entries, int start, List<int> result)
        {
            var visited = new HashSet<int>();
            var stack = new Stack<int>();
            int current = start;
            while (true)
            {
                while (current >= 0 && current < entries.Count && visited.Add(current))
                {
                    stack.Push(current);
                    current = entries[current].LeftSibling;
                }

                if (stack.Count == 0)
                    break;

                int node = stack.Pop();
                if (!entries[node].IsUnused)
                    result.Add(node);
                current = entries[node].RightSibling;
            }
        }

        private static void ValidateNames(IReadOnlyList<DirectoryEntryModel> entries)
        {
            foreach (var entry in entries)
            {
                if (entry.ObjectType != DirectoryEntryType.Unused && entry.Name.Length > MaximumNameLength)
                    throw new CompoundException(
                        CompoundErrorCode.InvalidName,
                        "The name of an entry can have 31 characters at most: '" + entry.Name + "' has " + entry.Name.Length + ".");
            }
        }

        private static void WriteChain(Stream output, CompoundVersion version, List<int> chain, byte[] data)
        {
            int sectorSize = SectorMath.GetSectorSize(version);
            for (int i = 0; i < chain.Count; i++)
            {
                int offset = i * sectorSize;
                int length = Math.Max(0, Math.Min(sectorSize, data.Length - offset));
                WriteSector(output, version, chain[i], data, offset, length);
            }
        }

        /// <summary>Writes a sector: the bytes, then zeros up to the size of the sector.</summary>
        private static void WriteSector(Stream output, CompoundVersion version, int sectorIndex, byte[] data, int offset, int length)
        {
            int sectorSize = SectorMath.GetSectorSize(version);
            output.Position = SectorMath.SectorOffset(sectorIndex, version);
            if (length > 0)
                output.Write(data, offset, length);
            if (length < sectorSize)
                output.Write(new byte[sectorSize - length], 0, sectorSize - length);
        }

        private static void PutDirectoryEntry(byte[] buffer, int offset, DirectoryEntryModel entry, int startingSector, long streamSize)
        {
            // Name (UTF-16LE, null-terminated); the size counts the terminator
            if (!string.IsNullOrEmpty(entry.Name))
            {
                byte[] nameBytes = Encoding.Unicode.GetBytes(entry.Name);
                Buffer.BlockCopy(nameBytes, 0, buffer, offset, nameBytes.Length);
                int nameSize = nameBytes.Length + 2;
                buffer[offset + 64] = (byte)(nameSize & 0xFF);
                buffer[offset + 65] = (byte)((nameSize >> 8) & 0xFF);
            }

            buffer[offset + 66] = (byte)entry.ObjectType;
            buffer[offset + 67] = (byte)entry.Color;
            PutInt32(buffer, offset + 68, entry.LeftSibling);
            PutInt32(buffer, offset + 72, entry.RightSibling);
            PutInt32(buffer, offset + 76, entry.Child);
            Buffer.BlockCopy(entry.Clsid.ToByteArray(), 0, buffer, offset + 80, 16);
            PutInt32(buffer, offset + 96, (int)entry.StateBits);
            PutInt64(buffer, offset + 100, entry.CreationTime);
            PutInt64(buffer, offset + 108, entry.ModifiedTime);
            PutInt32(buffer, offset + 116, startingSector);
            PutInt64(buffer, offset + 120, streamSize);
        }

        private static void PutUnusedDirectoryEntry(byte[] buffer, int offset)
        {
            // A free entry: everything zero, but no siblings and no child (MS-CFB 2.6.3).
            PutInt32(buffer, offset + 68, SidConstants.NOSTREAM);
            PutInt32(buffer, offset + 72, SidConstants.NOSTREAM);
            PutInt32(buffer, offset + 76, SidConstants.NOSTREAM);
        }

        private static void PutInt32(byte[] data, int offset, int value)
        {
            data[offset] = (byte)(value & 0xFF);
            data[offset + 1] = (byte)((value >> 8) & 0xFF);
            data[offset + 2] = (byte)((value >> 16) & 0xFF);
            data[offset + 3] = (byte)((value >> 24) & 0xFF);
        }

        private static void PutInt64(byte[] data, int offset, long value)
        {
            PutInt32(data, offset, (int)(value & 0xFFFFFFFF));
            PutInt32(data, offset + 4, (int)((value >> 32) & 0xFFFFFFFF));
        }
    }
}
