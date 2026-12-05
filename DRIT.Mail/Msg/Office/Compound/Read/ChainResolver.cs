using System;
using System.Collections.Generic;
using DRIT.Mail.Msg.Office.Compound.Core;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Resolves sector chains from the FAT array with cycle detection,
    /// bounds validation, and overlap detection.
    /// </summary>
    internal sealed class ChainResolver
    {
        private readonly int[] _fat;
        private readonly int _maxValidSector;

        internal ChainResolver(int[] fat, int maxValidSector)
        {
            _fat = fat ?? throw new ArgumentNullException(nameof(fat));
            _maxValidSector = maxValidSector > 0 ? maxValidSector : fat.Length;
        }

        /// <summary>
        /// The total number of entries in the FAT.
        /// </summary>
        internal int FatEntryCount => _fat.Length;

        /// <summary>
        /// Traverses a sector chain starting at <paramref name="startSector"/>.
        /// Returns the ordered list of sector indices in the chain.
        /// Throws on cycle, out-of-bounds, or unexpected termination.
        /// </summary>
        /// <param name="startSector">The start sector used by the operation.</param>
        internal List<int> TraverseChain(int startSector)
        {
            var chain = new List<int>();
            var visited = new HashSet<int>();

            int current = startSector;

            while (current != SidConstants.ENDOFCHAIN)
            {
                // FREESECT in the middle of a chain is invalid
                if (current == SidConstants.FREESECT)
                    throw new CompoundException(
                        CompoundErrorCode.ChainTerminationError,
                        $"Unexpected FREESECT ({SidConstants.FREESECT}) in sector chain starting at {startSector}.");

                // Must be a valid sector number
                if (current < 0)
                    throw new CompoundException(
                        CompoundErrorCode.SectorOutOfRange,
                        $"Invalid sector number {current} in chain starting at {startSector}.");

                if (current >= _maxValidSector)
                    throw new CompoundException(
                        CompoundErrorCode.SectorOutOfRange,
                        $"Sector {current} exceeds maximum valid sector {_maxValidSector - 1} in chain starting at {startSector}.");

                // Cycle detection
                if (!visited.Add(current))
                    throw new CompoundException(
                        CompoundErrorCode.ChainCycleDetected,
                        $"Cycle detected in sector chain starting at {startSector}. Sector {current} appears twice.");

                chain.Add(current);

                // Read next pointer from FAT
                if (current >= _fat.Length)
                    throw new CompoundException(
                        CompoundErrorCode.SectorOutOfRange,
                        $"FAT entry for sector {current} is out of range (FAT has {_fat.Length} entries).");

                int next = _fat[current];

                // Validate next pointer is a valid chain value
                if (next != SidConstants.ENDOFCHAIN &&
                    next != SidConstants.FREESECT &&
                    (next < 0 || next >= _maxValidSector))
                    throw new CompoundException(
                        CompoundErrorCode.SectorOutOfRange,
                        $"FAT[{current}] = {next} is out of valid range in chain starting at {startSector}.");

                current = next;
            }

            return chain;
        }

        /// <summary>
        /// Validates that no sector appears in more than one of the given chains.
        /// Returns a list of overlap descriptions (empty if no overlaps).
        /// </summary>
        /// <param name="chains">Specifies the chains value.</param>
        internal List<string> DetectOverlaps(IEnumerable<IEnumerable<int>> chains)
        {
            var overlaps = new List<string>();
            var sectorToChain = new Dictionary<int, int>();

            int chainIndex = 0;
            foreach (var chain in chains)
            {
                foreach (int sector in chain)
                {
                    if (sectorToChain.TryGetValue(sector, out int previousChain))
                    {
                        overlaps.Add(
                            $"Sector {sector} is shared between chain #{previousChain} and chain #{chainIndex}.");
                    }
                    else
                    {
                        sectorToChain[sector] = chainIndex;
                    }
                }
                chainIndex++;
            }

            return overlaps;
        }

        /// <summary>
        /// Validates that a chain's length matches the expected number of sectors
        /// needed to hold <paramref name="streamSize"/> bytes.
        /// Returns null if valid, or an error message if the count is wrong.
        /// </summary>
        /// <param name="chain">Specifies the chain value.</param>
        /// <param name="streamSize">The stream size used by the operation.</param>
        /// <param name="sectorSize">The sector size used by the operation.</param>
        internal string? ValidateChainLength(List<int> chain, long streamSize, int sectorSize)
        {
            if (streamSize == 0)
            {
                if (chain.Count > 0)
                    return $"Stream size is 0 but chain has {chain.Count} sectors.";
                return null;
            }

            int expectedSectors = (int)((streamSize + sectorSize - 1) / sectorSize);
            if (chain.Count != expectedSectors)
                return $"Expected {expectedSectors} sectors for stream of size {streamSize} (sector size {sectorSize}), but chain has {chain.Count} sectors.";

            return null;
        }
    }
}
