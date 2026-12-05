using DRIT.Mail.Mapi.API;

namespace DRIT.Mail.Pst.Folders
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Shared.Linq;
    using DRIT.Mail.Pst.Validation;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;

    /// <summary>
    /// Provides folder hierarchy functionality.
    /// </summary>
    public class FolderHierarchy : AbstractFolderHierarchy
    {
        

        private AbstractNodeDatabase _nodeDatabase;

        private SearchFolder _spamSearchFolder;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="file"></param>
        /// <remarks>
        ///     The UnicodePstFile is passed in order to be able to get a normal or an encoded stream.
        /// </remarks>
        public FolderHierarchy(AbstractPstFile file):base(file)
        {
            this._file = file;
            this._nodeDatabase = file.NodeDatabase;
        }

        /// <summary>
        ///     Builds a folder hierarchy from another folder hierarchy.
        /// </summary>
        /// <param name="folderHierarchy"></param>
        /// <remarks>
        ///     The folders every PST has (the root, the top folder, Deleted Items, the search root and the common
        ///     views) are matched by their role, not by name: a source whose top folder has another name, such as
        ///     "Top of Personal Folders" in older files, is merged into this hierarchy's top folder and gives it its
        ///     name. Matching them by name left an extra empty top folder, which became the new file's
        ///     <see cref="Top"/>. The role of a folder is read from the message store of each file, because only the
        ///     root (0x122) and the top folder (0x8022) have the same NID everywhere: in older files Deleted Items is
        ///     0x8042 and the search root is 0x8062, the reverse of a new file. Every other folder is placed under the
        ///     folder that its source parent was mapped to (not under the first folder with the parent's name, which
        ///     is wrong when names repeat) and reuses an existing subfolder of the same name.
        /// </remarks>
        public void From(FolderHierarchy folderHierarchy)
        {
            if (this._rootCompositeFolder == null)
            {
                this.CreateRootFolder();
            }

            // The folders this hierarchy already has, by NID.
            var existingFoldersByNid = new Dictionary<long, CompositeFolder>();
            foreach (var existing in this.GetAllFoldersFlatDepthFirst())
            {
                existingFoldersByNid[existing.CompositeFolderNbtEntry.FolderNodeEntry.NidValue] = existing;
            }

            // Source NID of a folder with a fixed role -> NID of the folder with that role in this hierarchy.
            var roleNids = this.MapFolderRoles(folderHierarchy._file.MessageStore);

            // Source folder NID -> the folder of this hierarchy that stands for it.
            var destinationBySourceNid = new Dictionary<long, CompositeFolder>();

            foreach (var folder in folderHierarchy.GetAllFoldersFlatDepthFirst())
            {
                long sourceNid = folder.CompositeFolderNbtEntry.FolderNodeEntry.NidValue;

                if (sourceNid == (long)SpecialInternalNid.NID_ROOT_FOLDER)
                {
                    destinationBySourceNid[sourceNid] = this._rootCompositeFolder;
                    continue;
                }

                if (string.IsNullOrEmpty(folder.DisplayName))
                {
                    continue;
                }

                var otherParentFolder = folder.ParentFolder;

                if (otherParentFolder == null)
                {
                    continue;
                }

                CompositeFolder thisParentFolder;
                long otherParentNid = folder.CompositeFolderNbtEntry.FolderNodeEntry.ParentNid.Value;
                if (!destinationBySourceNid.TryGetValue(otherParentNid, out thisParentFolder))
                {
                    thisParentFolder = this.GetFolderByDisplayName(otherParentFolder.DisplayName);
                }

                if (thisParentFolder == null)
                {
                    this._file.ValidationResults.AddError("Folders", "FolderHierarchy",
                        string.Format("The parent folder '{0}' of folder '{1}' was not found; the folder was not copied.",
                            otherParentFolder.DisplayName, folder.DisplayName));
                    continue;
                }

                CompositeFolder thisFolder;
                long destinationNid;
                if (roleNids.TryGetValue(sourceNid, out destinationNid) && existingFoldersByNid.TryGetValue(destinationNid, out thisFolder))
                {
                    // The same folder in both files; keep the source's name for it.
                    if (!string.Equals(thisFolder.DisplayName, folder.DisplayName, StringComparison.Ordinal))
                    {
                        thisFolder.DisplayName = folder.DisplayName;
                    }
                }
                else
                {
                    thisFolder = thisParentFolder.GetSubfolderByDisplayName(folder.DisplayName);
                    if (thisFolder == null)
                    {
                        var nodeId = this._file.NodeDatabase.PeekNextNodeId(NidType.NID_TYPE_NORMAL_FOLDER);
                        thisFolder = this.CreateCompositeFolder(nodeId, thisParentFolder.CompositeFolderNbtEntry.FolderNodeEntry.Nid, folder.Class);
                        thisFolder.Folder.From(folder.Folder);
                        if (thisFolder.Class.HasValue)
                        {
                            thisFolder.ContentsTable.ExtendColumnsForContainerClass(thisFolder.Class.Value);
                        }

                        if (this._file.MessageStore.RootMailboxFolderNid ==
                            folder.CompositeFolderNbtEntry.FolderNodeEntry.Nid)
                        {
                            thisFolder.ContentsTable.ExtendColumnsForInbox();
                        }

                        thisParentFolder.AddNewSubFolder(thisFolder);
                    }
                }

                destinationBySourceNid[sourceNid] = thisFolder;

                foreach (var message in folder.GetMapiMessages())
                {
                    thisFolder.AddMapiMessage(message);
                }
            }
        }

        /// <summary>
        ///     Maps the NID of each folder with a fixed role in a source file to the NID of the folder with the same
        ///     role in this hierarchy.
        /// </summary>
        /// <param name="sourceStore">The message store of the source file.</param>
        /// <remarks>
        ///     The top folder, Deleted Items, the search root and the common views are found through the entry IDs in
        ///     the message store of each file. A role the source's store does not declare is not mapped (Outlook files
        ///     have no entry for the common views): the NID of a new file must not be assumed for it, because in an
        ///     older file that NID can belong to another folder. Only the top folder, whose NID is the same in every
        ///     file, falls back to its fixed NID.
        /// </remarks>
        private Dictionary<long, long> MapFolderRoles(MessageStore sourceStore)
        {
            var result = new Dictionary<long, long>();
            result[(long)SpecialInternalNid.NID_ROOT_FOLDER] = (long)SpecialInternalNid.NID_ROOT_FOLDER;

            var destinationStore = this._file.MessageStore;
            AddFolderRole(result, sourceStore, destinationStore, s => s.RootMailboxFolderNid, SpecialInternalNid.NID_IPM_SUBTREE, true);
            AddFolderRole(result, sourceStore, destinationStore, s => s.DeletedItemsFolderNid, SpecialInternalNid.NID_IPM_WASTEBASKET, false);
            AddFolderRole(result, sourceStore, destinationStore, s => s.SearchFolderNid, SpecialInternalNid.NID_FINDER, false);
            AddFolderRole(result, sourceStore, destinationStore, s => s.CommonViewsNid, SpecialInternalNid.NID_COMMON_VIEWS, false);
            return result;
        }

        private static void AddFolderRole(
            Dictionary<long, long> roleNids,
            MessageStore sourceStore,
            MessageStore destinationStore,
            Func<MessageStore, NodeID> roleNid,
            SpecialInternalNid newFileNid,
            bool sameNidInEveryFile)
        {
            long? sourceNid = ReadFolderRoleNid(sourceStore, roleNid);
            if (!sourceNid.HasValue && sameNidInEveryFile)
            {
                sourceNid = (long)newFileNid;
            }

            if (!sourceNid.HasValue)
            {
                return;
            }

            long destinationNid = ReadFolderRoleNid(destinationStore, roleNid) ?? (long)newFileNid;
            roleNids[sourceNid.Value] = destinationNid;
        }

        private static long? ReadFolderRoleNid(MessageStore store, Func<MessageStore, NodeID> roleNid)
        {
            if (store == null)
            {
                return null;
            }

            try
            {
                long nid = roleNid(store).Value;
                return nid != 0 ? nid : (long?)null;
            }
            catch (Exception)
            {
                // No entry ID for this folder in the store, or one that cannot be read.
                return null;
            }
        }

        internal void SetExistingRoot()
        {
            this.rootNBTEntry = new CompositeFolderNBTEntry();
            this._rootCompositeFolder = this.GetCompositeFolder(
                this.rootNBTEntry, SpecialInternalNid.NID_ROOT_FOLDER,0);

            if (this._rootCompositeFolder == null)
            {
                this._file.ValidationResults.AddError("Folders", "FolderHierarchy",
                    "Root folder node entry not found.");
            }

            // The top folder is the one in the tree below the root, so that changes made through Top are part of
            // the folder tree that is enumerated and written. Reading it separately would give a second, detached
            // copy of the top folder and everything under it.
            if (this._rootCompositeFolder != null)
            {
                this.Top = this._rootCompositeFolder.GetDepthFirstFolderEnumerator().ToIEnumerable().FirstOrDefault(
                    x => x.CompositeFolderNbtEntry.FolderNodeEntry.NidValue == (long)SpecialInternalNid.NID_IPM_SUBTREE);
            }

            if (this.Top == null)
            {
                this.Top = this.GetCompositeFolder(new CompositeFolderNBTEntry(), SpecialInternalNid.NID_IPM_SUBTREE, 0);
                if (this.Top != null)
                {
                    this._file.ValidationResults.AddError("Folders", "FolderHierarchy",
                        "The top folder is not listed below the root folder, so it is not part of the folder tree. " +
                        "Items added to it are not written.");
                }
            }
        }

        /// <summary>
        ///     Writes the minimum required folders for the PST file.
        /// </summary>
        /// <remarks>
        ///     The specification incorrectly sets the content count to the number of folders. In real life PSTs these are 0.
        ///     <para>
        ///         MS-PST 2.7.3.4 Folders
        ///     </para>
        /// </remarks>
        internal void CreateMinimalFolderHierarchy()
        {
            this.CreateMinimalFolderHierarchy(new FolderHierarchyCreationArguments());
        }

        internal void CreateMinimalFolderHierarchy(FolderHierarchyCreationArguments arguments)
        {
            this.CreateRootFolder();


            this.Top = this.CreateCompositeFolder(new NodeID() { Value = (uint)SpecialInternalNid.NID_IPM_SUBTREE }, this._rootCompositeFolder.CompositeFolderNbtEntry.FolderNodeEntry.Nid,null);

            this.Top.DisplayName = arguments.TopFolderName;
            this._spamSearchFolder = this.CreateSearchFolder(new NodeID() { Value = 0x2223 }, this._rootCompositeFolder.CompositeFolderNbtEntry.FolderNodeEntry.Nid);
            this._spamSearchFolder.DisplayName = "SPAM Search Folder 2";

            //NID_TYPE_SEARCH_UPDATE_QUEUE
            this._nodeDatabase.AddNode(0x2226);
            //NID_TYPE_SEARCH_CRITERIA_OBJECT
            var searchCriteriaObjectNode = this._nodeDatabase.AddNode(0x2227);
            this.CreateInitialSearchCriteriaObjectPropertyContext(searchCriteriaObjectNode);
            SearchFolderContentsTable.Create(this._file, this._nodeDatabase.AddNode(0x2230)).Write();

            var searchRootFolder = this.CreateCompositeFolder(new NodeID() { Value = (uint)SpecialInternalNid.NID_FINDER }, this._rootCompositeFolder.CompositeFolderNbtEntry.FolderNodeEntry.Nid,null);
            searchRootFolder.DisplayName = "Search Root";


            var deletedItemsCompositeFolder = this.CreateCompositeFolder(new NodeID() { Value = (uint)SpecialInternalNid.NID_IPM_WASTEBASKET }, this.Top.CompositeFolderNbtEntry.FolderNodeEntry.Nid,null);
            deletedItemsCompositeFolder.DisplayName = "Deleted Items";
            deletedItemsCompositeFolder.Comment = "Deleted Items folder";

            this._rootCompositeFolder.AddNewSubFolder(this._spamSearchFolder);
            this._rootCompositeFolder.AddNewSubFolder(this.Top);
            
            this._rootCompositeFolder.AddNewSubFolder(searchRootFolder);

            this.Top.AddNewSubFolder(deletedItemsCompositeFolder);
        }

        private void CreateInitialSearchCriteriaObjectPropertyContext(Node node)
        {
            var propertyContext = PropertyContextReaderWriter.Create(this._nodeDatabase, node);

            var readerWriter = new PropertyContextMapiPropertyReaderWriter(propertyContext, this._file.NamePropertyLookupMap);

            readerWriter.SetInteger32(0x660B,0);

            propertyContext.Write();
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     PidTagDisplayName property has to be present on the folder definition, even if its value is null. The
        ///     root folder is its own parent in the node B-tree, as in files written by Outlook; readers that build the
        ///     folder tree from the parent links (libpff) do not find the root folder otherwise.
        /// </remarks>
        private void CreateRootFolder()
        {
            this._rootCompositeFolder =
                this.CreateCompositeFolder(new NodeID() { Value = (uint)SpecialInternalNid.NID_ROOT_FOLDER }, new NodeID() { Value = (uint)SpecialInternalNid.NID_ROOT_FOLDER }, null);
            this._rootCompositeFolder.Folder.PropertyStorage.SetValue(Constants.PidTagDisplayName, PropertyType.PtypString, null);
        }

        internal CompositeFolder CreateCompositeFolder(NodeID nodeID, NodeID parentNodeId, Class? contentClass)
        {
            var propertyContextNode = this._nodeDatabase.AddNode(nodeID, parentNodeId);
            var hierarchyTableNode = this._nodeDatabase.AddNode(NodeID.Create(NidType.NID_TYPE_HIERARCHY_TABLE, nodeID.NidIndex));
            var contentsTableNode = this._nodeDatabase.AddNode(NodeID.Create(NidType.NID_TYPE_CONTENTS_TABLE, nodeID.NidIndex));
            var associatedContentsTableNode = this._nodeDatabase.AddNode(NodeID.Create(NidType.NID_TYPE_ASSOC_CONTENTS_TABLE, nodeID.NidIndex));

            var compositeFolderNodeSet = new CompositeFolderNodeSet(
                propertyContextNode,
                hierarchyTableNode,
                contentsTableNode,
                associatedContentsTableNode);

            return CompositeFolder.Create(this._file, compositeFolderNodeSet, contentClass);
        }

        private SearchFolder CreateSearchFolder(NodeID nodeID, NodeID parentNodeId)
        {
            var propertyContextNode = this._nodeDatabase.AddNode(nodeID, parentNodeId);



            return SearchFolder.Create(this._file, propertyContextNode);
        }

        /// <summary>
        ///     Gets and builds a CompositeFolder from the specified NBT entry.
        /// </summary>
        /// <param name="folderNbtEntry"></param>
        /// <param name="nodeId"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Uses an explicit stack instead of recursion to avoid stack overflows on
        ///     deeply nested or cyclic folder hierarchies in crafted PST files.
        /// </remarks>
        private CompositeFolder GetCompositeFolder(CompositeFolderNBTEntry folderNbtEntry, NodeID nodeId, int level)
        {
            const int MaxDepth = 500;

            var result = this.ReadCompositeFolderEntry(folderNbtEntry, nodeId);
            if (result == null)
            {
                return null;
            }

            var visited = new HashSet<uint>();
            visited.Add((uint)nodeId);

            var stack = new Stack<KeyValuePair<CompositeFolder, int>>();
            stack.Push(new KeyValuePair<CompositeFolder, int>(result, level));

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                var currentFolder = current.Key;
                var currentDepth = current.Value;
                uint currentNid = currentFolder.CompositeFolderNbtEntry.FolderNodeEntry.Nid;

                foreach (FolderHierarchyTableContextRow subFolderRow in currentFolder.HierarchyTable.GetSubFolders())
                {
                    uint subFolderNid = subFolderRow.TableRow.TCROWID.dwRowID;
                    NidType nidType = NodeID.GetNidType((NodeID)subFolderNid);

                    if (nidType != NidType.NID_TYPE_NORMAL_FOLDER)
                    {
                        continue;
                    }

                    if (subFolderNid == currentNid)
                    {
                        continue;
                    }

                    if (visited.Contains(subFolderNid))
                    {
                        this._file.ValidationResults.AddError("Folders", "FolderHierarchy",
                            string.Format("Cycle detected in folder hierarchy: folder with Node ID:{0} already visited.", subFolderNid));
                        continue;
                    }

                    if (currentDepth >= MaxDepth)
                    {
                        this._file.ValidationResults.AddError("Folders", "FolderHierarchy",
                            string.Format("Maximum folder depth ({0}) exceeded at Node ID:{1}.", MaxDepth, subFolderNid));
                        continue;
                    }

                    var subCompositeFolder = this.ReadCompositeFolderEntry(new CompositeFolderNBTEntry(), subFolderNid);
                    if (subCompositeFolder == null)
                    {
                        this._file.ValidationResults.AddError("Folders", "FolderHierarchy",
                            string.Format("Sub folder node with Node ID:{0} not found for hierarchy table of node {1}.",
                                subFolderNid, currentNid));
                    }
                    else
                    {
                        if (subCompositeFolder.CompositeFolderNbtEntry.FolderNodeEntry.ParentNid != currentNid)
                        {
                            this._file.ValidationResults.AddError("Folders", "FolderHierarchy",
                                string.Format("Sub folder node with Node ID:{0} has invalid Parent Nid. Expected based on hierarchy table: {1}, actual:{2}.",
                                    subFolderNid, currentNid, subCompositeFolder.CompositeFolderNbtEntry.FolderNodeEntry.ParentNid));
                        }
                        currentFolder.AddExistingSubFolder(subCompositeFolder);
                        visited.Add(subFolderNid);
                        stack.Push(new KeyValuePair<CompositeFolder, int>(subCompositeFolder, currentDepth + 1));
                    }
                }
            }

            return result;
        }

        /// <summary>
        ///     Reads a single CompositeFolder entry from the NDB without recursing into subfolders.
        /// </summary>
        /// <param name="folderNbtEntry">The folder nbt entry used by the operation.</param>
        /// <param name="nodeId">The node id identifier.</param>
        private CompositeFolder ReadCompositeFolderEntry(CompositeFolderNBTEntry folderNbtEntry, NodeID nodeId)
        {
            var foundEntry = this._nodeDatabase.GetNodeEntryByNID(nodeId);
            if (!foundEntry.IsFound)
            {
                this._file.ValidationResults.AddError("Folders", "FolderHierarchy",
                    string.Format("Folder entry with Node ID:{0} not found.", nodeId));
                return null;
            }
            folderNbtEntry.FolderNodeEntry = foundEntry.Value;

            var rootCompositeEntries =
                this._nodeDatabase.GetNodeEntryByIndex(folderNbtEntry.FolderNodeEntry.Nid.NidIndex).ToList();

            folderNbtEntry.HierarchyTableNodeEntry =
                rootCompositeEntries.Find(x => x.Nid.NidType == NidType.NID_TYPE_HIERARCHY_TABLE);
            folderNbtEntry.ContentsTableNodeEntry =
                rootCompositeEntries.Find(x => x.Nid.NidType == NidType.NID_TYPE_CONTENTS_TABLE);
            folderNbtEntry.AssociatedContentsTableNodeEntry =
                rootCompositeEntries.Find(x => x.Nid.NidType == NidType.NID_TYPE_ASSOC_CONTENTS_TABLE);

            if (folderNbtEntry.HierarchyTableNodeEntry == null)
            {
                this._file.ValidationResults.AddError("Folders", "FolderHierarchy",
                    string.Format("Hierarchy table not found for folder {0}.", nodeId));
            }

            if (folderNbtEntry.ContentsTableNodeEntry == null)
            {
                this._file.ValidationResults.AddError("Folders", "FolderHierarchy",
                    string.Format("Contents table not found for folder {0}.", nodeId));
            }

            if (folderNbtEntry.AssociatedContentsTableNodeEntry == null)
            {
                this._file.ValidationResults.AddError("Folders", "FolderHierarchy",
                    string.Format("Associated contents table not found for folder {0}.", nodeId));
            }

            return CompositeFolder.Read(this._file, folderNbtEntry);
        }

        private CompositeFolderNBTEntry rootNBTEntry;

        internal CompositeFolderNBTEntry RootNBTEntry
        {
            get
            {
                return this.rootNBTEntry;
            }
        }

        private CompositeFolder _rootCompositeFolder;

        /// <summary>
        /// Gets or sets the root composite folder value.
        /// </summary>
        public CompositeFolder RootCompositeFolder
        {
            get
            {
                return this._rootCompositeFolder;
            }
        }

        /// <summary>
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        public IEnumerable<CompositeFolder> GetAllFoldersFlatDepthFirst()
        {
            if (this.RootCompositeFolder == null)
            {
                // The hierarchy could not be read; the reason is in the file's validation results.
                return new CompositeFolder[0];
            }

            return PstCorruption.Guard(
                () => this.RootCompositeFolder.GetDepthFirstFolderEnumerator().ToIEnumerable().ToList(),
                "the folders could not be listed");
        }

        /// <summary>
        ///     Gets a folder by its display name from all folders.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public CompositeFolder GetFolderByDisplayName(string name)
        {
            return
                this.GetAllFoldersFlatDepthFirst()
                    .FirstOrDefault(x => string.Equals(x.Folder.DisplayName, name, StringComparison.InvariantCultureIgnoreCase));
        } 

        /// <summary>
        ///     Gets a folder by its NID of its PC from all folders.
        /// </summary>
        /// <param name="nid"></param>
        /// <returns></returns>
        internal CompositeFolder GetFolderByNid(uint nid)
        {
            return
                this.GetAllFoldersFlatDepthFirst()
                    .FirstOrDefault(x => x.CompositeFolderNbtEntry.FolderNodeEntry.NidValue == nid);
        }

        /// <summary>
        /// Gets or sets the top value.
        /// </summary>
        public CompositeFolder Top { get; private set; }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        public void Write()
        {
            if (this._rootCompositeFolder != null)
            {
                this._rootCompositeFolder.Write();
            }
            if (this._spamSearchFolder != null)
            {
                this._spamSearchFolder.Write();
            }
            
        }
    }
}
