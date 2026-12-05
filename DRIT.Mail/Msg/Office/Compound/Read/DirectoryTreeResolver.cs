using System;
using System.Collections.Generic;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Resolves and validates the directory entry tree structure,
    /// including red-black tree invariants, sibling/child pointer consistency,
    /// and name uniqueness.
    /// </summary>
    internal sealed class DirectoryTreeResolver
    {
        private readonly IReadOnlyList<DirectoryEntryModel> _entries;

        internal DirectoryTreeResolver(IReadOnlyList<DirectoryEntryModel> entries)
        {
            _entries = entries ?? throw new ArgumentNullException(nameof(entries));
        }

        /// <summary>
        /// Validates the directory tree structure.
        /// Returns a list of validation issues (empty if valid).
        /// </summary>
        internal List<string> Validate()
        {
            var issues = new List<string>();

            if (_entries.Count == 0)
            {
                issues.Add("Directory entry array is empty.");
                return issues;
            }

            // Root entry must exist at index 0
            var root = _entries[0];
            if (!root.IsRoot)
                issues.Add("Entry 0 must be a root storage object (type 5).");

            if (!string.IsNullOrEmpty(root.Name) && !NameComparer.AreEqual(root.Name, "Root Entry"))
                issues.Add($"Root entry name should be 'Root Entry', got '{root.Name}'.");

            // Validate each entry
            for (int i = 0; i < _entries.Count; i++)
            {
                var entry = _entries[i];
                ValidateEntry(entry, i, issues);
            }

            // Validate sibling/child pointer consistency
            ValidatePointerConsistency(issues);

            // Validate red-black tree constraints
            ValidateRedBlackTree(issues);

            // Validate name uniqueness within each storage
            ValidateNameUniqueness(issues);

            return issues;
        }

        /// <summary>
        /// Gets the child entries of a given storage entry.
        /// </summary>
        /// <param name="storageIndex">The storage index.</param>
        internal List<DirectoryEntryModel> GetChildren(int storageIndex)
        {
            var children = new List<DirectoryEntryModel>();
            if (storageIndex < 0 || storageIndex >= _entries.Count)
                return children;

            var storage = _entries[storageIndex];
            if (!storage.IsStorage)
                return children;

            int childId = storage.Child;
            if (childId == SidConstants.NOSTREAM || childId < 0 || childId >= _entries.Count)
                return children;

            // Traverse the red-black tree in-order
            CollectSubtree(childId, children);

            return children;
        }

        /// <summary>
        /// Finds a child storage or stream by name (case-insensitive).
        /// Returns the index, or -1 if not found.
        /// </summary>
        /// <param name="storageIndex">The storage index.</param>
        /// <param name="name">Specifies the name value.</param>
        internal int FindChild(int storageIndex, string name)
        {
            if (storageIndex < 0 || storageIndex >= _entries.Count)
                return -1;

            var storage = _entries[storageIndex];
            if (!storage.IsStorage)
                return -1;

            int childId = storage.Child;
            if (childId == SidConstants.NOSTREAM || childId < 0 || childId >= _entries.Count)
                return -1;

            return FindInSubtree(childId, name);
        }

        /// <summary>
        /// Collects all entries in a subtree in-order (left, self, right).
        /// Uses visited-set to prevent infinite recursion from cycles.
        /// </summary>
        /// <param name="entryId">The entry id identifier.</param>
        /// <param name="result">Specifies the result value.</param>
        private void CollectSubtree(int entryId, List<DirectoryEntryModel> result)
        {
            var visited = new HashSet<int>();
            CollectSubtreeInternal(entryId, result, visited);
        }

        private void CollectSubtreeInternal(int entryId, List<DirectoryEntryModel> result, HashSet<int> visited)
        {
            if (entryId == SidConstants.NOSTREAM || entryId < 0 || entryId >= _entries.Count)
                return;

            if (!visited.Add(entryId))
                return; // Cycle detected

            var entry = _entries[entryId];

            if (entry.LeftSibling != SidConstants.NOSTREAM &&
                entry.LeftSibling >= 0 && entry.LeftSibling < _entries.Count)
            {
                CollectSubtreeInternal(entry.LeftSibling, result, visited);
            }

            if (!entry.IsUnused)
                result.Add(entry);

            if (entry.RightSibling != SidConstants.NOSTREAM &&
                entry.RightSibling >= 0 && entry.RightSibling < _entries.Count)
            {
                CollectSubtreeInternal(entry.RightSibling, result, visited);
            }
        }

        /// <summary>
        /// Binary search in the red-black tree for a name.
        /// Uses visited-set to prevent infinite recursion from cycles.
        /// </summary>
        /// <param name="entryId">The entry id identifier.</param>
        /// <param name="name">Specifies the name value.</param>
        private int FindInSubtree(int entryId, string name)
        {
            var visited = new HashSet<int>();
            return FindInSubtreeInternal(entryId, name, visited);
        }

        private int FindInSubtreeInternal(int entryId, string name, HashSet<int> visited)
        {
            if (entryId == SidConstants.NOSTREAM || entryId < 0 || entryId >= _entries.Count)
                return -1;

            if (!visited.Add(entryId))
                return -1; // Cycle detected

            var entry = _entries[entryId];
            int cmp = NameComparer.Instance.Compare(name, entry.Name);

            if (cmp == 0)
                return entryId;

            if (cmp < 0 && entry.LeftSibling != SidConstants.NOSTREAM)
                return FindInSubtreeInternal(entry.LeftSibling, name, visited);

            if (cmp > 0 && entry.RightSibling != SidConstants.NOSTREAM)
                return FindInSubtreeInternal(entry.RightSibling, name, visited);

            return -1;
        }

        private void ValidateEntry(DirectoryEntryModel entry, int index, List<string> issues)
        {
            // Object type must be valid
            if (entry.ObjectType != DirectoryEntryType.Unused &&
                entry.ObjectType != DirectoryEntryType.Storage &&
                entry.ObjectType != DirectoryEntryType.Stream &&
                entry.ObjectType != DirectoryEntryType.Root)
            {
                issues.Add($"Entry {index}: invalid object type {(byte)entry.ObjectType}.");
            }

            // Color must be valid
            if (entry.Color != NodeColor.Red && entry.Color != NodeColor.Black)
            {
                issues.Add($"Entry {index}: invalid color flag {(byte)entry.Color}.");
            }

            // Name must not contain illegal characters
            if (entry.Name != null)
            {
                if (entry.Name.IndexOfAny(new[] { '/', '\\', ':', '!' }) >= 0)
                    issues.Add($"Entry {index}: name '{entry.Name}' contains illegal characters.");
            }

            // Stream entries must have CLSID = 0
            if (entry.ObjectType == DirectoryEntryType.Stream && entry.Clsid != Guid.Empty)
                issues.Add($"Entry {index}: stream object must have zero CLSID.");

            // Storage entries must have StartingSector = 0
            if (entry.ObjectType == DirectoryEntryType.Storage && entry.StartingSector != 0)
                issues.Add($"Entry {index}: storage object must have StartingSector = 0.");

            // Storage entries must have StreamSize = 0
            if (entry.ObjectType == DirectoryEntryType.Storage && entry.StreamSize != 0)
                issues.Add($"Entry {index}: storage object must have StreamSize = 0.");
        }

        private void ValidatePointerConsistency(List<string> issues)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                var entry = _entries[i];
                if (entry.IsUnused) continue;

                // Left sibling must point to a valid entry or NOSTREAM
                if (entry.LeftSibling != SidConstants.NOSTREAM &&
                    (entry.LeftSibling < 0 || entry.LeftSibling >= _entries.Count))
                {
                    issues.Add($"Entry {i}: LeftSibling {entry.LeftSibling} is out of range.");
                }

                // Right sibling must point to a valid entry or NOSTREAM
                if (entry.RightSibling != SidConstants.NOSTREAM &&
                    (entry.RightSibling < 0 || entry.RightSibling >= _entries.Count))
                {
                    issues.Add($"Entry {i}: RightSibling {entry.RightSibling} is out of range.");
                }

                // Child must point to a valid entry or NOSTREAM
                if (entry.Child != SidConstants.NOSTREAM &&
                    (entry.Child < 0 || entry.Child >= _entries.Count))
                {
                    issues.Add($"Entry {i}: Child {entry.Child} is out of range.");
                }

                // Stream entries must not have children
                if (entry.ObjectType == DirectoryEntryType.Stream && entry.Child != SidConstants.NOSTREAM)
                    issues.Add($"Entry {i}: stream object must not have a child.");
            }
        }

        private void ValidateRedBlackTree(List<string> issues)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                var entry = _entries[i];
                if (entry.IsUnused) continue;

                // Constraint 2: Two consecutive red nodes are not allowed
                if (entry.Color == NodeColor.Red)
                {
                    // Check left sibling
                    if (entry.LeftSibling != SidConstants.NOSTREAM &&
                        entry.LeftSibling >= 0 && entry.LeftSibling < _entries.Count)
                    {
                        if (_entries[entry.LeftSibling].Color == NodeColor.Red)
                            issues.Add($"Entry {i} (red) and its left sibling {entry.LeftSibling} (red) violate red-black rule.");
                    }

                    // Check right sibling
                    if (entry.RightSibling != SidConstants.NOSTREAM &&
                        entry.RightSibling >= 0 && entry.RightSibling < _entries.Count)
                    {
                        if (_entries[entry.RightSibling].Color == NodeColor.Red)
                            issues.Add($"Entry {i} (red) and its right sibling {entry.RightSibling} (red) violate red-black rule.");
                    }
                }

                // Constraint 3: Left sibling must be less than right sibling
                if (entry.LeftSibling != SidConstants.NOSTREAM &&
                    entry.RightSibling != SidConstants.NOSTREAM &&
                    entry.LeftSibling >= 0 && entry.LeftSibling < _entries.Count &&
                    entry.RightSibling >= 0 && entry.RightSibling < _entries.Count)
                {
                    var left = _entries[entry.LeftSibling];
                    var right = _entries[entry.RightSibling];
                    if (NameComparer.Instance.Compare(left.Name, right.Name) >= 0)
                        issues.Add($"Entry {entry.LeftSibling} ('{left.Name}') should be less than entry {entry.RightSibling} ('{right.Name}').");
                }
            }
        }

        private void ValidateNameUniqueness(List<string> issues)
        {
            // Check each storage's children for duplicate names
            for (int i = 0; i < _entries.Count; i++)
            {
                if (!_entries[i].IsStorage) continue;

                var children = GetChildren(i);
                var seen = new HashSet<string>(NameComparer.Instance);

                foreach (var child in children)
                {
                    if (!seen.Add(child.Name))
                    {
                        issues.Add($"Duplicate name '{child.Name}' under storage entry {i}.");
                    }
                }
            }
        }
    }
}
