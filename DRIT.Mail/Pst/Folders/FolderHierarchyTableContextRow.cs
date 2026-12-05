namespace DRIT.Mail.Pst.Folders
{
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.MessagingLayer;

    /// <summary>
    ///     Represents a row in the Hierarchy Table
    /// </summary>
    /// <remarks>
    ///     
    ///     Reference: 2.4.4.4 Hierarchy Table
    /// </remarks>
    internal class FolderHierarchyTableContextRow : AbstractTableContextRow
    {

        public FolderHierarchyTableContextRow(TableContextReaderWriter tableContext, TableRow tableRow)
            : base(tableContext,tableRow)
        {
            
        }

        /// <summary>
        ///     Gets or sets the Container class of the subFolder object.
        /// </summary>
        public string ContainerClass
        {
            get
            {
                return this.GetString(Constants.PidTagContainerClass);
            }

            set
            {
                this.SetString(Constants.PidTagContainerClass, value);
            }
        }

        /// <summary>
        ///   Gets or sets the total number of items in the Folder object.  
        /// </summary>
        public int? ContentCount
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagContentCount);
            }

            set
            {
                this.SetInteger32(Constants.PidTagContentCount,value);
            }
        }

        /// <summary>
        ///   Gets or sets the Number of unread items in the folder object.  
        /// </summary>
        public int? ContentUnreadCount
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagContentUnreadCount);
            }

            set
            {
                this.SetInteger32(Constants.PidTagContentUnreadCount, value);
            }
        }

        /// <summary>
        ///     Gets or sets the display name of sub-Folder object.
        /// </summary>
        public string DisplayName
        {
            get
            {
                return this.GetString(Constants.PidTagDisplayName);
            }

            set
            {
                this.SetString(Constants.PidTagDisplayName, value);
            }
        }

        /// <summary>
        ///   Gets or sets the ltp row id value.
        /// </summary>
        public int? LtpRowId
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagLtpRowId);
            }

            set
            {
                this.SetInteger32(Constants.PidTagLtpRowId, value);
            }
        }

        /// <summary>
        ///   Gets or sets the LTP Row Version..  
        /// </summary>
        public int? LtpRowVer
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagLtpRowVer);
            }

            set
            {
                this.SetInteger32(Constants.PidTagLtpRowVer, value);
            }
        }

        /// <summary>
        ///   Gets or sets the Total number of hidden items in sub-Folder object.  
        /// </summary>
        public int? PstHiddenCount
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagPstHiddenCount);
            }

            set
            {
                this.SetInteger32(Constants.PidTagPstHiddenCount, value);
            }
        }

        /// <summary>
        ///   Gets or sets the Unread hidden items in sub-Folder object.  
        /// </summary>
        public int? PstHiddenUnread
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagPstHiddenUnread);
            }

            set
            {
                this.SetInteger32(Constants.PidTagPstHiddenUnread, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Replication Change Number.
        /// </summary>
        public long? ReplChangenum
        {
            get
            {
                return this.GetNullableInteger64(Constants.PidTagReplChangenum);
            }

            set
            {
                this.SetInteger64(Constants.PidTagReplChangenum, value);
            }
        }

        /// <summary>
        ///     Gets or sets the replication flags.
        /// </summary>
        public int? ReplFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagReplFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagReplFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Replication Item ID.
        /// </summary>
        public int? ReplItemid
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagReplItemid);
            }

            set
            {
                this.SetInteger32(Constants.PidTagReplItemid,value);
            }
        }

        /// <summary>
        ///     Gets or sets the Replication Version History.
        /// </summary>
        public byte[] ReplVersionHistory
        {
            get
            {
                return this.GetBinary(Constants.PidTagReplVersionHistory);
            }

            set
            {
                this.SetBinary(Constants.PidTagReplVersionHistory, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the Folder object has any sub-Folder objects.
        /// </summary>
        public bool? Subfolders
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagSubfolders);
            }

            set
            {
                this.SetBoolean(Constants.PidTagSubfolders, value);
            }
        }

        /// <summary>
        ///     Sets the values of the columns the table has. Tables of files written by other versions of Outlook, or
        ///     repaired by a tool, do not have every column.
        /// </summary>
        public void From(MapiFolder mapiFolder)
        {
            var columns = new System.Collections.Generic.HashSet<ushort>(this.GetPropertyIds());

            if (columns.Contains(Constants.PidTagContainerClass))
            {
                this.ContainerClass = mapiFolder.ContainerClass;
            }

            if (columns.Contains(Constants.PidTagDisplayName))
            {
                this.DisplayName = mapiFolder.DisplayName;
            }

            if (columns.Contains(Constants.PidTagContentCount))
            {
                this.ContentCount = mapiFolder.ContentCount;
            }

            if (columns.Contains(Constants.PidTagContentUnreadCount))
            {
                this.ContentUnreadCount = mapiFolder.ContentUnreadCount;
            }

            if (columns.Contains((ushort)PstPropertyTag.PidTagPstHiddenCount))
            {
                this.PstHiddenCount = mapiFolder.GetNullableInteger32((ushort)PstPropertyTag.PidTagPstHiddenCount);
            }

            if (columns.Contains((ushort)PstPropertyTag.PidTagPstHiddenUnread))
            {
                this.PstHiddenUnread = mapiFolder.GetNullableInteger32((ushort)PstPropertyTag.PidTagPstHiddenUnread);
            }

            if (columns.Contains(Constants.PidTagSubfolders))
            {
                this.Subfolders = mapiFolder.Subfolders;
            }
        }
    }
}
