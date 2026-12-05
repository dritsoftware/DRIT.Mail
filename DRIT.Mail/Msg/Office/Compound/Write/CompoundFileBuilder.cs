using System;
using System.Collections.Generic;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Write
{
    /// <summary>
    /// Builds a <see cref="CompoundFileModel"/> from scratch for writing.
    /// Provides a fluent API to add streams and storages.
    /// </summary>
    internal sealed class CompoundFileBuilder
    {
        private readonly CompoundVersion _version;
        private readonly List<DirectoryEntryModel> _entries;
        private readonly List<StreamEntry> _streams;
        private int _nextStreamId = 1; // 0 is root

        internal CompoundFileBuilder(CompoundVersion version = CompoundVersion.V3)
        {
            _version = version;
            _entries = new List<DirectoryEntryModel>();
            _streams = new List<StreamEntry>();

            // Add root entry
            _entries.Add(new DirectoryEntryModel(
                name: "Root Entry",
                nameSize: 20, // "Root Entry\0" = 10 chars * 2 = 20 bytes
                objectType: DirectoryEntryType.Root,
                color: NodeColor.Black,
                leftSibling: SidConstants.NOSTREAM,
                rightSibling: SidConstants.NOSTREAM,
                child: SidConstants.NOSTREAM,
                clsid: Guid.Empty,
                stateBits: 0,
                creationTime: 0,
                modifiedTime: 0,
                startingSector: SidConstants.NOSTREAM,
                streamSize: 0));
        }

        /// <summary>
        /// Adds a stream with the given name and data under the root storage.
        /// Sets up sibling pointers to form a red-black tree (all black, simple linked list).
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="data">The data to process.</param>
        internal int AddStream(string name, byte[] data)
        {
            int streamId = _nextStreamId++;
            int leftSib = SidConstants.NOSTREAM;
            int rightSib = SidConstants.NOSTREAM;

            // Link with previous stream: previous stream's rightSibling = this stream
            if (_streams.Count > 0)
            {
                int prevId = _streams[_streams.Count - 1].Id;
                leftSib = prevId;
                // Update the previous entry's right sibling
                var prevEntry = _entries[prevId];
                _entries[prevId] = new DirectoryEntryModel(
                    prevEntry.Name, prevEntry.NameSize,
                    prevEntry.ObjectType, prevEntry.Color,
                    prevEntry.LeftSibling, streamId,
                    prevEntry.Child,
                    prevEntry.Clsid, prevEntry.StateBits,
                    prevEntry.CreationTime, prevEntry.ModifiedTime,
                    prevEntry.StartingSector, prevEntry.StreamSize);
            }

            _entries.Add(new DirectoryEntryModel(
                name: name,
                nameSize: (ushort)((name.Length + 1) * 2),
                objectType: DirectoryEntryType.Stream,
                color: NodeColor.Black,
                leftSibling: leftSib,
                rightSibling: rightSib,
                child: SidConstants.NOSTREAM,
                clsid: Guid.Empty,
                stateBits: 0,
                creationTime: 0,
                modifiedTime: 0,
                startingSector: SidConstants.NOSTREAM, // Will be assigned by SectorAllocator
                streamSize: data?.Length ?? 0));

            _streams.Add(new StreamEntry { Id = streamId, Name = name, Data = data ?? Array.Empty<byte>() });

            // Update root's child if this is the first stream
            if (_entries[0].Child == SidConstants.NOSTREAM)
            {
                _entries[0] = new DirectoryEntryModel(
                    _entries[0].Name, _entries[0].NameSize,
                    _entries[0].ObjectType, _entries[0].Color,
                    _entries[0].LeftSibling, _entries[0].RightSibling,
                    streamId,
                    _entries[0].Clsid, _entries[0].StateBits,
                    _entries[0].CreationTime, _entries[0].ModifiedTime,
                    _entries[0].StartingSector, _entries[0].StreamSize);
            }

            return streamId;
        }

        /// <summary>
        /// Adds a stream with string content (ASCII encoded).
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="content">Specifies the content value.</param>
        internal int AddStream(string name, string content)
        {
            return AddStream(name, System.Text.Encoding.ASCII.GetBytes(content ?? ""));
        }

        /// <summary>
        /// Builds the <see cref="CompoundFileModel"/>.
        /// </summary>
        internal CompoundFileModel Build()
        {
            // Create a minimal header (will be overwritten by writer)
            var header = new HeaderModel(
                signature: HeaderModel.ExpectedSignature,
                clsid: Guid.Empty,
                minorVersion: 0x003E,
                version: _version,
                byteOrder: 0xFFFE,
                sectorSizePower: (ushort)(_version == CompoundVersion.V4 ? 12 : 9),
                miniSectorSizePower: 6,
                reserved: new byte[6],
                directorySectorCount: 0,
                fatSectorCount: 0,
                directoryFirstSector: 0,
                transactionSignature: 0,
                miniStreamCutoff: SectorMath.MiniStreamCutoff,
                miniFatFirstSector: SidConstants.ENDOFCHAIN,
                miniFatSectorCount: 0,
                difatFirstSector: SidConstants.ENDOFCHAIN,
                difatSectorCount: 0,
                headerFatEntries: new int[SectorMath.HeaderFatEntryCount]);

            var model = new CompoundFileModel(
                header: header,
                fat: Array.Empty<int>(),
                difat: null,
                directoryEntries: _entries,
                miniFat: null,
                miniStream: null);

            // Populate stream data
            foreach (var s in _streams)
                model.StreamData[s.Id] = s.Data;

            return model;
        }

        internal IReadOnlyList<StreamEntry> Streams => _streams;

        internal sealed class StreamEntry
        {
            internal int Id { get; set; }
            internal string Name { get; set; } = "";
            internal byte[] Data { get; set; } = Array.Empty<byte>();
        }
    }
}
