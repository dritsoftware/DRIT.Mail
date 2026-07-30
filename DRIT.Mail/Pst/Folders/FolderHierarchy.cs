using DRIT.Mail.Mapi.API;

namespace DRIT.Mail.Pst.Folders
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Shared.Linq;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;

    /// <summary>
    /// Represents the FolderHierarchy class.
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
        ///     IT is assumed that the minimal folder hierarchy exists in both, with the same folder names.
        /// </remarks>
        public void From(FolderHierarchy folderHierarchy)
        {
            if (this._rootCompositeFolder == null)
            {
                this.CreateRootFolder();
            }

            foreach (var folder in folderHierarchy.GetAllFoldersFlatDepthFirst())
            {
                if (string.IsNullOrEmpty(folder.DisplayName))
                {
                    continue;
                }

                var otherParentFolder = folder.ParentFolder;

                if (otherParentFolder == null)
                {
                    continue;
                }


                var thisParentFolder = this.GetFolderByDisplayName(otherParentFolder.DisplayName);
                
                
                CompositeFolder thisFolder = thisParentFolder.GetSubfolderByDisplayName(folder.DisplayName);
                if (thisFolder == null)
                {
                    var nodeId = this._file.NodeDatabase.PeekNextNodeId(NidType.NID_TYPE_NORMAL_FOLDER);
                    thisFolder = this.CreateCompositeFolder(nodeId, thisParentFolder.CompositeFolderNbtEntry.FolderNodeEntry.Nid, folder.Class);
                    //thisFolder.ContainerClass = folder.ContainerClass;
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
                

                foreach (var message in folder.GetMapiMessages())
                {
                    thisFolder.AddMapiMessage(message);
                }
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

            this.Top = this.GetCompositeFolder(new CompositeFolderNBTEntry(), SpecialInternalNid.NID_IPM_SUBTREE, 0);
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
        ///     PidTagDisplayName property has to be present on the folder definition, even if its value is null.
        /// </remarks>
        private void CreateRootFolder()
        {
            this._rootCompositeFolder =
                this.CreateCompositeFolder(new NodeID() { Value = (uint)SpecialInternalNid.NID_ROOT_FOLDER }, 0,null);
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
        /// The RootCompositeFolder method.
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
            return this.RootCompositeFolder.GetDepthFirstFolderEnumerator().ToIEnumerable();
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
        /// Gets or sets the Top.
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
