using System;
using System.IO;
using System.Linq;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.NDBLayer.DataStructures;
using DRIT.Mail.Pst.Shared.IO;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    /// <summary>
    ///     Clones a PST file on the level of its node database: every node with its data, every subnode with its data
    ///     (recursively), and, depending on the options, with the same block IDs and positions and the same B-tree pages.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Without <see cref="PstCloneOptions.CloneBlockIdsAndPositions"/> the logical content of every node and
    ///         subnode is written again as new blocks (large data as X or XX block chains, the subnodes of a node under
    ///         an SL or SI block), with the NIDs of the source. The B-tree pages are built when the clone is written.
    ///     </para>
    ///     <para>
    ///         With it, every block of the source (data, X, XX, SL and SI blocks, also the ones nothing refers to) is
    ///         copied to the same position with the same ID and the same bytes, and the node entries are the same. This
    ///         needs a destination of the same format (ANSI, Unicode or Unicode 4K), and the destination takes over the
    ///         encryption method of the source, because the bytes are copied as they are.
    ///     </para>
    ///     <para>
    ///         With <see cref="PstCloneOptions.CloneBTPages"/> as well, the pages of the node and block B-trees are copied
    ///         to the same positions too and the destination reads them like a file that was opened: the result is the
    ///         same B-tree layout. The pages are cloned as they are stored in the source file, so a source that has
    ///         changes that are not written yet is refused. A source that has no pages yet (it was never written) has its
    ///         pages built when the clone is written, as without the option.
    ///     </para>
    /// </remarks>
    internal class NdbLayerPstCloner : IPstCloner
    {
        private AbstractPstFile _sourceFile;

        private AbstractPstFile _destinationFile;

        private PstCloneOptions _options;

        public NdbLayerPstCloner(AbstractPstFile sourceFile, AbstractPstFile destinationFile, PstCloneOptions options)
        {
            _sourceFile = sourceFile;
            _destinationFile = destinationFile;
            _options = options;
        }

        /// <summary>
        ///     Gets whether the B-tree pages of the source were copied, so that the destination must not build them
        ///     when it is written.
        /// </summary>
        public bool ClonedBTPages { get; private set; }

        public void Clone()
        {
            if (_options.CloneBTPages && !_options.CloneBlockIdsAndPositions)
            {
                throw new ArgumentException(
                    "The B-tree pages can only be cloned together with the block ids and positions: the pages refer to them.",
                    nameof(_options));
            }

            // The data of a node can be a sequence of blocks that each have a structure of their own (the pages of a heap),
            // sized for the block size of the format, so the blocks cannot be copied into a file of another format.
            if (_sourceFile.Header.NdbVersion != _destinationFile.Header.NdbVersion)
            {
                throw new InvalidOperationException(
                    "A file can only be cloned node by node into a file of the same format (" +
                    _sourceFile.Header.NdbVersion + "), not " + _destinationFile.Header.NdbVersion + ".");
            }

            if (_options.CloneBlockIdsAndPositions)
            {
                CloneBlocksAndNodesExactly();
            }
            else
            {
                CloneNodesAndSubnodes();
            }

            CloneHeader();
        }

        /// <summary>
        ///     Writes the data of every node and subnode again; the blocks get new IDs and positions.
        /// </summary>
        private void CloneNodesAndSubnodes()
        {
            var sourceDatabase = _sourceFile.NodeDatabase;
            var destinationDatabase = _destinationFile.NodeDatabase;

            foreach (var nodeIdValue in sourceDatabase.Nodes.Keys.ToArray())
            {
                if (destinationDatabase.Nodes.ContainsKey(nodeIdValue))
                {
                    continue;
                }

                var nodeID = new NodeID() { Value = Convert.ToUInt32(nodeIdValue) };
                var destinationNode = destinationDatabase.AddNode(nodeID);
                var sourceNode = sourceDatabase.GetNode(nodeID).Value;

                destinationNode.NbtEntry.ParentNid = new NodeID { Value = sourceNode.NbtEntry.ParentNid.Value };

                if (sourceNode.BlockIdValue != 0)
                {
                    destinationDatabase.SetNodeData(destinationNode, ReadDataBlocks(sourceNode), false);
                }

                if (sourceNode.SubNodes.Count > 0)
                {
                    CloneSubnodes(sourceNode, destinationNode);
                    destinationDatabase.UpdateNodeSubNodes(destinationNode);
                }
            }
        }

        /// <summary>
        ///     Reads the data of a node or subnode of the source, one stream for every data block. A node whose block is
        ///     missing or unreadable is a damaged file, which is reported as such.
        /// </summary>
        private System.Collections.Generic.IEnumerable<Stream> ReadDataBlocks(INode node)
        {
            if (node.Block == null)
            {
                throw new PstFormatException(
                    string.Format("Node 0x{0:X} refers to block 0x{1:X}, which is not in the file: it cannot be cloned.", node.Nid, node.BlockIdValue));
            }

            return PstCorruption.Guard(
                () =>
                {
                    var sourceDatabase = _sourceFile.NodeDatabase;
                    var blocks = new System.Collections.Generic.List<Stream>();
                    foreach (long blockId in sourceDatabase.GetDataBlockBids(node.BlockIdValue))
                    {
                        var entry = sourceDatabase.GetBlockEntryByBID(blockId);
                        if (!entry.IsFound)
                        {
                            throw new PstFormatException(
                                string.Format("Node 0x{0:X} refers to block 0x{1:X}, which is not in the file: it cannot be cloned.", node.Nid, blockId));
                        }

                        using (var data = sourceDatabase.GetSingleBlockDataStream(_sourceFile.GetDataBlockStream(), entry.Value))
                        {
                            var copy = new MemoryStream();
                            data.CopyTo(copy);
                            blocks.Add(copy);
                        }
                    }

                    return blocks;
                },
                string.Format("the data of node 0x{0:X} could not be read", node.Nid));
        }

        private void CloneSubnodes(INode sourceParent, INode destinationParent)
        {
            var sourceDatabase = _sourceFile.NodeDatabase;
            var destinationDatabase = _destinationFile.NodeDatabase;

            foreach (var sourceSubnode in sourceParent.SubNodes.Values)
            {
                var destinationSubnode = destinationDatabase.AddSubnodeWithNid(destinationParent, sourceSubnode.Nid, null);
                if (sourceSubnode.BlockIdValue != 0)
                {
                    destinationDatabase.SetNodeData(destinationSubnode, ReadDataBlocks(sourceSubnode), false);
                }

                if (sourceSubnode.SubNodes.Count > 0)
                {
                    CloneSubnodes(sourceSubnode, destinationSubnode);
                }
            }
        }

        /// <summary>
        ///     Copies the blocks to the same positions with the same IDs, and the node entries or, with the pages, the
        ///     B-tree pages.
        /// </summary>
        private void CloneBlocksAndNodesExactly()
        {
            var sourceDatabase = _sourceFile.NodeDatabase;
            var destinationDatabase = _destinationFile.NodeDatabase;

            // The bytes are copied as they are, so they have to be encoded the way the destination will decode them.
            _destinationFile.Header.CryptMethod = _sourceFile.Header.CryptMethod;

            bool copyPages = _options.CloneBTPages && SourceHasPages();
            if (copyPages)
            {
                var journal = _sourceFile.Stream as JournalingStream;
                if (journal != null && journal.InTransaction)
                {
                    throw new InvalidOperationException(
                        "The source has changes that are not written yet, so its B-tree pages do not describe it. " +
                        "Write the source first, or clone without the B-tree pages.");
                }
            }

            destinationDatabase.CopyBlocksExactlyFrom(sourceDatabase, !copyPages);

            if (copyPages)
            {
                var sourcePages = sourceDatabase.BtPagesManager;
                CopyPages(sourcePages.RootNbtBlockReference.Position);
                CopyPages(sourcePages.RootBbtBlockReference.Position);

                // The destination reads the pages like the ones of a file that was opened: that gives it the nodes, the
                // block entries and the model of the internal blocks.
                destinationDatabase.BtPagesManager.RootNbtBlockReference = sourcePages.RootNbtBlockReference;
                destinationDatabase.BtPagesManager.RootBbtBlockReference = sourcePages.RootBbtBlockReference;
                destinationDatabase.Read();
                ClonedBTPages = true;
            }
            else
            {
                destinationDatabase.CopyNodeEntriesExactlyFrom(sourceDatabase);

                // The blocks have the reference counts of the source.
                destinationDatabase.BtPagesManager.KeepStoredReferenceCounts = true;
            }
        }

        private bool SourceHasPages()
        {
            var pages = _sourceFile.NodeDatabase.BtPagesManager;
            return pages.RootNbtBlockReference.Position != 0 && pages.RootBbtBlockReference.Position != 0;
        }

        /// <summary>
        ///     Copies the B-tree page at the position, and the pages below it, to the same positions of the destination.
        /// </summary>
        private void CopyPages(long position)
        {
            var sourceDatabase = _sourceFile.NodeDatabase;
            int pageSize = sourceDatabase.NdbConfiguration.PageSize;

            var raw = new byte[pageSize];
            var sourceStream = _sourceFile.Stream;
            sourceStream.Position = position;
            int read = 0;
            while (read < pageSize)
            {
                int count = sourceStream.Read(raw, read, pageSize - read);
                if (count == 0)
                {
                    throw new EndOfStreamException("A B-tree page lies beyond the end of the file that is cloned.");
                }

                read += count;
            }

            _destinationFile.Allocator.AllocatePage(position);
            _destinationFile.Stream.Position = position;
            _destinationFile.Stream.Write(raw, 0, raw.Length);

            int levelOffset = sourceDatabase.NdbConfiguration.BTPageEntriesEndOffset + sourceDatabase.NdbConfiguration.BTPageCLevelOffset;
            if (raw[levelOffset] == 0)
            {
                return;
            }

            var page = sourceDatabase.CreateIntermediateBtPage();
            using (var pageStream = new MemoryStream(raw))
            {
                page.Read(new BinaryReader(pageStream));
            }

            foreach (var entry in page.BtEntries.Values)
            {
                CopyPages(entry.BlockReference.Position);
            }
        }

        private void CloneHeader()
        {
            // Use IHeader interface so this method works for Unicode, ANSI, and
            // Unicode4k formats without casting to a concrete header type.
            var sourceHeader = _sourceFile.Header;
            var destinationHeader = _destinationFile.Header;

            // The destination has used IDs of its own when it wrote new blocks; never go back below them.
            destinationHeader.NextBlockId = Math.Max(sourceHeader.NextBlockId, destinationHeader.NextBlockId);

            // The counters that give out the NIDs of every type: the NIDs of the subnodes count too.
            for (int i = 0; i < Math.Min(sourceHeader.NodeIdCounters.Length, destinationHeader.NodeIdCounters.Length); i++)
            {
                destinationHeader.NodeIdCounters[i] = Math.Max(sourceHeader.NodeIdCounters[i], destinationHeader.NodeIdCounters[i]);
            }

            if (ClonedBTPages)
            {
                destinationHeader.NextPageId = Math.Max(sourceHeader.NextPageId, destinationHeader.NextPageId);
            }
            // Otherwise the destination manages NextPageId itself when it builds the pages.
        }
    }
}
