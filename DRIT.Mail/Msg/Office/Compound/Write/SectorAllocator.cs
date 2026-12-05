using System;
using System.Collections.Generic;
using DRIT.Mail.Msg.Office.Compound.Core;

namespace DRIT.Mail.Msg.Office.Compound.Write
{
    /// <summary>
    ///     Plans the sectors of a compound file that is written: chains of sectors one after the other, and the sectors of
    ///     the FAT and the DIFAT for all of them.
    /// </summary>
    internal sealed class SectorAllocator
    {
        private readonly CompoundVersion _version;
        private readonly int _sectorSize;
        private readonly int _entriesPerFatSector;
        private readonly List<int> _fat;
        private int _nextSector;

        internal SectorAllocator(CompoundVersion version)
        {
            _version = version;
            _sectorSize = SectorMath.GetSectorSize(version);
            _entriesPerFatSector = _sectorSize / 4;
            _fat = new List<int>();
            _nextSector = 0;
        }

        /// <summary>The number of sectors that are allocated.</summary>
        internal int TotalSectors => _nextSector;

        /// <summary>Allocates one sector and gives it its entry in the FAT.</summary>
        /// <param name="fatValue">The entry of the sector in the FAT (the next sector, or a marker).</param>
        internal int AllocateSector(int fatValue)
        {
            int sector = _nextSector++;
            EnsureFatCapacity(sector);
            _fat[sector] = fatValue;
            return sector;
        }

        /// <summary>
        ///     Allocates a chain of sectors that holds a number of bytes: one after the other, each pointing to the next one, the
        ///     last one ending the chain.
        /// </summary>
        /// <param name="streamSize">The number of bytes.</param>
        /// <param name="chain">The sectors of the chain, in order.</param>
        /// <returns>The first sector, or <see cref="SidConstants.NOSTREAM"/> for no bytes.</returns>
        internal int AllocateChain(long streamSize, out List<int> chain)
        {
            chain = new List<int>();
            if (streamSize <= 0)
                return SidConstants.NOSTREAM;

            int sectorCount = (int)((streamSize + _sectorSize - 1) / _sectorSize);
            for (int i = 0; i < sectorCount; i++)
            {
                int sector = _nextSector++;
                EnsureFatCapacity(sector);
                _fat[sector] = i == sectorCount - 1 ? SidConstants.ENDOFCHAIN : sector + 1;
                chain.Add(sector);
            }

            return chain[0];
        }

        /// <summary>
        ///     Allocates the sectors that hold the mini FAT (one 4 byte entry for each mini sector). They are an ordinary chain in
        ///     the FAT: each one points to the next one and the last one ends the chain.
        /// </summary>
        /// <param name="miniSectorCount">The number of mini sectors that the mini stream has.</param>
        internal List<int> AllocateMiniFatChain(int miniSectorCount)
        {
            var sectors = new List<int>();
            if (miniSectorCount <= 0)
                return sectors;

            int sectorCount = (miniSectorCount + _entriesPerFatSector - 1) / _entriesPerFatSector;
            AllocateChain((long)sectorCount * _sectorSize, out sectors);
            return sectors;
        }

        /// <summary>
        ///     Allocates the sectors of the FAT and of the DIFAT for everything that is allocated so far. The FAT has an entry
        ///     for every sector including its own sectors and the DIFAT sectors, and the DIFAT is needed when there are more than
        ///     109 FAT sectors, so the counts are worked out together.
        /// </summary>
        internal void AllocateFatAndDifatSectors(out List<int> fatSectors, out List<int> difatSectors)
        {
            int others = _nextSector;
            int entriesPerDifat = SectorMath.DifatEntriesPerSector(_version);
            int fatCount = 0;
            int difatCount = 0;
            while (true)
            {
                int neededFat = (others + fatCount + difatCount + _entriesPerFatSector - 1) / _entriesPerFatSector;
                int neededDifat = neededFat > SectorMath.HeaderFatEntryCount
                    ? (neededFat - SectorMath.HeaderFatEntryCount + entriesPerDifat - 1) / entriesPerDifat
                    : 0;
                if (neededFat == fatCount && neededDifat == difatCount)
                    break;
                fatCount = neededFat;
                difatCount = neededDifat;
            }

            fatSectors = new List<int>();
            for (int i = 0; i < fatCount; i++)
                fatSectors.Add(AllocateSector(SidConstants.FATSECT));

            difatSectors = new List<int>();
            for (int i = 0; i < difatCount; i++)
                difatSectors.Add(AllocateSector(SidConstants.DIFSECT));
        }

        /// <summary>The FAT as it is planned.</summary>
        internal int[] BuildFatArray()
        {
            return _fat.ToArray();
        }

        private void EnsureFatCapacity(int sectorIndex)
        {
            while (_fat.Count <= sectorIndex)
                _fat.Add(SidConstants.FREESECT);
        }
    }
}
