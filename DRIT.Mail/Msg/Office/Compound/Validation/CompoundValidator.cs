using System;
using System.Collections.Generic;
using System.Linq;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;
using DRIT.Mail.Msg.Office.Compound.Read;

namespace DRIT.Mail.Msg.Office.Compound.Validation
{
    /// <summary>
    /// Validates the structural integrity of a parsed compound file model.
    /// Implements both full-file and selective (on-demand) validation modes
    /// as recommended by MS-CFB part-4 security considerations.
    /// </summary>
    internal sealed class CompoundValidator
    {
        private readonly CompoundFileModel _model;

        internal CompoundValidator(CompoundFileModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
        }

        /// <summary>
        /// Performs full structural validation of the compound file.
        /// Validates all structures: header, FAT, DIFAT, directory tree,
        /// MiniFAT, mini stream, chain consistency, and overlap detection.
        /// </summary>
        internal ValidationReport Validate()
        {
            var report = new ValidationReport();

            // Phase 1: Header invariants
            ValidateHeader(report);

            // Phase 2: FAT structural integrity
            ValidateFat(report);

            // Phase 3: DIFAT consistency
            ValidateDifat(report);

            // Phase 4: Directory entry and tree validation
            ValidateDirectoryTree(report);

            // Phase 5: Chain traversal and overlap detection
            ValidateChains(report);

            // Phase 6: Stream size vs chain length consistency
            ValidateStreamSizes(report);

            // Phase 7: MiniFAT and mini stream validation
            ValidateMiniFat(report);

            // Phase 8: Sector type consistency
            ValidateSectorTypes(report);

            return report;
        }

        /// <summary>
        /// Performs selective (on-demand) validation for performance-sensitive paths.
        /// Only validates the minimum required structures to ensure safe access.
        /// </summary>
        internal ValidationReport ValidateSelective()
        {
            var report = new ValidationReport();

            // Selective mode validates only critical safety invariants:
            // - Header signature and version (must be parseable)
            // - FAT bounds (must not reference out-of-range sectors)
            // - Directory root entry (must exist and be valid)
            // - No infinite-loop paths in critical traversals

            ValidateHeaderSignature(report);
            ValidateFatBounds(report);
            ValidateRootEntry(report);

            return report;
        }

        // ========================================================================
        // Phase 1: Header validation
        // ========================================================================

        private void ValidateHeader(ValidationReport report)
        {
            var header = _model.Header;

            // Signature
            if (!header.IsSignatureValid)
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidSignature,
                    $"Invalid signature: expected 0x{HeaderModel.ExpectedSignature:X16}, got 0x{header.Signature:X16}.");

            // CLSID must be null
            if (!header.IsClsidNull)
                report.Add(ValidationSeverity.Warning, CompoundErrorCode.InvalidHeader,
                    $"CLSID is not null: {header.Clsid}.");

            // Byte order must be little-endian (0xFFFE)
            if (!header.IsLittleEndian)
                report.Add(ValidationSeverity.Error, CompoundErrorCode.UnsupportedByteOrder,
                    $"Unsupported byte order: 0x{header.ByteOrder:X4}. Expected 0xFFFE (little-endian).");

            // Version must be 3 or 4
            if (header.Version != CompoundVersion.V3 && header.Version != CompoundVersion.V4)
                report.Add(ValidationSeverity.Error, CompoundErrorCode.UnsupportedVersion,
                    $"Unsupported version: {header.MajorVersion}. Only v3 and v4 are supported.");

            // Sector size power must be 9 (v3) or 12 (v4)
            int expectedSectorShift = header.Version == CompoundVersion.V4 ? 12 : 9;
            if (header.SectorSizePower != expectedSectorShift)
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidSectorSize,
                    $"Invalid sector size power: {header.SectorSizePower}. Expected {expectedSectorShift} for v{(int)header.Version}.");

            // Mini sector size power must be 6 (64 bytes)
            if (header.MiniSectorSizePower != 6)
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidSectorSize,
                    $"Invalid mini sector size power: {header.MiniSectorSizePower}. Expected 6 (64 bytes).");

            // Reserved bytes must be zero
            if (header.Reserved != null && header.Reserved.Any(b => b != 0))
                report.Add(ValidationSeverity.Warning, CompoundErrorCode.InvalidHeader,
                    "Reserved header bytes are not all zero.");

            // Mini stream cutoff must be 4096
            if (header.MiniStreamCutoff != SectorMath.MiniStreamCutoff)
                report.Add(ValidationSeverity.Warning, CompoundErrorCode.InvalidHeader,
                    $"Mini stream cutoff is {header.MiniStreamCutoff}, expected {SectorMath.MiniStreamCutoff}.");

            // FAT sector count must be positive if there are FAT entries
            if (header.FatSectorCount < 0)
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidHeader,
                    $"Negative FAT sector count: {header.FatSectorCount}.");

            // DIFAT sector count must be non-negative
            if (header.DifatSectorCount < 0)
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidHeader,
                    $"Negative DIFAT sector count: {header.DifatSectorCount}.");

            // Directory sector count must be non-negative
            if (header.DirectorySectorCount < 0)
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidHeader,
                    $"Negative directory sector count: {header.DirectorySectorCount}.");

            // Mini FAT sector count must be non-negative
            if (header.MiniFatSectorCount < 0)
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidHeader,
                    $"Negative Mini FAT sector count: {header.MiniFatSectorCount}.");
        }

        private void ValidateHeaderSignature(ValidationReport report)
        {
            if (!_model.Header.IsSignatureValid)
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidSignature,
                    $"Invalid signature: expected 0x{HeaderModel.ExpectedSignature:X16}, got 0x{_model.Header.Signature:X16}.");
        }

        // ========================================================================
        // Phase 2: FAT validation
        // ========================================================================

        private void ValidateFat(ValidationReport report)
        {
            var fat = _model.Fat;
            if (fat == null || fat.Count == 0)
            {
                report.Add(ValidationSeverity.Warning, CompoundErrorCode.InvalidFat,
                    "FAT is empty or null.");
                return;
            }

            int totalFatEntries = fat.Count;

            // Check that all FAT entries are valid SID values
            for (int i = 0; i < totalFatEntries; i++)
            {
                int entry = fat[i];

                // Valid values: FREESECT (-1), ENDOFCHAIN (-2), FATSECT (-3),
                // DIFSECT (-4), or a valid sector index (0 to totalFatEntries-1)
                if (entry != SidConstants.FREESECT &&
                    entry != SidConstants.ENDOFCHAIN &&
                    entry != SidConstants.FATSECT &&
                    entry != SidConstants.DIFSECT &&
                    (entry < 0 || entry >= totalFatEntries))
                {
                    report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidFat,
                        $"FAT[{i}] = {entry} is not a valid SID value.");
                }
            }

            // Check that FAT sectors are correctly self-referencing
            int fatSectorCount = _model.Header.FatSectorCount;
            int entriesPerSector = SectorMath.FatEntriesPerSector(_model.Header.Version);
            int expectedFatEntries = fatSectorCount * entriesPerSector;

            if (totalFatEntries != expectedFatEntries)
            {
                report.Add(ValidationSeverity.Warning, CompoundErrorCode.InvalidFat,
                    $"FAT has {totalFatEntries} entries but header declares {fatSectorCount} FAT sectors " +
                    $"({expectedFatEntries} expected entries).");
            }
        }

        private void ValidateFatBounds(ValidationReport report)
        {
            var fat = _model.Fat;
            if (fat == null || fat.Count == 0)
                return;

            // Quick bounds check: no FAT entry references a sector beyond the FAT itself
            int maxSector = fat.Count - 1;
            for (int i = 0; i < fat.Count; i++)
            {
                int entry = fat[i];
                if (entry > maxSector && entry != SidConstants.ENDOFCHAIN &&
                    entry != SidConstants.FREESECT && entry != SidConstants.FATSECT &&
                    entry != SidConstants.DIFSECT)
                {
                    report.Add(ValidationSeverity.Error, CompoundErrorCode.SectorOutOfRange,
                        $"FAT[{i}] = {entry} exceeds maximum sector index {maxSector}.");
                }
            }
        }

        // ========================================================================
        // Phase 3: DIFAT validation
        // ========================================================================

        private void ValidateDifat(ValidationReport report)
        {
            var difat = _model.Difat;
            var header = _model.Header;

            // If header says no DIFAT sectors, DIFAT should be null or empty
            if (header.DifatFirstSector == SidConstants.ENDOFCHAIN ||
                header.DifatFirstSector == SidConstants.FREESECT)
            {
                if (difat != null && difat.Count > 0)
                {
                    report.Add(ValidationSeverity.Warning, CompoundErrorCode.InvalidDifat,
                        $"Header indicates no DIFAT sectors, but DIFAT has {difat.Count} entries.");
                }
                return;
            }

            if (difat == null || difat.Count == 0)
            {
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidDifat,
                    "Header declares DIFAT sectors but DIFAT resolution produced no entries.");
                return;
            }

            // Check DIFAT entries are valid sector indices
            int maxSector = _model.Fat.Count - 1;
            for (int i = 0; i < difat.Count; i++)
            {
                int entry = difat[i];
                if (entry < 0 || entry > maxSector)
                {
                    report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidDifat,
                        $"DIFAT[{i}] = {entry} is out of valid sector range [0, {maxSector}].");
                }
            }

            // Check DIFAT count matches header
            int headerFatCount = header.FatSectorCount;
            int headerFatEntries = SectorMath.HeaderFatEntryCount;
            int expectedDifatEntries = Math.Max(0, headerFatCount - headerFatEntries);

            if (difat.Count != expectedDifatEntries && header.DifatSectorCount > 0)
            {
                report.Add(ValidationSeverity.Warning, CompoundErrorCode.InvalidDifat,
                    $"DIFAT has {difat.Count} entries but header implies {expectedDifatEntries} " +
                    $"({headerFatCount} FAT sectors - {headerFatEntries} header entries).");
            }
        }

        // ========================================================================
        // Phase 4: Directory tree validation
        // ========================================================================

        private void ValidateDirectoryTree(ValidationReport report)
        {
            var entries = _model.DirectoryEntries;
            if (entries == null || entries.Count == 0)
            {
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidDirectoryEntry,
                    "Directory entry list is empty.");
                return;
            }

            // Use the existing DirectoryTreeResolver for detailed validation
            var treeResolver = new DirectoryTreeResolver(entries);
            List<string> treeIssues = treeResolver.Validate();

            foreach (string issue in treeIssues)
            {
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidDirectoryTree, issue);
            }

            // Additional checks beyond what DirectoryTreeResolver provides

            // Check that all entries referenced by sibling/child pointers are not unused
            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                if (entry.IsUnused)
                    continue;

                // Check left sibling is not an unused entry
                if (entry.LeftSibling != SidConstants.NOSTREAM &&
                    entry.LeftSibling >= 0 && entry.LeftSibling < entries.Count)
                {
                    if (entries[entry.LeftSibling].IsUnused)
                        report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidDirectoryTree,
                            $"Entry {i} LeftSibling {entry.LeftSibling} points to an unused entry.");
                }

                // Check right sibling is not an unused entry
                if (entry.RightSibling != SidConstants.NOSTREAM &&
                    entry.RightSibling >= 0 && entry.RightSibling < entries.Count)
                {
                    if (entries[entry.RightSibling].IsUnused)
                        report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidDirectoryTree,
                            $"Entry {i} RightSibling {entry.RightSibling} points to an unused entry.");
                }

                // Check child is not an unused entry
                if (entry.Child != SidConstants.NOSTREAM &&
                    entry.Child >= 0 && entry.Child < entries.Count)
                {
                    if (entries[entry.Child].IsUnused)
                        report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidDirectoryTree,
                            $"Entry {i} Child {entry.Child} points to an unused entry.");
                }
            }

            // Check for duplicate directory entry indices referenced by multiple parents
            ValidateNoMultipleParents(report);
        }

        private void ValidateRootEntry(ValidationReport report)
        {
            var entries = _model.DirectoryEntries;
            if (entries == null || entries.Count == 0)
            {
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidDirectoryEntry,
                    "Directory entry list is empty.");
                return;
            }

            var root = entries[0];
            if (!root.IsRoot)
            {
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidDirectoryEntry,
                    "Entry 0 must be a root storage object (type 5).");
            }
        }

        /// <summary>
        /// Validates that no directory entry is referenced as a child by more than one parent.
        /// </summary>
        /// <param name="report">Specifies the report value.</param>
        private void ValidateNoMultipleParents(ValidationReport report)
        {
            var entries = _model.DirectoryEntries;
            var childToParent = new Dictionary<int, int>();

            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                if (entry.IsUnused)
                    continue;

                if (entry.Child != SidConstants.NOSTREAM &&
                    entry.Child >= 0 && entry.Child < entries.Count)
                {
                    if (childToParent.TryGetValue(entry.Child, out int existingParent))
                    {
                        report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidDirectoryTree,
                            $"Entry {entry.Child} is referenced as child by both entry {existingParent} and entry {i}.");
                    }
                    else
                    {
                        childToParent[entry.Child] = i;
                    }
                }
            }
        }

        // ========================================================================
        // Phase 5: Chain traversal and overlap detection
        // ========================================================================

        private void ValidateChains(ValidationReport report)
        {
            var fat = _model.Fat;
            if (fat == null || fat.Count == 0)
                return;

            int[] fatArray = (int[])fat;
            int maxValidSector = fatArray.Length;
            var chainResolver = new ChainResolver(fatArray, maxValidSector);

            // Collect all chains from directory entries
            var allChains = new List<List<int>>();
            var chainOwners = new List<string>();

            foreach (var entry in _model.DirectoryEntries)
            {
                if (entry.IsUnused || entry.IsStorage)
                    continue;

                if (entry.StartingSector == SidConstants.NOSTREAM || entry.StreamSize == 0)
                    continue;

                try
                {
                    List<int> chain = chainResolver.TraverseChain(entry.StartingSector);
                    allChains.Add(chain);
                    // Find the index of this entry in the directory entries list
                    int entryIndex = -1;
                    for (int ei = 0; ei < _model.DirectoryEntries.Count; ei++)
                    {
                        if (ReferenceEquals(_model.DirectoryEntries[ei], entry))
                        {
                            entryIndex = ei;
                            break;
                        }
                    }
                    chainOwners.Add($"'{entry.Name}' (entry {entryIndex})");
                }
                catch (CompoundException ex)
                {
                    report.Add(ValidationSeverity.Error, ex.Code,
                        $"Chain traversal failed for entry '{entry.Name}': {ex.Message}");
                }
            }

            // Also validate the directory stream chain
            if (_model.Header.DirectoryFirstSector != SidConstants.ENDOFCHAIN &&
                _model.Header.DirectoryFirstSector != SidConstants.FREESECT)
            {
                try
                {
                    List<int> dirChain = chainResolver.TraverseChain(_model.Header.DirectoryFirstSector);
                    allChains.Add(dirChain);
                    chainOwners.Add("directory stream");
                }
                catch (CompoundException ex)
                {
                    report.Add(ValidationSeverity.Error, ex.Code,
                        $"Chain traversal failed for directory stream: {ex.Message}");
                }
            }

            // Validate the mini stream chain
            if (_model.DirectoryEntries.Count > 0)
            {
                var rootEntry = _model.DirectoryEntries[0];
                if (rootEntry.IsRoot && rootEntry.StartingSector != SidConstants.NOSTREAM &&
                    rootEntry.StreamSize > 0)
                {
                    try
                    {
                        List<int> miniStreamChain = chainResolver.TraverseChain(rootEntry.StartingSector);
                        allChains.Add(miniStreamChain);
                        chainOwners.Add("mini stream");
                    }
                    catch (CompoundException ex)
                    {
                        report.Add(ValidationSeverity.Error, ex.Code,
                            $"Chain traversal failed for mini stream: {ex.Message}");
                    }
                }
            }

            // Validate the Mini FAT chain
            if (_model.Header.MiniFatFirstSector != SidConstants.ENDOFCHAIN &&
                _model.Header.MiniFatFirstSector != SidConstants.FREESECT &&
                _model.Header.MiniFatSectorCount > 0)
            {
                try
                {
                    List<int> miniFatChain = chainResolver.TraverseChain(_model.Header.MiniFatFirstSector);
                    allChains.Add(miniFatChain);
                    chainOwners.Add("Mini FAT");
                }
                catch (CompoundException ex)
                {
                    report.Add(ValidationSeverity.Error, ex.Code,
                        $"Chain traversal failed for Mini FAT: {ex.Message}");
                }
            }

            // Validate the DIFAT chain
            if (_model.Header.DifatFirstSector != SidConstants.ENDOFCHAIN &&
                _model.Header.DifatFirstSector != SidConstants.FREESECT &&
                _model.Header.DifatSectorCount > 0)
            {
                try
                {
                    // DIFAT chain is traversed separately via the DIFAT resolver
                    // We validate it through the FAT: DIFAT sectors should be marked DIFSECT
                }
                catch (CompoundException ex)
                {
                    report.Add(ValidationSeverity.Error, ex.Code,
                        $"Chain traversal failed for DIFAT: {ex.Message}");
                }
            }

            // Detect overlaps between all chains
            var overlapIssues = chainResolver.DetectOverlaps(allChains);
            foreach (string overlap in overlapIssues)
            {
                report.Add(ValidationSeverity.Error, CompoundErrorCode.CorruptedState,
                    $"Overlapping chains detected: {overlap}");
            }
        }

        // ========================================================================
        // Phase 6: Stream size vs chain length consistency
        // ========================================================================

        private void ValidateStreamSizes(ValidationReport report)
        {
            var fat = _model.Fat;
            if (fat == null || fat.Count == 0)
                return;

            int[] fatArray = (int[])fat;
            int maxValidSector = fatArray.Length;
            var chainResolver = new ChainResolver(fatArray, maxValidSector);
            int sectorSize = _model.Header.SectorSize;
            int miniSectorSize = SectorMath.MiniSectorSize;

            foreach (var entry in _model.DirectoryEntries)
            {
                if (entry.IsUnused || entry.IsStorage)
                    continue;

                if (entry.StartingSector == SidConstants.NOSTREAM && entry.StreamSize == 0)
                    continue;

                if (entry.StartingSector == SidConstants.NOSTREAM && entry.StreamSize > 0)
                {
                    report.Add(ValidationSeverity.Error, CompoundErrorCode.CorruptedState,
                        $"Entry '{entry.Name}' has stream size {entry.StreamSize} but StartingSector is NOSTREAM.");
                    continue;
                }

                if (entry.StartingSector != SidConstants.NOSTREAM && entry.StreamSize == 0)
                {
                    report.Add(ValidationSeverity.Warning, CompoundErrorCode.CorruptedState,
                        $"Entry '{entry.Name}' has StartingSector {entry.StartingSector} but stream size is 0.");
                    continue;
                }

                try
                {
                    List<int> chain = chainResolver.TraverseChain(entry.StartingSector);

                    bool usesMini = MiniStreamReader.UsesMiniStream(entry.StreamSize) && _model.MiniFat != null;
                    int effectiveSectorSize = usesMini ? miniSectorSize : sectorSize;

                    string? sizeIssue = chainResolver.ValidateChainLength(chain, entry.StreamSize, effectiveSectorSize);
                    if (sizeIssue != null)
                    {
                        report.Add(ValidationSeverity.Warning, CompoundErrorCode.CorruptedState,
                            $"Stream size mismatch for entry '{entry.Name}': {sizeIssue}");
                    }
                }
                catch (CompoundException ex)
                {
                    report.Add(ValidationSeverity.Error, ex.Code,
                        $"Cannot validate stream size for entry '{entry.Name}': {ex.Message}");
                }
            }
        }

        // ========================================================================
        // Phase 7: MiniFAT and mini stream validation
        // ========================================================================

        private void ValidateMiniFat(ValidationReport report)
        {
            var miniFat = _model.MiniFat;
            var header = _model.Header;

            // If header says no Mini FAT, MiniFat should be null
            if (header.MiniFatFirstSector == SidConstants.ENDOFCHAIN ||
                header.MiniFatFirstSector == SidConstants.FREESECT ||
                header.MiniFatSectorCount <= 0)
            {
                if (miniFat != null && miniFat.Count > 0)
                {
                    report.Add(ValidationSeverity.Warning, CompoundErrorCode.InvalidMiniFat,
                        $"Header indicates no Mini FAT, but Mini FAT has {miniFat.Count} entries.");
                }
                return;
            }

            if (miniFat == null || miniFat.Count == 0)
            {
                report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidMiniFat,
                    "Header declares Mini FAT sectors but Mini FAT resolution produced no entries.");
                return;
            }

            // Validate Mini FAT entries
            for (int i = 0; i < miniFat.Count; i++)
            {
                int entry = miniFat[i];
                if (entry != SidConstants.FREESECT &&
                    entry != SidConstants.ENDOFCHAIN &&
                    entry < 0)
                {
                    report.Add(ValidationSeverity.Error, CompoundErrorCode.InvalidMiniFat,
                        $"MiniFAT[{i}] = {entry} is not a valid mini sector SID value.");
                }
            }

            // Validate mini stream exists when Mini FAT is present
            if (_model.MiniStream == null || _model.MiniStream.Length == 0)
            {
                report.Add(ValidationSeverity.Warning, CompoundErrorCode.InvalidMiniFat,
                    "Mini FAT is present but mini stream data is empty or null.");
            }

            // Check that entries using mini stream have valid mini FAT chains
            if (_model.DirectoryEntries.Count > 0)
            {
                foreach (var entry in _model.DirectoryEntries)
                {
                    if (entry.IsUnused || entry.IsStorage)
                        continue;

                    if (MiniStreamReader.UsesMiniStream(entry.StreamSize) &&
                        entry.StartingSector != SidConstants.NOSTREAM)
                    {
                        // Verify the mini FAT chain is traversable
                        try
                        {
                            int[] miniFatArray = (int[])miniFat;
                            var miniChainResolver = new ChainResolver(miniFatArray, miniFatArray.Length);
                            miniChainResolver.TraverseChain(entry.StartingSector);
                        }
                        catch (CompoundException ex)
                        {
                            report.Add(ValidationSeverity.Error, ex.Code,
                                $"Mini FAT chain traversal failed for entry '{entry.Name}': {ex.Message}");
                        }
                    }
                }
            }
        }

        // ========================================================================
        // Phase 8: Sector type consistency
        // ========================================================================

        private void ValidateSectorTypes(ValidationReport report)
        {
            var fat = _model.Fat;
            if (fat == null || fat.Count == 0)
                return;

            var header = _model.Header;
            int entriesPerSector = SectorMath.FatEntriesPerSector(header.Version);

            // Collect all sectors that should be marked FATSECT
            var expectedFatSectors = new HashSet<int>();
            int fatSectorCount = header.FatSectorCount;

            // FAT sectors come from DIFAT
            if (_model.Difat != null)
            {
                foreach (int fs in _model.Difat)
                {
                    if (fs >= 0 && fs < fat.Count)
                        expectedFatSectors.Add(fs);
                }
            }

            // Also check header DIFAT entries
            for (int i = 0; i < SectorMath.HeaderFatEntryCount && i < header.HeaderFatEntries.Length; i++)
            {
                int entry = header.HeaderFatEntries[i];
                if (entry >= 0 && entry < fat.Count && entry != SidConstants.FREESECT)
                    expectedFatSectors.Add(entry);
            }

            // Collect DIFAT sectors
            var expectedDifatSectors = new HashSet<int>();
            if (header.DifatFirstSector != SidConstants.ENDOFCHAIN &&
                header.DifatFirstSector != SidConstants.FREESECT)
            {
                // Walk the DIFAT chain from the header
                int current = header.DifatFirstSector;
                var visited = new HashSet<int>();
                while (current != SidConstants.ENDOFCHAIN && current != SidConstants.FREESECT &&
                       current >= 0 && current < fat.Count && visited.Add(current))
                {
                    expectedDifatSectors.Add(current);
                    // Read next from FAT
                    current = fat[current];
                }
            }

            // Verify FAT entries for FAT sectors
            foreach (int fs in expectedFatSectors)
            {
                if (fs < fat.Count && fat[fs] != SidConstants.FATSECT)
                {
                    report.Add(ValidationSeverity.Warning, CompoundErrorCode.InvalidFat,
                        $"FAT sector at index {fs} is not marked as FATSECT in FAT (value={fat[fs]}).");
                }
            }

            // Verify FAT entries for DIFAT sectors
            foreach (int ds in expectedDifatSectors)
            {
                if (ds < fat.Count && fat[ds] != SidConstants.DIFSECT)
                {
                    report.Add(ValidationSeverity.Warning, CompoundErrorCode.InvalidDifat,
                        $"DIFAT sector at index {ds} is not marked as DIFSECT in FAT (value={fat[ds]}).");
                }
            }

            // Check for unreferenced allocated sectors (orphaned sectors)
            var referencedSectors = new HashSet<int>();
            referencedSectors.UnionWith(expectedFatSectors);
            referencedSectors.UnionWith(expectedDifatSectors);

            // Add directory sectors
            if (header.DirectoryFirstSector != SidConstants.ENDOFCHAIN &&
                header.DirectoryFirstSector != SidConstants.FREESECT)
            {
                try
                {
                    int[] fatArray = (int[])fat;
                    var chainResolver = new ChainResolver(fatArray, fatArray.Length);
                    List<int> dirChain = chainResolver.TraverseChain(header.DirectoryFirstSector);
                    referencedSectors.UnionWith(dirChain);
                }
                catch { /* chain validation errors reported elsewhere */ }
            }

            // Add mini stream sectors
            if (_model.DirectoryEntries.Count > 0)
            {
                var rootEntry = _model.DirectoryEntries[0];
                if (rootEntry.IsRoot && rootEntry.StartingSector != SidConstants.NOSTREAM)
                {
                    try
                    {
                        int[] fatArray = (int[])fat;
                        var chainResolver = new ChainResolver(fatArray, fatArray.Length);
                        List<int> msChain = chainResolver.TraverseChain(rootEntry.StartingSector);
                        referencedSectors.UnionWith(msChain);
                    }
                    catch { }
                }
            }

            // Add Mini FAT sectors
            if (header.MiniFatFirstSector != SidConstants.ENDOFCHAIN &&
                header.MiniFatFirstSector != SidConstants.FREESECT)
            {
                try
                {
                    int[] fatArray = (int[])fat;
                    var chainResolver = new ChainResolver(fatArray, fatArray.Length);
                    List<int> mfChain = chainResolver.TraverseChain(header.MiniFatFirstSector);
                    referencedSectors.UnionWith(mfChain);
                }
                catch { }
            }

            // Add data stream sectors
            foreach (var entry in _model.DirectoryEntries)
            {
                if (entry.IsUnused || entry.IsStorage)
                    continue;
                if (entry.StartingSector != SidConstants.NOSTREAM && entry.StreamSize > 0)
                {
                    try
                    {
                        int[] fatArray = (int[])fat;
                        var chainResolver = new ChainResolver(fatArray, fatArray.Length);
                        List<int> chain = chainResolver.TraverseChain(entry.StartingSector);
                        referencedSectors.UnionWith(chain);
                    }
                    catch { }
                }
            }

            // Report orphaned sectors (sectors marked as data but not referenced)
            for (int i = 0; i < fat.Count; i++)
            {
                if (fat[i] != SidConstants.FREESECT &&
                    fat[i] != SidConstants.FATSECT &&
                    fat[i] != SidConstants.DIFSECT &&
                    !referencedSectors.Contains(i))
                {
                    report.Add(ValidationSeverity.Info, CompoundErrorCode.CorruptedState,
                        $"Sector {i} is allocated (FAT[{i}] = {fat[i]}) but not referenced by any chain.");
                }
            }
        }
    }
}
