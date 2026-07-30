using System;
using System.Collections.Generic;
using DRIT.Mail.Msg.Office.Compound.Core;

namespace DRIT.Mail.Msg.Office.Compound.Write
{
    /// <summary>
    /// Manages sector allocation and builds the FAT array for writing new compound files.
    /// Supports both fresh allocation and update-mode with free-sector reuse.
    /// </summary>
    internal sealed class SectorAllocator
    {
        private readonly CompoundVersion _version;
        private readonly int _sectorSize;
        private readonly int _entriesPerFatSector;
        private readonly List<int> _fat;
        private int _nextSector;
        private readonly Queue<int> _freeSectors;
        private bool _updateMode;

        internal SectorAllocator(CompoundVersion version)
        {
            _version = version;
            _sectorSize = SectorMath.GetSectorSize(version);
            _entriesPerFatSector = _sectorSize / 4;
            _fat = new List<int>();
            _nextSector = 0;
            _freeSectors = new Queue<int>();
            _updateMode = false;
        }

        internal CompoundVersion Version => _version;
        internal int SectorSize => _sectorSize;
        internal int EntriesPerFatSector => _entriesPerFatSector;
        internal IReadOnlyList<int> Fat => _fat;
        internal int TotalSectors => _nextSector;
        internal bool IsUpdateMode => _updateMode;

        /// <summary>
        /// Initializes the allocator from an existing FAT for update mode.
        /// Scans for free sectors that can be reused.
        /// </summary>
        internal void LoadFromFat(int[] existingFat, int totalSectors)
        {
            _updateMode = true;
            _fat.Clear();
            _fat.AddRange(existingFat);
            _nextSector = totalSectors;
            _freeSectors.Clear();

            // Scan for free sectors
            for (int i = 0; i < existingFat.Length && i < totalSectors; i++)
            {
                if (existingFat[i] == SidConstants.FREESECT)
                    _freeSectors.Enqueue(i);
            }
        }

        /// <summary>
        /// Allocates a single sector, preferring free sectors in update mode.
        /// Returns the allocated sector index.
        /// </summary>
        internal int AllocateSector(int fatValue)
        {
            int sector;

            // In update mode, try to reuse a free sector first
            if (_updateMode && _freeSectors.Count > 0)
            {
                sector = _freeSectors.Dequeue();
            }
            else
            {
                sector = _nextSector++;
            }

            EnsureFatCapacity(sector);
            _fat[sector] = fatValue;
            return sector;
        }

        /// <summary>
        /// Allocates a chain of sectors for a stream of the given size.
        /// In update mode, prefers free sectors; falls back to appending.
        /// Returns the starting sector index.
        /// </summary>
        internal int AllocateChain(long streamSize, out List<int> chain)
        {
            chain = new List<int>();
            if (streamSize <= 0)
                return SidConstants.NOSTREAM;

            int sectorCount = (int)((streamSize + _sectorSize - 1) / _sectorSize);
            int firstSector = -1;
            int prevSector = -1;

            for (int i = 0; i < sectorCount; i++)
            {
                int sector;

                // In update mode, try to reuse a free sector first
                if (_updateMode && _freeSectors.Count > 0)
                {
                    sector = _freeSectors.Dequeue();
                }
                else
                {
                    sector = _nextSector++;
                }

                EnsureFatCapacity(sector);

                if (i == sectorCount - 1)
                    _fat[sector] = SidConstants.ENDOFCHAIN;
                else
                {
                    // Pre-allocate next sector to link correctly
                    int nextSector;
                    if (_updateMode && _freeSectors.Count > 0)
                    {
                        nextSector = _freeSectors.Peek();
                    }
                    else
                    {
                        nextSector = _nextSector;
                    }
                    _fat[sector] = nextSector;
                }

                if (i == 0)
                    firstSector = sector;

                chain.Add(sector);
                prevSector = sector;
            }

            return firstSector;
        }

        /// <summary>
        /// Frees a chain of sectors by marking them as FREESECT.
        /// Adds them to the free-sector queue for reuse.
        /// </summary>
        internal void FreeChain(int startSector)
        {
            if (startSector == SidConstants.NOSTREAM || startSector < 0)
                return;

            int current = startSector;
            var visited = new HashSet<int>();

            while (current != SidConstants.ENDOFCHAIN && current >= 0 && current < _fat.Count)
            {
                if (!visited.Add(current))
                    break; // Cycle protection

                int next = _fat[current];
                _fat[current] = SidConstants.FREESECT;
                _freeSectors.Enqueue(current);
                current = next;
            }
        }

        /// <summary>
        /// Frees a chain of mini sectors by marking them as FREESECT in the mini FAT.
        /// </summary>
        internal static void FreeMiniChain(List<int> miniFat, int startSector)
        {
            if (miniFat == null || startSector == SidConstants.NOSTREAM || startSector < 0)
                return;

            int current = startSector;
            var visited = new HashSet<int>();

            while (current != SidConstants.ENDOFCHAIN && current >= 0 && current < miniFat.Count)
            {
                if (!visited.Add(current))
                    break;

                int next = miniFat[current];
                miniFat[current] = SidConstants.FREESECT;
                current = next;
            }
        }

        /// <summary>
        /// Gets the count of free sectors available for reuse.
        /// </summary>
        internal int FreeSectorCount => _freeSectors.Count;

        /// <summary>
        /// Performs compaction: moves data sectors to fill gaps and updates FAT.
        /// Returns the new total sector count after compaction.
        /// Only meaningful in update mode.
        /// </summary>
        internal int Compact()
        {
            if (!_updateMode || _fat.Count == 0)
                return _nextSector;

            // Build a list of allocated (non-free) sector indices
            var allocated = new List<int>();
            for (int i = 0; i < _fat.Count; i++)
            {
                if (_fat[i] != SidConstants.FREESECT)
                    allocated.Add(i);
            }

            if (allocated.Count == 0)
            {
                _nextSector = 0;
                _freeSectors.Clear();
                return 0;
            }

            // Build a remapping: old index -> new index
            var remap = new Dictionary<int, int>();
            for (int newIdx = 0; newIdx < allocated.Count; newIdx++)
            {
                remap[allocated[newIdx]] = newIdx;
            }

            // Build new FAT
            var newFat = new List<int>();
            for (int i = 0; i < allocated.Count; i++)
            {
                int oldIdx = allocated[i];
                int oldValue = _fat[oldIdx];

                int newValue;
                if (oldValue == SidConstants.ENDOFCHAIN ||
                    oldValue == SidConstants.FATSECT ||
                    oldValue == SidConstants.DIFSECT ||
                    oldValue == SidConstants.FREESECT)
                {
                    newValue = oldValue;
                }
                else if (remap.TryGetValue(oldValue, out int mapped))
                {
                    newValue = mapped;
                }
                else
                {
                    newValue = oldValue; // Keep as-is (shouldn't happen)
                }

                newFat.Add(newValue);
            }

            _fat.Clear();
            _fat.AddRange(newFat);
            _nextSector = newFat.Count;
            _freeSectors.Clear();

            return _nextSector;
        }

        /// <summary>
        /// Returns the remapping of old sector indices to new indices after compaction.
        /// Only valid after calling Compact().
        /// </summary>
        internal Dictionary<int, int> GetCompactionRemap()
        {
            var remap = new Dictionary<int, int>();
            for (int i = 0; i < _fat.Count; i++)
                remap[i] = i;
            return remap;
        }

        // ---- Existing methods below (unchanged) ----

        /// <summary>
        /// Allocates FAT sectors to cover all allocated data sectors.
        /// </summary>
        internal List<int> AllocateFatSectors()
        {
            var fatSectors = new List<int>();

            // Calculate how many FAT sectors are needed
            int totalSectors = _nextSector;
            int fatCount = CalculateFatSectorCount(totalSectors);

            // Allocate FAT sectors at the end
            for (int i = 0; i < fatCount; i++)
            {
                int fatSector = AllocateSector(SidConstants.FATSECT);
                fatSectors.Add(fatSector);
            }

            return fatSectors;
        }

        /// <summary>
        /// Allocates DIFAT sectors if needed and returns their indices.
        /// </summary>
        internal List<int> AllocateDifatSectors(List<int> fatSectors)
        {
            var difatSectors = new List<int>();

            if (fatSectors.Count <= SectorMath.HeaderFatEntryCount)
                return difatSectors;

            int entriesPerDifat = SectorMath.DifatEntriesPerSector(_version);
            int remaining = fatSectors.Count - SectorMath.HeaderFatEntryCount;
            int difatCount = (remaining + entriesPerDifat - 1) / entriesPerDifat;

            for (int i = 0; i < difatCount; i++)
            {
                int sector = AllocateSector(SidConstants.DIFSECT);
                difatSectors.Add(sector);
            }

            return difatSectors;
        }

        /// <summary>
        /// Allocates the directory sector chain.
        /// </summary>
        internal int AllocateDirectorySectors(int directoryEntryCount, out int sectorCount)
        {
            int entriesPerSector = _sectorSize / 128;
            sectorCount = (directoryEntryCount + entriesPerSector - 1) / entriesPerSector;

            if (sectorCount == 0)
            {
                sectorCount = 1; // At least one sector for root
            }

            return AllocateChain(sectorCount * _sectorSize, out _);
        }

        /// <summary>
        /// Allocates the mini stream if needed.
        /// </summary>
        internal int AllocateMiniStream(long miniStreamSize, out int sectorCount)
        {
            if (miniStreamSize <= 0)
            {
                sectorCount = 0;
                return SidConstants.NOSTREAM;
            }

            int firstSector = AllocateChain(miniStreamSize, out List<int> chain);
            sectorCount = chain.Count;
            return firstSector;
        }

        /// <summary>
        /// Allocates Mini FAT sectors if needed.
        /// </summary>
        internal List<int> AllocateMiniFatSectors(int miniStreamSize)
        {
            var sectors = new List<int>();
            if (miniStreamSize <= 0)
                return sectors;

            int miniSectorCount = (miniStreamSize + SectorMath.MiniSectorSize - 1) / SectorMath.MiniSectorSize;
            int entriesPerFatSector = _sectorSize / 4;
            int fatSectorCount = (miniSectorCount + entriesPerFatSector - 1) / entriesPerFatSector;

            for (int i = 0; i < fatSectorCount; i++)
            {
                int sector = AllocateSector(SidConstants.FATSECT);
                sectors.Add(sector);
            }

            return sectors;
        }

        /// <summary>
        /// Builds the final FAT array with all entries properly set.
        /// </summary>
        internal int[] BuildFatArray()
        {
            int[] result = new int[_fat.Count];
            for (int i = 0; i < _fat.Count; i++)
                result[i] = _fat[i];
            return result;
        }

        private void EnsureFatCapacity(int sectorIndex)
        {
            while (_fat.Count <= sectorIndex)
                _fat.Add(SidConstants.FREESECT);
        }

        private int CalculateFatSectorCount(int totalSectors)
        {
            int fatCount = 0;
            int previousFatCount;
            do
            {
                previousFatCount = fatCount;
                int totalWithFat = totalSectors + fatCount;
                fatCount = (totalWithFat + _entriesPerFatSector - 1) / _entriesPerFatSector;
            }
            while (fatCount != previousFatCount);
            return fatCount;
        }
    }
}