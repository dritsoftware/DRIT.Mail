using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;
using DRIT.Mail.Msg.Office.Compound.Read;

namespace DRIT.Mail.Msg.Office.Compound.Write
{
    /// <summary>
    /// Writes a compound file model to a stream.
    /// </summary>
    internal sealed class CompoundFileWriter
    {
        internal CompoundFileWriter()
        {
        }

        /// <summary>
        /// Writes a new compound file (v3 or v4) to the given stream.
        /// Uses a <see cref="SectorAllocator"/> to plan sector layout, then
        /// writes all structures in deterministic order.
        /// </summary>
        internal void Write(CompoundFileModel model, Stream output)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (output == null)
                throw new ArgumentNullException(nameof(output));

            CompoundVersion version = model.Header.Version;
            int sectorSize = model.Header.SectorSize;

            // Step 1: Plan sector allocation
            var allocator = new SectorAllocator(version);

            // Allocate data sectors for each stream entry and track starting sectors
            var streamStartSectors = new Dictionary<int, int>();
            for (int i = 0; i < model.DirectoryEntries.Count; i++)
            {
                var entry = model.DirectoryEntries[i];
                if (entry.ObjectType == DirectoryEntryType.Stream && entry.StreamSize > 0)
                {
                    int startSector = allocator.AllocateChain(entry.StreamSize, out _);
                    streamStartSectors[i] = startSector;
                }
            }

            // Allocate directory sectors
            int dirSectorCount;
            int dirFirstSector = allocator.AllocateDirectorySectors(
                model.DirectoryEntries.Count, out dirSectorCount);

            // Allocate mini stream if needed
            long miniStreamSize = 0;
            if (model.MiniStream != null)
                miniStreamSize = model.MiniStream.Length;

            int miniStreamFirstSector = allocator.AllocateMiniStream(miniStreamSize, out _);

            // Allocate Mini FAT sectors
            var miniFatSectors = allocator.AllocateMiniFatSectors((int)miniStreamSize);

            // Allocate FAT sectors
            var fatSectors = allocator.AllocateFatSectors();

            // Allocate DIFAT sectors if needed
            var difatSectors = allocator.AllocateDifatSectors(fatSectors);

            // Step 2: Build the final FAT array
            int[] fat = allocator.BuildFatArray();

            // Step 3: Build DIFAT entries
            int[] headerDifatEntries = DifatSerializer.ComputeHeaderDifatEntries(fatSectors);

            // Step 4: Build header
            int fatSectorCount = fatSectors.Count;
            int difatSectorCount = difatSectors.Count;
            int firstDifatSector = difatSectors.Count > 0 ? difatSectors[0] : SidConstants.ENDOFCHAIN;
            int miniFatFirstSector = miniFatSectors.Count > 0 ? miniFatSectors[0] : SidConstants.ENDOFCHAIN;
            int miniFatSectorCount = miniFatSectors.Count;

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
                fatSectorCount: fatSectorCount,
                directoryFirstSector: dirFirstSector,
                transactionSignature: 0,
                miniStreamCutoff: SectorMath.MiniStreamCutoff,
                miniFatFirstSector: miniFatFirstSector,
                miniFatSectorCount: miniFatSectorCount,
                difatFirstSector: firstDifatSector,
                difatSectorCount: difatSectorCount,
                headerFatEntries: headerDifatEntries);

            // Step 5: Write everything to the output stream

            // 5a: Write header
            HeaderSerializer.Serialize(header, output);

            // 5b: Write FAT sectors
            for (int i = 0; i < fatSectorCount; i++)
            {
                int fatSectorIndex = fatSectors[i];
                long fatOffset = SectorMath.SectorOffset(fatSectorIndex, version);
                output.Position = fatOffset;

                int baseEntry = i * (sectorSize / 4);
                for (int j = 0; j < sectorSize / 4; j++)
                {
                    int fatIndex = baseEntry + j;
                    int value = fatIndex < fat.Length ? fat[fatIndex] : SidConstants.FREESECT;
                    output.WriteInt32Le(value);
                }
            }

            // 5c: Write DIFAT sectors
            if (difatSectors.Count > 0)
            {
                int entriesPerDifat = SectorMath.DifatEntriesPerSector(version);
                int srcIndex = SectorMath.HeaderFatEntryCount;

                for (int d = 0; d < difatSectors.Count; d++)
                {
                    int difatSectorIndex = difatSectors[d];
                    long difatOffset = SectorMath.SectorOffset(difatSectorIndex, version);
                    output.Position = difatOffset;

                    for (int j = 0; j < entriesPerDifat; j++)
                    {
                        int value = srcIndex < fatSectors.Count ? fatSectors[srcIndex++] : SidConstants.FREESECT;
                        output.WriteInt32Le(value);
                    }

                    // Next DIFAT sector pointer
                    int nextDifat = (d < difatSectors.Count - 1) ? difatSectors[d + 1] : SidConstants.ENDOFCHAIN;
                    output.WriteInt32Le(nextDifat);
                }
            }

            // 5d: Write directory sectors
            int entriesPerDirSector = sectorSize / 128;
            for (int s = 0; s < dirSectorCount; s++)
            {
                int dirSectorIndex = dirFirstSector + s;
                long dirOffset = SectorMath.SectorOffset(dirSectorIndex, version);
                output.Position = dirOffset;

                for (int e = 0; e < entriesPerDirSector; e++)
                {
                    int entryIndex = s * entriesPerDirSector + e;
                    if (entryIndex < model.DirectoryEntries.Count)
                    {
                        var entry = model.DirectoryEntries[entryIndex];
                        // Override starting sector with the actual allocated sector
                        int actualStartSector = entry.StartingSector;
                        if (entry.ObjectType == DirectoryEntryType.Stream && streamStartSectors.TryGetValue(entryIndex, out int allocatedSector))
                            actualStartSector = allocatedSector;
                        WriteDirectoryEntry(output, entry, actualStartSector);
                    }
                    else
                        output.Write(new byte[128], 0, 128); // Unused entry
                }
            }

            // 5e: Write mini stream
            if (model.MiniStream != null && model.MiniStream.Length > 0)
            {
                long msOffset = SectorMath.SectorOffset(miniStreamFirstSector, version);
                output.Position = msOffset;
                output.Write(model.MiniStream, 0, model.MiniStream.Length);
                // Pad to sector boundary
                int padSize = sectorSize - (int)(model.MiniStream.Length % sectorSize);
                if (padSize > 0 && padSize < sectorSize)
                    output.Write(new byte[padSize], 0, padSize);
            }

            // 5f: Write Mini FAT sectors
            for (int i = 0; i < miniFatSectors.Count; i++)
            {
                int mfSectorIndex = miniFatSectors[i];
                long mfOffset = SectorMath.SectorOffset(mfSectorIndex, version);
                output.Position = mfOffset;

                int entriesPerSector = sectorSize / 4;
                for (int j = 0; j < entriesPerSector; j++)
                {
                    int value = (model.MiniFat != null && j < model.MiniFat.Count)
                        ? model.MiniFat[j]
                        : SidConstants.FREESECT;
                    output.WriteInt32Le(value);
                }
            }

            // 5g: Write stream data sectors
            foreach (var kvp in streamStartSectors)
            {
                int streamSid = kvp.Key;
                int startSector = kvp.Value;

                byte[]? streamData;
                if (!model.StreamData.TryGetValue(streamSid, out streamData) || streamData == null)
                    continue;

                // Follow the FAT chain and write data
                var chainResolver = new ChainResolver(fat, fat.Length);
                var chain = chainResolver.TraverseChain(startSector);

                int srcOffset = 0;
                for (int s = 0; s < chain.Count && srcOffset < streamData.Length; s++)
                {
                    long sectorOffset = SectorMath.SectorOffset(chain[s], version);
                    output.Position = sectorOffset;

                    int bytesToWrite = Math.Min(sectorSize, streamData.Length - srcOffset);
                    output.Write(streamData, srcOffset, bytesToWrite);

                    // Pad to sector boundary
                    if (bytesToWrite < sectorSize)
                        output.Write(new byte[sectorSize - bytesToWrite], 0, sectorSize - bytesToWrite);

                    srcOffset += bytesToWrite;
                }
            }
        }

        /// <summary>
        /// Updates an existing compound file in-place.
        /// Reads the existing file, applies model changes, and rewrites all structures
        /// while preserving the file size and reusing free sectors where possible.
        /// </summary>
        internal void Update(CompoundFileModel model, Stream output)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (output == null)
                throw new ArgumentNullException(nameof(output));

            CompoundVersion version = model.Header.Version;
            int sectorSize = model.Header.SectorSize;

            // Step 1: Read the existing FAT and directory entries from the stream
            long originalLength = output.Length;
            output.Position = 0;
            var headerParser = new HeaderParser(output);
            HeaderModel existingHeader = headerParser.Parse();

            // Read existing FAT
            var fatReader = new FatReader(output, existingHeader);
            int[] existingFat = fatReader.ReadFat();

            // Read existing directory entries
            var dirReader = new DirectoryEntryReader(output, existingHeader, existingFat);
            var existingEntries = dirReader.ReadDirectoryEntries();

            // Calculate total existing sectors
            int existingTotalSectors = (int)((originalLength - 512) / sectorSize);

            // Step 2: Initialize allocator in update mode
            var allocator = new SectorAllocator(version);
            allocator.LoadFromFat(existingFat, existingTotalSectors);

            // Step 3: Free old stream chains using the EXISTING directory entries
            var streamStartSectors = new Dictionary<int, int>();
            foreach (var existingEntry in existingEntries)
            {
                if (existingEntry.ObjectType == DirectoryEntryType.Stream &&
                    existingEntry.StartingSector != SidConstants.NOSTREAM &&
                    existingEntry.StreamSize > 0)
                {
                    allocator.FreeChain(existingEntry.StartingSector);
                }
            }

            // Allocate new chains for the model's stream entries
            for (int i = 0; i < model.DirectoryEntries.Count; i++)
            {
                var entry = model.DirectoryEntries[i];
                if (entry.ObjectType == DirectoryEntryType.Stream && entry.StreamSize > 0)
                {
                    int startSector = allocator.AllocateChain(entry.StreamSize, out _);
                    streamStartSectors[i] = startSector;
                }
            }

            // Free old directory chain
            if (existingHeader.DirectoryFirstSector != SidConstants.ENDOFCHAIN &&
                existingHeader.DirectoryFirstSector != SidConstants.FREESECT)
            {
                allocator.FreeChain(existingHeader.DirectoryFirstSector);
            }

            // Free old mini stream chain
            if (model.DirectoryEntries.Count > 0)
            {
                var rootEntry = model.DirectoryEntries[0];
                if (rootEntry.IsRoot && rootEntry.StartingSector != SidConstants.NOSTREAM)
                    allocator.FreeChain(rootEntry.StartingSector);
            }

            // Free old Mini FAT chain
            if (existingHeader.MiniFatFirstSector != SidConstants.ENDOFCHAIN &&
                existingHeader.MiniFatFirstSector != SidConstants.FREESECT)
            {
                allocator.FreeChain(existingHeader.MiniFatFirstSector);
            }

            // Free old DIFAT chain
            if (existingHeader.DifatFirstSector != SidConstants.ENDOFCHAIN &&
                existingHeader.DifatFirstSector != SidConstants.FREESECT)
            {
                allocator.FreeChain(existingHeader.DifatFirstSector);
            }

            // Step 4: Allocate new structures
            int dirSectorCount;
            int dirFirstSector = allocator.AllocateDirectorySectors(
                model.DirectoryEntries.Count, out dirSectorCount);

            long miniStreamSize = model.MiniStream?.Length ?? 0;
            int miniStreamFirstSector = allocator.AllocateMiniStream(miniStreamSize, out _);

            var miniFatSectors = allocator.AllocateMiniFatSectors((int)miniStreamSize);
            var fatSectors = allocator.AllocateFatSectors();
            var difatSectors = allocator.AllocateDifatSectors(fatSectors);

            // Step 5: Build the final FAT array
            int[] fat = allocator.BuildFatArray();

            // Step 6: Build DIFAT entries
            int[] headerDifatEntries = DifatSerializer.ComputeHeaderDifatEntries(fatSectors);

            // Step 7: Build header
            int fatSectorCount = fatSectors.Count;
            int difatSectorCount = difatSectors.Count;
            int firstDifatSector = difatSectors.Count > 0 ? difatSectors[0] : SidConstants.ENDOFCHAIN;
            int miniFatFirstSector = miniFatSectors.Count > 0 ? miniFatSectors[0] : SidConstants.ENDOFCHAIN;
            int miniFatSectorCount = miniFatSectors.Count;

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
                fatSectorCount: fatSectorCount,
                directoryFirstSector: dirFirstSector,
                transactionSignature: existingHeader.TransactionSignature + 1,
                miniStreamCutoff: SectorMath.MiniStreamCutoff,
                miniFatFirstSector: miniFatFirstSector,
                miniFatSectorCount: miniFatSectorCount,
                difatFirstSector: firstDifatSector,
                difatSectorCount: difatSectorCount,
                headerFatEntries: headerDifatEntries);

            // Step 8: Write everything to the output stream
            output.Position = 0;

            // 8a: Write header
            HeaderSerializer.Serialize(header, output);

            // 8b: Write FAT sectors
            for (int i = 0; i < fatSectorCount; i++)
            {
                int fatSectorIndex = fatSectors[i];
                long fatOffset = SectorMath.SectorOffset(fatSectorIndex, version);
                output.Position = fatOffset;

                int baseEntry = i * (sectorSize / 4);
                for (int j = 0; j < sectorSize / 4; j++)
                {
                    int fatIndex = baseEntry + j;
                    int value = fatIndex < fat.Length ? fat[fatIndex] : SidConstants.FREESECT;
                    output.WriteInt32Le(value);
                }
            }

            // 8c: Write DIFAT sectors
            if (difatSectors.Count > 0)
            {
                int entriesPerDifat = SectorMath.DifatEntriesPerSector(version);
                int srcIndex = SectorMath.HeaderFatEntryCount;

                for (int d = 0; d < difatSectors.Count; d++)
                {
                    int difatSectorIndex = difatSectors[d];
                    long difatOffset = SectorMath.SectorOffset(difatSectorIndex, version);
                    output.Position = difatOffset;

                    for (int j = 0; j < entriesPerDifat; j++)
                    {
                        int value = srcIndex < fatSectors.Count ? fatSectors[srcIndex++] : SidConstants.FREESECT;
                        output.WriteInt32Le(value);
                    }

                    int nextDifat = (d < difatSectors.Count - 1) ? difatSectors[d + 1] : SidConstants.ENDOFCHAIN;
                    output.WriteInt32Le(nextDifat);
                }
            }

            // 8d: Write directory sectors
            int entriesPerDirSector = sectorSize / 128;
            for (int s = 0; s < dirSectorCount; s++)
            {
                int dirSectorIndex = dirFirstSector + s;
                long dirOffset = SectorMath.SectorOffset(dirSectorIndex, version);
                output.Position = dirOffset;

                for (int e = 0; e < entriesPerDirSector; e++)
                {
                    int entryIndex = s * entriesPerDirSector + e;
                    if (entryIndex < model.DirectoryEntries.Count)
                    {
                        var entry = model.DirectoryEntries[entryIndex];
                        int actualStartSector = entry.StartingSector;
                        if (entry.ObjectType == DirectoryEntryType.Stream && streamStartSectors.TryGetValue(entryIndex, out int allocatedSector))
                            actualStartSector = allocatedSector;
                        WriteDirectoryEntry(output, entry, actualStartSector);
                    }
                    else
                        output.Write(new byte[128], 0, 128);
                }
            }

            // 8e: Write mini stream
            if (model.MiniStream != null && model.MiniStream.Length > 0)
            {
                long msOffset = SectorMath.SectorOffset(miniStreamFirstSector, version);
                output.Position = msOffset;
                output.Write(model.MiniStream, 0, model.MiniStream.Length);
                int padSize = sectorSize - (int)(model.MiniStream.Length % sectorSize);
                if (padSize > 0 && padSize < sectorSize)
                    output.Write(new byte[padSize], 0, padSize);
            }

            // 8f: Write Mini FAT sectors
            for (int i = 0; i < miniFatSectors.Count; i++)
            {
                int mfSectorIndex = miniFatSectors[i];
                long mfOffset = SectorMath.SectorOffset(mfSectorIndex, version);
                output.Position = mfOffset;

                int entriesPerSector = sectorSize / 4;
                for (int j = 0; j < entriesPerSector; j++)
                {
                    int value = (model.MiniFat != null && j < model.MiniFat.Count)
                        ? model.MiniFat[j]
                        : SidConstants.FREESECT;
                    output.WriteInt32Le(value);
                }
            }

            // 8g: Write stream data sectors
            foreach (var kvp in streamStartSectors)
            {
                int streamSid = kvp.Key;
                int startSector = kvp.Value;

                byte[]? streamData;
                if (!model.StreamData.TryGetValue(streamSid, out streamData) || streamData == null)
                    continue;

                var chainResolver = new ChainResolver(fat, fat.Length);
                var chain = chainResolver.TraverseChain(startSector);

                int srcOffset = 0;
                for (int s = 0; s < chain.Count && srcOffset < streamData.Length; s++)
                {
                    long sectorOffset = SectorMath.SectorOffset(chain[s], version);
                    output.Position = sectorOffset;

                    int bytesToWrite = Math.Min(sectorSize, streamData.Length - srcOffset);
                    output.Write(streamData, srcOffset, bytesToWrite);

                    if (bytesToWrite < sectorSize)
                        output.Write(new byte[sectorSize - bytesToWrite], 0, sectorSize - bytesToWrite);

                    srcOffset += bytesToWrite;
                }
            }

            // Step 9: Trim or extend the output stream to match the new total sector count
            long newLength = 512L + (long)allocator.TotalSectors * sectorSize;
            if (newLength < originalLength)
            {
                // Zero-fill freed trailing space for security (optional zeroing policy)
                output.SetLength(newLength);
            }
            else if (newLength > originalLength)
            {
                output.SetLength(newLength);
            }
        }

        private static void WriteDirectoryEntry(Stream output, DirectoryEntryModel entry, int? overrideStartingSector = null)
        {
            byte[] data = new byte[128];

            // Name (UTF-16LE, null-terminated)
            if (!string.IsNullOrEmpty(entry.Name))
            {
                byte[] nameBytes = Encoding.Unicode.GetBytes(entry.Name + "\0");
                int nameLen = Math.Min(nameBytes.Length, 64);
                Buffer.BlockCopy(nameBytes, 0, data, 0, nameLen);
                data[64] = (byte)(nameLen & 0xFF);
                data[65] = (byte)((nameLen >> 8) & 0xFF);
            }

            data[66] = (byte)entry.ObjectType;
            data[67] = (byte)entry.Color;

            WriteInt32Le(data, 68, entry.LeftSibling);
            WriteInt32Le(data, 72, entry.RightSibling);
            WriteInt32Le(data, 76, entry.Child);

            // CLSID (16 bytes at offset 80)
            byte[] clsidBytes = entry.Clsid.ToByteArray();
            Buffer.BlockCopy(clsidBytes, 0, data, 80, 16);

            WriteInt32Le(data, 96, (int)entry.StateBits);
            WriteInt64Le(data, 100, entry.CreationTime);
            WriteInt64Le(data, 108, entry.ModifiedTime);
            WriteInt32Le(data, 116, overrideStartingSector ?? entry.StartingSector);
            WriteInt64Le(data, 120, entry.StreamSize);

            output.Write(data, 0, 128);
        }

        private static void WriteInt32Le(byte[] data, int offset, int value)
        {
            data[offset] = (byte)(value & 0xFF);
            data[offset + 1] = (byte)((value >> 8) & 0xFF);
            data[offset + 2] = (byte)((value >> 16) & 0xFF);
            data[offset + 3] = (byte)((value >> 24) & 0xFF);
        }

        private static void WriteInt64Le(byte[] data, int offset, long value)
        {
            WriteInt32Le(data, offset, (int)(value & 0xFFFFFFFF));
            WriteInt32Le(data, offset + 4, (int)((value >> 32) & 0xFFFFFFFF));
        }
    }
}