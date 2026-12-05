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
        private readonly string? _savePath;
        private readonly Dictionary<int, byte[]> _pendingWrites = new Dictionary<int, byte[]>();
        private bool _modelDirty;
        private bool _disposed;
        private int _revision;

        /// <param name="model">What was read from the file.</param>
        /// <param name="stream">The stream that the file is read from (and written to when there is no path).</param>
        /// <param name="writable">Whether the file can be saved.</param>
        /// <param name="ownsStream">Whether the stream is closed with the file.</param>
        /// <param name="savePath">
        ///     The path of the file that the content of <paramref name="stream"/> was read from: a file that was loaded by its path is
        ///     read into memory (and closed), and a save writes the file again, through a temporary file that replaces it.
        /// </param>
        internal CompoundFileAdapter(CompoundFileModel model, Stream stream, bool writable = false, bool ownsStream = false, string? savePath = null)
        {
            _savePath = savePath;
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

            // Step 1: the data of every stream, the ones that were written in this session and the ones that are in the file.
            // All of it is read before anything is changed: the file is written again as a whole.
            var reader = new MiniStreamReader(_stream, _model.Header, (int[])_model.Fat, (int[]?)_model.MiniFat, _model.DirectoryEntries);
            var streamData = new Dictionary<int, byte[]>();
            var newEntries = new List<DirectoryEntryModel>(_model.DirectoryEntries.Count);
            for (int i = 0; i < _model.DirectoryEntries.Count; i++)
            {
                var entry = _model.DirectoryEntries[i];
                if (entry.ObjectType == DirectoryEntryType.Stream)
                {
                    byte[]? data;
                    if (_pendingWrites.TryGetValue(i, out data) || _model.StreamData.TryGetValue(i, out data))
                    {
                        entry = new DirectoryEntryModel(entry.Name, entry.NameSize, entry.ObjectType,
                            entry.Color, entry.LeftSibling, entry.RightSibling, entry.Child,
                            entry.Clsid, entry.StateBits, entry.CreationTime, entry.ModifiedTime,
                            entry.StartingSector, data.Length);
                    }
                    else if (entry.StreamSize > 0)
                    {
                        data = reader.ReadStreamData(entry);

                        // A stream that cannot be read completely is not written as a shorter one.
                        if (data.Length != entry.StreamSize)
                            throw new CompoundException(
                                CompoundErrorCode.CorruptedState,
                                "The stream '" + entry.Name + "' has " + data.Length + " bytes of the " + entry.StreamSize + " that its entry states; the file is not saved so that its content is not lost.");
                    }
                    else
                    {
                        data = Array.Empty<byte>();
                    }

                    streamData[i] = data;
                }

                newEntries.Add(entry);
            }

            var updatedModel = new CompoundFileModel(
                _model.Header, _model.Fat, _model.Difat,
                newEntries, _model.MiniFat, _model.MiniStream);
            foreach (var kvp in streamData)
                updatedModel.StreamData[kvp.Key] = kvp.Value;

            // Step 2: the whole file in memory, read again and compared with what was meant to be written; the stream
            // that the file is in is not touched until this has worked.
            var buffer = new MemoryStream();
            new CompoundFileWriter().Write(updatedModel, buffer);
            buffer.Position = 0;
            var writtenModel = new CompoundFileReader(buffer).Read();
            var verifier = new MiniStreamReader(buffer, writtenModel.Header, (int[])writtenModel.Fat, (int[]?)writtenModel.MiniFat, writtenModel.DirectoryEntries);
            for (int i = 0; i < writtenModel.DirectoryEntries.Count; i++)
            {
                var written = writtenModel.DirectoryEntries[i];
                if (written.ObjectType != DirectoryEntryType.Stream)
                    continue;
                byte[] expected;
                if (!streamData.TryGetValue(i, out expected!))
                    expected = Array.Empty<byte>();
                byte[] actual = verifier.ReadStreamData(written);
                if (written.StreamSize != expected.Length || actual.Length != expected.Length || !SameBytes(actual, expected))
                    throw new CompoundException(
                        CompoundErrorCode.CorruptedState,
                        "The stream '" + written.Name + "' does not read back as it was written; the file is not changed.");
            }

            // Step 3: the file gets the new content.
            if (_savePath != null)
            {
                // A file that was loaded by its path: a temporary file next to it is written and replaces it, so the file is
                // either the old one or the new one; if this fails nothing has changed (the copy in memory is not touched).
                WriteFileAtomically(_savePath, buffer);
                _stream.SetLength(0);
                _stream.Position = 0;
                buffer.Position = 0;
                buffer.WriteTo(_stream);
            }
            else
            {
                ReplaceStreamContent(buffer);
            }

            _model = writtenModel;
            _streamReader = null;
            _pendingWrites.Clear();
            _modelDirty = false;
            _revision++;
        }

        private void ReplaceStreamContent(MemoryStream buffer)
        {
            // The stream gets the new content; if that fails the old content is put back.
            byte[]? original = null;
            if (_stream.CanSeek && _stream.Length <= MaximumBackupLength)
            {
                original = new byte[_stream.Length];
                _stream.Position = 0;
                int read = 0;
                while (read < original.Length)
                {
                    int n = _stream.Read(original, read, original.Length - read);
                    if (n <= 0)
                        break;
                    read += n;
                }
            }

            try
            {
                _stream.SetLength(0);
                _stream.Position = 0;
                buffer.Position = 0;
                buffer.WriteTo(_stream);
                _stream.Flush();
            }
            catch
            {
                if (original != null)
                {
                    try
                    {
                        _stream.SetLength(0);
                        _stream.Position = 0;
                        _stream.Write(original, 0, original.Length);
                        _stream.Flush();
                    }
                    catch
                    {
                        // The original exception is the one that matters.
                    }
                }

                throw;
            }
        }

        private static void WriteFileAtomically(string path, MemoryStream content)
        {
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    content.Position = 0;
                    content.WriteTo(file);
                    file.Flush(true);
                }

                if (File.Exists(path))
                    File.Replace(temporary, path, null);
                else
                    File.Move(temporary, path);
            }
            catch
            {
                try
                {
                    File.Delete(temporary);
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }

                throw;
            }
        }

        /// <summary>The largest file that is kept in memory so that it can be put back if writing fails.</summary>
        private const long MaximumBackupLength = 256L * 1024 * 1024;

        private static bool SameBytes(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
                return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                    return false;
            }

            return true;
        }

        internal void TrackWrite(int sid, byte[] data) => _pendingWrites[sid] = data;
        internal CompoundFileModel Model => _model;

        private MiniStreamReader? _streamReader;

        /// <summary>
        ///     The reader of the streams of the file as it is now. The mini stream, that every small stream is in, is read from the
        ///     file once and kept until the file is written again.
        /// </summary>
        internal MiniStreamReader StreamReader
        {
            get
            {
                if (_streamReader == null)
                    _streamReader = new MiniStreamReader(_stream, _model.Header, (int[])_model.Fat, (int[]?)_model.MiniFat, _model.DirectoryEntries);
                return _streamReader;
            }
        }
        internal Stream Stream => _stream;
        internal int Revision => _revision;

        internal bool TryGetPendingWrite(int sid, out byte[] data)
        {
            return _pendingWrites.TryGetValue(sid, out data);
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Length > CompoundFileWriter.MaximumNameLength || name.IndexOfAny(new[] { '/', '\\', ':', '!' }) >= 0)
                throw new CompoundException(
                    CompoundErrorCode.InvalidName,
                    "The name '" + name + "' is not a valid name of an entry (1 to 31 characters, none of / \\ : !).");
        }

        /// <summary>
        /// Gives the entry named <paramref name="name"/> in the storage at <paramref name="parentSid"/> another name. The entry
        /// keeps its number and everything in it; the entries of the storage are ordered again by their names.
        /// </summary>
        /// <param name="parentSid">The parent sid identifier.</param>
        /// <param name="name">The name that the entry has.</param>
        /// <param name="newName">The name that it gets.</param>
        internal void RenameChildEntry(int parentSid, string name, string newName)
        {
            ValidateName(newName);
            var resolver = new DirectoryTreeResolver(_model.DirectoryEntries);
            int target = resolver.FindChild(parentSid, name);
            if (target < 0)
                throw new CompoundException(CompoundErrorCode.EntryNotFound, "The storage has no entry named '" + name + "'.");
            int existing = resolver.FindChild(parentSid, newName);
            if (existing >= 0 && existing != target)
                throw new CompoundException(CompoundErrorCode.DuplicateEntry, "The storage already has an entry named '" + newName + "'.");

            var entries = _model.DirectoryEntries.ToList();
            var old = entries[target];
            entries[target] = new DirectoryEntryModel(newName, (ushort)((newName.Length + 1) * 2), old.ObjectType, old.Color,
                old.LeftSibling, old.RightSibling, old.Child, old.Clsid, old.StateBits, old.CreationTime, old.ModifiedTime,
                old.StartingSector, old.StreamSize);

            var sids = new List<int>();
            if (entries[parentSid].Child != SidConstants.NOSTREAM)
                CollectActiveSids(entries, entries[parentSid].Child, new HashSet<int>(), sids, new HashSet<int>());
            sids.Sort((a, b) => NameComparer.Instance.Compare(entries[a].Name, entries[b].Name));
            foreach (int sid in sids)
                entries[sid] = WithLeftSibling(WithRightSibling(entries[sid], SidConstants.NOSTREAM), SidConstants.NOSTREAM);
            int rootSid = BuildBalancedBst(entries, sids, 0, sids.Count - 1);
            entries[parentSid] = WithChild(entries[parentSid], rootSid);

            var newModel = new CompoundFileModel(
                _model.Header, _model.Fat, _model.Difat, entries, _model.MiniFat, _model.MiniStream);
            foreach (var kvp in _model.StreamData)
                newModel.StreamData[kvp.Key] = kvp.Value;
            _model = newModel;
            _modelDirty = true;
        }

        /// <summary>
        /// Adds a child entry (storage or stream) under <paramref name="parentSid"/> using
        /// spec-compliant BST ordering (MS-CFB §2.6.4).
        /// Returns the new entry's SID.
        /// </summary>
        /// <param name="parentSid">The parent sid identifier.</param>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="type">The type to use.</param>
        internal int AddChildEntry(int parentSid, string name, DirectoryEntryType type)
        {
            var entries = _model.DirectoryEntries.ToList();
            // A name that is not valid or that the storage already has would make an entry that cannot be told from the other one.
            ValidateName(name);
            if (new DirectoryTreeResolver(_model.DirectoryEntries).FindChild(parentSid, name) >= 0)
                throw new CompoundException(
                    CompoundErrorCode.DuplicateEntry,
                    "The storage already has an entry named '" + name + "'.");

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
        /// <param name="parentSid">The parent sid identifier.</param>
        /// <param name="name">Specifies the name value.</param>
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
        /// Inserts <paramref name="newSid"/> into the BST subtree rooted at <paramref name="curSid"/>, using spec-correct name
        /// ordering. (The tree is made again as a red-black tree when the file is written.) A tree that goes out of the entries
        /// or into itself is a damaged file.
        /// </summary>
        /// <param name="entries">Specifies the entries value.</param>
        /// <param name="curSid">The cur sid identifier.</param>
        /// <param name="newSid">The new sid identifier.</param>
        /// <param name="newName">The new name used by the operation.</param>
        private static void BstInsert(List<DirectoryEntryModel> entries, int curSid, int newSid, string newName)
        {
            var visited = new HashSet<int>();
            while (true)
            {
                if (curSid < 0 || curSid >= entries.Count || !visited.Add(curSid))
                    throw new CompoundException(
                        CompoundErrorCode.InvalidDirectoryTree,
                        "The tree of the entries of the storage is damaged.");

                var cur = entries[curSid];
                int cmp = NameComparer.Instance.Compare(newName, cur.Name);

                if (cmp < 0)
                {
                    if (cur.LeftSibling == SidConstants.NOSTREAM)
                    {
                        entries[curSid] = WithLeftSibling(cur, newSid);
                        return;
                    }

                    curSid = cur.LeftSibling;
                }
                else
                {
                    if (cur.RightSibling == SidConstants.NOSTREAM)
                    {
                        entries[curSid] = WithRightSibling(cur, newSid);
                        return;
                    }

                    curSid = cur.RightSibling;
                }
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

        public void RenameChild(string name, string newName)
            => _file.RenameChildEntry(_sid, name, newName);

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

        public string Name => Entry?.Name ?? _name;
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

            _data = _file.StreamReader.ReadStreamData(entry);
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
