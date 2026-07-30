using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;
using DRIT.Mail.Msg.Office.Compound.Read;
using DRIT.Mail.Msg.Office.Compound.Write;

namespace DRIT.Mail.Msg.Office.Compound.Interop
{
    internal sealed class CompoundFileAdapter : ICompoundFile
    {
        private CompoundFileModel _model;
        private readonly Stream _stream;
        private readonly bool _writable;
        private readonly bool _ownsStream;
        private readonly Dictionary<int, byte[]> _pendingWrites = new Dictionary<int, byte[]>();
        private bool _modelDirty;
        private bool _disposed;
        private int _revision;

        internal CompoundFileAdapter(CompoundFileModel model, Stream stream, bool writable = false, bool ownsStream = false)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _stream = stream;
            _writable = writable;
            _ownsStream = ownsStream;
        }

        public ICompoundStorage GetRootStorage()
        {
            ThrowIfDisposed();
            if (_model.DirectoryEntries.Count == 0)
                throw new InvalidOperationException("Compound file has no directory entries.");
            return new CompoundStorageAdapter(this, 0);
        }

        public void Save()
        {
            ThrowIfDisposed();
            if (!_writable || (!_modelDirty && _pendingWrites.Count == 0))
                return;

            foreach (var kvp in _pendingWrites)
                _model.StreamData[kvp.Key] = kvp.Value;

            // Rebuild entries, updating stream sizes from pending write data.
            var newEntries = _model.DirectoryEntries.Select((entry, idx) =>
            {
                if (_pendingWrites.TryGetValue(idx, out var data))
                    return new DirectoryEntryModel(entry.Name, entry.NameSize, entry.ObjectType,
                        entry.Color, entry.LeftSibling, entry.RightSibling, entry.Child,
                        entry.Clsid, entry.StateBits, entry.CreationTime, entry.ModifiedTime,
                        entry.StartingSector, data.Length);
                return entry;
            }).ToList();

            var updatedModel = new CompoundFileModel(
                _model.Header, _model.Fat, _model.Difat,
                newEntries, _model.MiniFat, _model.MiniStream);
            foreach (var kvp in _pendingWrites)
                updatedModel.StreamData[kvp.Key] = kvp.Value;

            _stream.SetLength(0);
            _stream.Position = 0;
            new CompoundFileWriter().Write(updatedModel, _stream);

            _stream.Position = 0;
            _model = new CompoundFileReader(_stream).Read();
            _pendingWrites.Clear();
            _modelDirty = false;
            _revision++;
        }

        internal void TrackWrite(int sid, byte[] data) => _pendingWrites[sid] = data;
        internal CompoundFileModel Model => _model;
        internal Stream Stream => _stream;
        internal int Revision => _revision;

        internal bool TryGetPendingWrite(int sid, out byte[] data)
        {
            return _pendingWrites.TryGetValue(sid, out data);
        }

        /// <summary>
        /// Adds a child entry (storage or stream) under <paramref name="parentSid"/> using
        /// spec-compliant BST ordering (MS-CFB §2.6.4).
        /// Returns the new entry's SID.
        /// </summary>
        internal int AddChildEntry(int parentSid, string name, DirectoryEntryType type)
        {
            var entries = _model.DirectoryEntries.ToList();
            int newSid = entries.Count;

            var newEntry = new DirectoryEntryModel(
                name: name,
                nameSize: (ushort)((name.Length + 1) * 2),
                objectType: type,
                color: NodeColor.Black,
                leftSibling: SidConstants.NOSTREAM,
                rightSibling: SidConstants.NOSTREAM,
                child: SidConstants.NOSTREAM,
                clsid: Guid.Empty,
                stateBits: 0,
                creationTime: 0,
                modifiedTime: 0,
                startingSector: type == DirectoryEntryType.Storage ? 0 : SidConstants.NOSTREAM,
                streamSize: 0);
            entries.Add(newEntry);

            // Wire into parent's child BST.
            var parent = entries[parentSid];
            if (parent.Child == SidConstants.NOSTREAM)
            {
                // First child — set directly.
                entries[parentSid] = WithChild(parent, newSid);
            }
            else
            {
                // BST insert: traverse left/right based on NameComparer ordering.
                BstInsert(entries, parent.Child, newSid, name);
            }

            var newModel = new CompoundFileModel(
                _model.Header, _model.Fat, _model.Difat, entries, _model.MiniFat, _model.MiniStream);
            foreach (var kvp in _model.StreamData)
                newModel.StreamData[kvp.Key] = kvp.Value;
            _model = newModel;
            _modelDirty = true;

            return newSid;
        }

        /// <summary>
        /// Removes the child entry (and all its descendants) named <paramref name="name"/>
        /// from the parent storage at <paramref name="parentSid"/>.
        /// Marks removed entries as Unused and rebuilds the parent's child BST.
        /// </summary>
        internal void RemoveChildEntry(int parentSid, string name)
        {
            var resolver = new DirectoryTreeResolver(_model.DirectoryEntries);
            int targetSid = resolver.FindChild(parentSid, name);
            if (targetSid < 0)
                return;

            var entries = _model.DirectoryEntries.ToList();
            var toRemove = new HashSet<int> { targetSid };

            var target = entries[targetSid];
            if (target.IsStorage && target.Child != SidConstants.NOSTREAM)
                CollectDescendants(entries, target.Child, toRemove);

            var remainingSids = new List<int>();
            var parent = entries[parentSid];
            if (parent.Child != SidConstants.NOSTREAM)
                CollectActiveSids(entries, parent.Child, toRemove, remainingSids, new HashSet<int>());

            foreach (int sid in toRemove)
            {
                entries[sid] = new DirectoryEntryModel(
                    name: "",
                    nameSize: 0,
                    objectType: DirectoryEntryType.Unused,
                    color: NodeColor.Red,
                    leftSibling: SidConstants.NOSTREAM,
                    rightSibling: SidConstants.NOSTREAM,
                    child: SidConstants.NOSTREAM,
                    clsid: Guid.Empty,
                    stateBits: 0,
                    creationTime: 0,
                    modifiedTime: 0,
                    startingSector: SidConstants.NOSTREAM,
                    streamSize: 0);
            }

            if (remainingSids.Count == 0)
            {
                entries[parentSid] = WithChild(entries[parentSid], SidConstants.NOSTREAM);
            }
            else
            {
                foreach (int sid in remainingSids)
                    entries[sid] = WithLeftSibling(WithRightSibling(entries[sid], SidConstants.NOSTREAM), SidConstants.NOSTREAM);

                int rootSid = BuildBalancedBst(entries, remainingSids, 0, remainingSids.Count - 1);
                entries[parentSid] = WithChild(entries[parentSid], rootSid);
            }

            var newModel = new CompoundFileModel(
                _model.Header, _model.Fat, _model.Difat, entries, _model.MiniFat, _model.MiniStream);
            foreach (var kvp in _model.StreamData)
            {
                if (!toRemove.Contains(kvp.Key))
                    newModel.StreamData[kvp.Key] = kvp.Value;
            }
            _model = newModel;
            _modelDirty = true;
        }

        private static void CollectDescendants(
            IReadOnlyList<DirectoryEntryModel> entries, int sid, HashSet<int> result)
        {
            if (sid == SidConstants.NOSTREAM || sid < 0 || sid >= entries.Count) return;
            if (!result.Add(sid)) return;

            var entry = entries[sid];
            if (entry.LeftSibling != SidConstants.NOSTREAM)
                CollectDescendants(entries, entry.LeftSibling, result);
            if (entry.RightSibling != SidConstants.NOSTREAM)
                CollectDescendants(entries, entry.RightSibling, result);
            if (entry.IsStorage && entry.Child != SidConstants.NOSTREAM)
                CollectDescendants(entries, entry.Child, result);
        }

        private static void CollectActiveSids(
            IReadOnlyList<DirectoryEntryModel> entries, int sid,
            HashSet<int> toRemove, List<int> result, HashSet<int> visited)
        {
            if (sid == SidConstants.NOSTREAM || sid < 0 || sid >= entries.Count) return;
            if (!visited.Add(sid)) return;

            var entry = entries[sid];

            if (entry.LeftSibling != SidConstants.NOSTREAM)
                CollectActiveSids(entries, entry.LeftSibling, toRemove, result, visited);

            if (!toRemove.Contains(sid))
                result.Add(sid);

            if (entry.RightSibling != SidConstants.NOSTREAM)
                CollectActiveSids(entries, entry.RightSibling, toRemove, result, visited);
        }

        private static int BuildBalancedBst(
            List<DirectoryEntryModel> entries, List<int> sids, int lo, int hi)
        {
            if (lo > hi) return SidConstants.NOSTREAM;
            int mid = (lo + hi) / 2;
            int sid = sids[mid];
            int left = BuildBalancedBst(entries, sids, lo, mid - 1);
            int right = BuildBalancedBst(entries, sids, mid + 1, hi);
            entries[sid] = WithLeftSibling(WithRightSibling(entries[sid], right), left);
            return sid;
        }

        /// <summary>
        /// Recursively inserts <paramref name="newSid"/> into the BST subtree rooted at
        /// <paramref name="curSid"/>, using spec-correct name ordering.
        /// All entries are treated as black nodes (degenerate but valid all-black RB-tree).
        /// </summary>
        private static void BstInsert(List<DirectoryEntryModel> entries, int curSid, int newSid, string newName)
        {
            var cur = entries[curSid];
            int cmp = NameComparer.Instance.Compare(newName, cur.Name);

            if (cmp < 0)
            {
                // new < cur → go left
                if (cur.LeftSibling == SidConstants.NOSTREAM)
                    entries[curSid] = WithLeftSibling(cur, newSid);
                else
                    BstInsert(entries, cur.LeftSibling, newSid, newName);
            }
            else
            {
                // new > cur (equal names are caller-side duplicates, treat as greater) → go right
                if (cur.RightSibling == SidConstants.NOSTREAM)
                    entries[curSid] = WithRightSibling(cur, newSid);
                else
                    BstInsert(entries, cur.RightSibling, newSid, newName);
            }
        }

        // ── Immutable-update helpers for DirectoryEntryModel ──────────────────────

        private static DirectoryEntryModel WithChild(DirectoryEntryModel e, int child)
            => new DirectoryEntryModel(e.Name, e.NameSize, e.ObjectType, e.Color,
                e.LeftSibling, e.RightSibling, child,
                e.Clsid, e.StateBits, e.CreationTime, e.ModifiedTime, e.StartingSector, e.StreamSize);

        private static DirectoryEntryModel WithLeftSibling(DirectoryEntryModel e, int left)
            => new DirectoryEntryModel(e.Name, e.NameSize, e.ObjectType, e.Color,
                left, e.RightSibling, e.Child,
                e.Clsid, e.StateBits, e.CreationTime, e.ModifiedTime, e.StartingSector, e.StreamSize);

        private static DirectoryEntryModel WithRightSibling(DirectoryEntryModel e, int right)
            => new DirectoryEntryModel(e.Name, e.NameSize, e.ObjectType, e.Color,
                e.LeftSibling, right, e.Child,
                e.Clsid, e.StateBits, e.CreationTime, e.ModifiedTime, e.StartingSector, e.StreamSize);

        public void Dispose()
        {
            if (!_disposed) { _disposed = true; if (_ownsStream) _stream?.Dispose(); }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(CompoundFileAdapter));
        }
    }

    internal sealed class CompoundStorageAdapter : ICompoundStorage
    {
        private readonly CompoundFileAdapter _file;
        private readonly int _sid;  // stable index into DirectoryEntries — never changes

        internal CompoundStorageAdapter(CompoundFileAdapter file, int sid)
        {
            _file = file ?? throw new ArgumentNullException(nameof(file));
            _sid = sid;
        }

        private DirectoryEntryModel Entry => _file.Model.DirectoryEntries[_sid];

        public string Name => Entry.Name;
        public int ObjectType => Entry.IsStorage ? 1 : 0;

        public ICompoundStorage CreateStorage(string name)
            => new CompoundStorageAdapter(_file, _file.AddChildEntry(_sid, name, DirectoryEntryType.Storage));

        public ICompoundStorage EnsureStorage(string name)
            => GetStorage(name) ?? CreateStorage(name);

        public ICompoundStream CreateStream(string name)
            => new CompoundStreamAdapter(_file, _file.AddChildEntry(_sid, name, DirectoryEntryType.Stream), name);

        public ICompoundStream EnsureStream(string name)
            => GetStream(name) ?? CreateStream(name);

        public bool ContainsStorage(string name) => IsStorage(name);
        public bool ContainsStream(string name) => IsStream(name);

        public IEnumerable<string> GetStorageNames()
            => Resolver().GetChildren(_sid).Where(e => e.IsStorage).Select(e => e.Name);

        public IEnumerable<string> GetStreamNames()
            => Resolver().GetChildren(_sid).Where(e => e.ObjectType == DirectoryEntryType.Stream).Select(e => e.Name);

        public ICompoundStorage GetStorage(string name)
        {
            int idx = Resolver().FindChild(_sid, name);
            if (idx < 0 || !_file.Model.DirectoryEntries[idx].IsStorage) return null!;
            return new CompoundStorageAdapter(_file, idx);
        }

        public ICompoundStream GetStream(string name)
        {
            int idx = Resolver().FindChild(_sid, name);
            if (idx < 0 || _file.Model.DirectoryEntries[idx].ObjectType != DirectoryEntryType.Stream) return null!;
            return new CompoundStreamAdapter(_file, idx, _file.Model.DirectoryEntries[idx]);
        }

        public void RemoveStorage(string name)
            => _file.RemoveChildEntry(_sid, name);

        public void Dispose() { }

        private DirectoryTreeResolver Resolver() => new DirectoryTreeResolver(_file.Model.DirectoryEntries);

        private bool IsStorage(string name)
        {
            int idx = Resolver().FindChild(_sid, name);
            return idx >= 0 && _file.Model.DirectoryEntries[idx].IsStorage;
        }

        private bool IsStream(string name)
        {
            int idx = Resolver().FindChild(_sid, name);
            return idx >= 0 && _file.Model.DirectoryEntries[idx].ObjectType == DirectoryEntryType.Stream;
        }
    }

    internal sealed class CompoundStreamAdapter : ICompoundStream
    {
        private readonly CompoundFileAdapter _file;
        private readonly int _sid;
        private readonly string _name;
        private byte[]? _data;
        private int _dataRevision;

        internal CompoundStreamAdapter(CompoundFileAdapter file, int sid, DirectoryEntryModel entry)
        {
            _file = file ?? throw new ArgumentNullException(nameof(file));
            _sid = sid;
            _name = entry?.Name ?? throw new ArgumentNullException(nameof(entry));
        }

        internal CompoundStreamAdapter(CompoundFileAdapter file, int sid, string name)
        {
            _file = file ?? throw new ArgumentNullException(nameof(file));
            _sid = sid;
            _name = name;
        }

        private DirectoryEntryModel? Entry => _sid >= 0 && _sid < _file.Model.DirectoryEntries.Count
            ? _file.Model.DirectoryEntries[_sid]
            : null;

        public string Name => _name;
        public int ObjectType => 2;
        public long StreamSize => _data?.Length ?? Entry?.StreamSize ?? 0;

        public byte[] GetData()
        {
            if (_data != null && _dataRevision == _file.Revision) return _data;
            if (_file.TryGetPendingWrite(_sid, out var pending))
            {
                _data = pending;
                _dataRevision = _file.Revision;
                return _data;
            }
            var entry = Entry;
            if (entry == null) return Array.Empty<byte>();

            var sr = new MiniStreamReader(
                _file.Stream,
                _file.Model.Header,
                (int[])_file.Model.Fat, (int[]?)_file.Model.MiniFat,
                _file.Model.DirectoryEntries);
            _data = sr.ReadStreamData(entry);
            _dataRevision = _file.Revision;
            return _data;
        }

        public void SetData(byte[] value) { _data = value; _dataRevision = _file.Revision; _file.TrackWrite(_sid, value); }

        public byte[] ReadRange(long offset, int count)
        {
            if (offset < 0)
                throw new ArgumentOutOfRangeException(nameof(offset), "Offset must be non-negative.");
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), "Count must be non-negative.");

            byte[] allData = GetData();
            if (offset >= allData.Length)
                return Array.Empty<byte>();
            int actualCount = (int)Math.Min(count, allData.Length - offset);
            var result = new byte[actualCount];
            Buffer.BlockCopy(allData, (int)offset, result, 0, actualCount);
            return result;
        }

        public void Dispose() { }
    }
}