namespace DRIT.Mail.Pst.Folders
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;

    /// <summary>
    /// 
    /// </summary>
    public class CompositeFolder : Folder
    {
        private AbstractPstFile _file;

        private readonly CompositeFolderNBTEntry _compositeFolderNbtEntry;

        private Dictionary<uint,CompositeFolder> _subCompositeFolders;

        internal CompositeFolder(AbstractPstFile file, CompositeFolderNBTEntry compositeFolderNbtEntry, PstPropertyContextFolder folder)
            : base(folder)
        {
            this._file = file;
            this._compositeFolderNbtEntry = compositeFolderNbtEntry;
            this._subCompositeFolders = new Dictionary<uint, CompositeFolder>();
            this.Folder = folder;
        }

        internal static CompositeFolder Create(
            AbstractPstFile file,
            CompositeFolderNodeSet compositeFolderNodeSet,
            Class? contentClass)
        {
            var propertyContext = PropertyContextReaderWriter.Create(file.NodeDatabase, compositeFolderNodeSet.FolderNode);
            var propertyStorage = new PropertyContextMapiPropertyReaderWriter(propertyContext, file.NamePropertyLookupMap);
            var propertyContextFolder = new PstPropertyContextFolder(propertyStorage);

            var folder = new CompositeFolder(file, compositeFolderNodeSet.ToCompositeFolderNbtEntry(), propertyContextFolder);
            

            folder.HierarchyTable = FolderHierarchyTable.Create(file, compositeFolderNodeSet.HierarchyTableNode);
            folder.ContentsTable = FolderContentsTable.Create(file, compositeFolderNodeSet.ContentsTableNode,contentClass);
            folder.AssociatedContentsTable = FolderAssociatedContentsTable.Create(file, compositeFolderNodeSet.AssociatedContentsTableNode);

            return folder;
        }

        internal static CompositeFolder Read(AbstractPstFile file, CompositeFolderNBTEntry compositeFolderNbtEntry)
        {
            var propertyStorage = new PropertyContextMapiPropertyReaderWriter(
                file,
                file.NodeDatabase.GetNode(compositeFolderNbtEntry.FolderNodeEntry));
            var propertyContextFolder = new PstPropertyContextFolder(propertyStorage);
            var folder = new CompositeFolder(file, compositeFolderNbtEntry, propertyContextFolder);

            folder.HierarchyTable = new FolderHierarchyTable(file, folder._file.NodeDatabase.GetNode(folder._compositeFolderNbtEntry.HierarchyTableNodeEntry));
            folder.HierarchyTable.Read(file.GetDataBlockStream());
            folder.ContentsTable = new FolderContentsTable(file, folder._file.NodeDatabase.GetNode(folder._compositeFolderNbtEntry.ContentsTableNodeEntry));
            folder.ContentsTable.Read(file.GetDataBlockStream());
            folder.AssociatedContentsTable = new FolderAssociatedContentsTable(file, folder._file.NodeDatabase.GetNode(folder._compositeFolderNbtEntry.AssociatedContentsTableNodeEntry));
            folder.AssociatedContentsTable.Read(file.GetDataBlockStream());

            return folder;
        }

        internal PstPropertyContextFolder Folder { get; private set; }

        internal FolderHierarchyTable HierarchyTable { get; private set; }

        internal FolderContentsTable ContentsTable { get; private set; }

        internal FolderAssociatedContentsTable AssociatedContentsTable { get; private set; }


        internal CompositeFolderNBTEntry CompositeFolderNbtEntry
        {
            get
            {
                return this._compositeFolderNbtEntry;
            }
        }

        internal AbstractPstFile File
        {
            get
            {
                return this._file;
            }
        }

        /// <summary>
        ///     Adds a new sub folder with the specified class and display name to the current folder.
        /// </summary>
        /// <param name="contentClass"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public CompositeFolder AddSubFolder(Class contentClass,string name)
        {
            var nodeId = this.File.NodeDatabase.PeekNextNodeId(NidType.NID_TYPE_NORMAL_FOLDER);
            var subFolder = this.File.Folders.CreateCompositeFolder(nodeId, this.CompositeFolderNbtEntry.FolderNodeEntry.Nid,contentClass);
            subFolder.Class = contentClass;
            subFolder.DisplayName = name;
            this.AddNewSubFolder(subFolder);
            return subFolder;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public PstAppointment AddAppointment()
        {
            if (this.Class.Value != Mapi.API.Class.Appointment)
            {
                throw new InvalidOperationException("Cannot add appointment to a non Appointment specific folder");
            }
            var mapiAppointment = new PstMapiAppointment(this.CreatePropertyContextMapiPropertyReaderWriter());
            return PstAppointment.CreateNew(mapiAppointment,TimeZoneInfo.Local);
        }

        /// <summary>
        ///     Creates a property context for the message item.
        /// </summary>
        /// <returns></returns>
        private PropertyContextMapiPropertyReaderWriter CreatePropertyContextMapiPropertyReaderWriter()
        {
            var node = this.File.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
            node.NbtEntry.ParentNid = this._compositeFolderNbtEntry.FolderNodeEntry.Nid;
            var row = this.ContentsTable.AddRow(node.NbtEntry.Nid);
            var folderContentsRow = new FolderContentsTableContextRow(this.ContentsTable, row);
            folderContentsRow.MessageStatus = 0;
            this.Folder.ContentCount++;
            this.Folder.ContentUnreadCount++;
            var propertyContext = PropertyContextReaderWriter.Create(this.File.NodeDatabase, node);
            var mapiPropertyReaderWriter = new PropertyContextMapiPropertyReaderWriter(propertyContext, this.File.NamePropertyLookupMap);
            mapiPropertyReaderWriter.File = this.File;
            return mapiPropertyReaderWriter;
        }

        /// <summary>
        /// The AddContact method.
        /// </summary>
        public PstContact AddContact()
        {
            if (this.Class.Value != Mapi.API.Class.Contact)
            {
                throw new InvalidOperationException("Cannot add contact to a non Contact specific folder");
            }

            var mapiContact = new PstMapiContact(this.CreatePropertyContextMapiPropertyReaderWriter());
            return new PstContact(mapiContact);
        }

        /// <summary>
        /// The AddEmailMessage method.
        /// </summary>
        public PstEmailMessage AddEmailMessage()
        {
            if (this.Class.Value != Mapi.API.Class.Mail)
            {
                throw new InvalidOperationException("Cannot add contact to a non Contact specific folder");
            }

            var mapiEmailMessage = new PstMapiEmailMessage(this.CreatePropertyContextMapiPropertyReaderWriter(),this);
            return new PstEmailMessage(mapiEmailMessage);
        }

        /// <summary>
        /// The AddTask method.
        /// </summary>
        public PstTask AddTask()
        {
            if (this.Class.Value != Mapi.API.Class.Task)
            {
                throw new InvalidOperationException("Cannot add task to a non task specific folder");
            }

            var mapiTask = new PstMapiTask(this.CreatePropertyContextMapiPropertyReaderWriter());

            return PstTask.CreateNew(mapiTask);
        }

        /// <summary>
        /// The AddMapiMessage method.
        /// </summary>
        public void AddMapiMessage(MapiMessage otherMapiMessage)
        {
            var mapiMessage = new PstMapiMessage(this.CreatePropertyContextMapiPropertyReaderWriter(),this);
            mapiMessage.From(otherMapiMessage);
            mapiMessage.Write();
            var flags = mapiMessage.MessageFlags;
            if (flags.HasValue && (flags.Value & (uint)MessageFlagValues.mfRead) == 1)
            {
                this.Folder.ContentUnreadCount--;
            }     
        }

        /// <summary>
        ///     Adds a copy of the specified message to this folder and writes it to the PST.
        /// </summary>
        /// <param name="otherMapiMessage">The message to copy into this folder.</param>
        public void AddMapiMessage(PstMapiMessage otherMapiMessage)
        {
            var mapiMessage = new PstMapiMessage(this.CreatePropertyContextMapiPropertyReaderWriter(), this);
            mapiMessage.From(otherMapiMessage);
            mapiMessage.Write();
            var flags = mapiMessage.MessageFlags;
            if (flags.HasValue && (flags.Value & (uint)MessageFlagValues.mfRead) == 1)
            {
                this.Folder.ContentUnreadCount--;
            }
        }

        /// <summary>
        ///     Adds a specified folder as a new sub folder.
        /// </summary>
        /// <param name="folder"></param>
        /// <remarks>
        ///     It will be added to the hierarchy table.
        /// </remarks>
        internal void AddNewSubFolder(CompositeFolder folder)
        {
            base.AddSubFolder(folder);
            this._subCompositeFolders.Add(folder.CompositeFolderNbtEntry.FolderNodeEntry.Nid, folder);
            var folderHierarchyRow =
                this.HierarchyTable.AddCreateHierarchyTableRow(folder.CompositeFolderNbtEntry.FolderNodeEntry.Nid);
            folderHierarchyRow.From(folder.Folder);
        }

        internal void AddNewSubFolder(SearchFolder folder)
        {
            base.AddSubFolder(folder);
            //this._subCompositeFolders.Add(folder);
            var folderHierarchyRow =
                this.HierarchyTable.AddCreateHierarchyTableRow(folder.FolderNodeEntry.Nid);
            folderHierarchyRow.From(folder.Folder);
        }

        internal void AddExistingSubFolder(CompositeFolder folder)
        {
            base.AddSubFolder(folder);
            this._subCompositeFolders.Add(folder.CompositeFolderNbtEntry.FolderNodeEntry.Nid,folder);
            //this.HierarchyTable.AddCreateHierarchyTableRow(folder.CompositeFolderNbtEntry.FolderNodeEntry.Nid).From(folder.Folder);
        }

        internal void DeleteItem(INdbFolderItem item)
        {
            this._file.NodeDatabase.RemoveNode(item.Node.NbtEntry.Nid);
            this.ContentsTable.DeleteRow(item.Node.NbtEntry.Nid);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerator<CompositeFolder> GetDepthFirstFolderEnumerator()
        {
            const int MaxDepth = 500;

            var visited = new HashSet<CompositeFolder>();
            var stack = new Stack<IEnumerator<CompositeFolder>>();

            visited.Add(this);
            yield return this;

            if (this._subCompositeFolders.Count > 0)
            {
                stack.Push(this._subCompositeFolders.Values.GetEnumerator());
            }

            while (stack.Count > 0)
            {
                var top = stack.Peek();
                if (top.MoveNext())
                {
                    var current = top.Current;
                    if (current != null && !visited.Contains(current))
                    {
                        visited.Add(current);
                        yield return current;
                        if (stack.Count < MaxDepth && current._subCompositeFolders.Count > 0)
                        {
                            stack.Push(current._subCompositeFolders.Values.GetEnumerator());
                        }
                    }
                }
                else
                {
                    stack.Pop();
                    top.Dispose();
                }
            }
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerator<CompositeFolder> GetDepthFirstSubFolderEnumerator()
        {
            foreach (CompositeFolder subFolder in this._subCompositeFolders.Values)
            {
                IEnumerator<CompositeFolder> subFolderEnumerator = subFolder.GetDepthFirstFolderEnumerator();
                while (subFolderEnumerator.MoveNext())
                {
                    yield return subFolderEnumerator.Current;
                }
            }
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerable<PstMapiAppointment> GetMapiAppointments()
        {
            return this.GetMessageNodes().Select(x => PstMapiAppointment.Get(this.File, x));
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerable<PstMapiContact> GetMapiContacts()
        {
            return this.GetMessageNodes().Select(x => PstMapiContact.Get(this.File, x));
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerable<PstMapiEmailMessage> GetMapiEmailMessages()
        {
            return this.GetMessageNodes().Select(x => new PstMapiEmailMessage(this.File, x,this));
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerable<PstMapiMessage> GetMapiMessages()
        {
            return this.GetMessageNodes().Select(x => new PstMapiMessage(this.File, x,this));
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerable<PstMapiTask> GetMapiTasks()
        {
            return this.GetMessageNodes().Select(x => PstMapiTask.Get(this.File, x));
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerable<PstTask> GetTasks()
        {
            return this.GetMapiTasks().Select(x => new PstTask(x));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     2.4.4.5.2 Locating Message Object Nodes
        ///     The RowIndex (section 2.3.4.3) of the contents table TC provides an efficient mechanism to locate 
        ///     the Message object PC node of every Message object in the Folder object. The dwRowIndex field 
        ///     represents the 0-based Message object row in the Row Matrix, whereas the dwRowID value 
        ///     represents the NID of the Message object node that corresponds to the row specified by RowIndex. 
        ///     For example, if a TCROWID is "{ dwRowID=0x200024, dwRowIndex=3 }", the NID that 
        ///     corresponds to the fourth (first being 0th) Message object row in the Row Matrix is 0x200024.
        /// </remarks>
        internal IEnumerable<NDBLayer.Node> GetMessageNodes()
        {
            var messageNids = new List<uint>();
            foreach (FolderContentsTableContextRow messageRow in this.ContentsTable.GetMessages())
            {
                uint messageNid = messageRow.TableRow.TCROWID.dwRowID;
                NidType nidType = NodeID.GetNidType((NodeID)messageNid);

                if (nidType == NidType.NID_TYPE_NORMAL_MESSAGE)
                {
                    messageNids.Add(messageNid);
                }
            }

            foreach (uint messageNid in messageNids)
            {
                var foundNode = this.File.NodeDatabase.GetNode(messageNid);
                if (!foundNode.IsFound)
                {
                    this.File.ValidationResults.AddError("Folders", "CompositeFolder",
                        string.Format("Node with NID {0} specified in the contents table not found in the database.", messageNid));
                    continue;
                }

                yield return foundNode.Value;
            }
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public CompositeFolder GetSubfolderByDisplayName(string displayName)
        {
            return
                this._subCompositeFolders.Values
                    .FirstOrDefault(x => string.Equals(x.Folder.DisplayName, displayName, StringComparison.InvariantCultureIgnoreCase));
        }

        /// <summary>
        /// The ToString method.
        /// </summary>
        public override string ToString()
        {
            return this.Folder.DisplayName;
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     Fills up the content table row fields from the existing message property contexts.
        /// </remarks>
        public void Write()
        {
            this.Update();

            this.Folder.Write();
            this.HierarchyTable.Write();
            this.ContentsTable.Write();
            this.AssociatedContentsTable.Write();

            foreach (var subFolder in this._subCompositeFolders.Values)
            {
                subFolder.Write();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     Update the Folder unread count based on the actual number unread messages. 
        /// </remarks>
        private void Update()
        {
            foreach (var message in this.GetMapiMessages())
            {

                var nodeId = message.PropertyContextMapiPropertyReaderWriter.Node.Nid;

                foreach (FolderContentsTableContextRow messageRow in this.ContentsTable.GetMessages())
                {
                    uint messageNid = messageRow.TableRow.TCROWID.dwRowID;
                    if (messageNid == nodeId)
                    {
                        messageRow.From(message.PropertyContextMapiPropertyReaderWriter);
                        var conversationId = EmailMessage.CalculateConversationId(message);
                        //TODO Remove for testing TestCalendar
                        //var conversationId = new byte[]{0x70,0x65,0x9F,0x64,0xA0,0xD9, 0x27, 0x7B, 0xB3, 0xD1, 0x5F, 0x52, 0x15, 0xBA, 0x50, 0xAB};
                        if (conversationId != null)
                        {
                            messageRow.SetBinary(Constants.PidTagConversationId, conversationId);
                        }
                        
                    }
                    
                }
            }


            foreach (var folderHierarchyRow in this.HierarchyTable.GetSubFolders())
            {
                //Search folders is not contained within the sub composite folders
                if (this._subCompositeFolders.ContainsKey(folderHierarchyRow.TableRow.TCROWID.dwRowID))
                {
                    var subFolder = this._subCompositeFolders[folderHierarchyRow.TableRow.TCROWID.dwRowID];

                    folderHierarchyRow.From(subFolder.Folder);
                }
                           
            }
            
        }
    }
}
