namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     
    /// </summary>
    public class MapiFolder : AbstractMapiItem
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiFolder"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        internal MapiFolder(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        /// <summary>
        ///     Gets or sets the access control list (ACL) of the folder.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.2.9 PidTagAccessControlListData Property
        /// </remarks>
        public byte[] AccessControlListData
        {
            get
            {
                return this.GetBinary(Constants.PidTagAccessControlListData);
            }

            set
            {
                this.SetBinary(Constants.PidTagAccessControlListData, value);
            }
        }

        /// <summary>
        ///     Gets or sets a Folder EntryID structure, as specified in [MS-OXCDATA] section 2.2.4.1, that specifies the name-service
        ///     entry ID of a directory object that refers to a public folder. This property is set only for public
        ///     folders.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.4 PidTagAddressBookEntryId Property
        /// </remarks>
        public byte[] AddressBookEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagAddressBookEntryId);
            }

            set
            {
                this.SetBinary(Constants.PidTagAddressBookEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the count of items in the associated contents table of the folder.
        /// </summary>
        public int? AssociateContentCount
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAssociatedContentCount);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAssociatedContentCount,value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the folder is hidden. 
        ///     The value of this property is nonzero if the folder is hidden; the value is zero otherwise.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.2.1 PidTagAttributeHidden Property
        /// </remarks>
        public bool? AttributeHidden
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagAttributeHidden);
            }

            set
            {
                this.SetBoolean(Constants.PidTagAttributeHidden, value);
            }
        }


        /// <summary>
        ///     Gets or sets a comment about the purpose or content of the folder. 
        ///     This property is present only if the client sets it when the folder is created. 
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.2.2 PidTagComment Property
        /// </remarks>
        public string Comment
        {
            get
            {
                return this.GetString(Constants.PidTagComment);
            }

            set
            {
                this.SetString(Constants.PidTagComment, value);
            }
        }

        /// <summary>
        ///     Gets or sets the type of Message object that the folder contains.
        ///     The value of this property MUST begin with "IPF.". 
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.2.3 PidTagContainerClass Property
        /// </remarks>
        public String ContainerClass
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
        /// Gets or sets the container flags value.
        /// </summary>
        public int? ContainerFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagContainerFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagContainerFlags,value);
            }
        }

        /// <summary>
        ///     Gets or sets the identifiers of the subfolders that are contained in the folder. 
        ///     The value of this property MUST begin with "IPF.". 
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.2.4 PidTagContainerHierarchy Property
        /// </remarks>
        public byte[] ContainerHierarchy
        {
            get
            {
                return this.GetBinary(Constants.PidTagContainerHierarchy);
            }

            set
            {
                this.SetObject(Constants.PidTagContainerHierarchy, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number of messages in a folder, as computed by the message store. 
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.1 PidTagContentCount Property
        /// </remarks>
        public int? ContentCount
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagContentCount);
            }

            set
            {
                this.SetInteger32(Constants.PidTagContentCount, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number of unread messages in a folder, as computed by the message store.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.2 PidTagContentUnreadCount Property
        /// </remarks>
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
        ///     Gets or sets the total number of messages that have been deleted from a folder, 
        ///     excluding messages that have been deleted from the folder's subfolders.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.13 PidTagDeletedCountTotal Property
        /// </remarks>
        public int? DeletedCountTotal
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagDeletedCountTotal);
            }

            set
            {
                this.SetInteger32(Constants.PidTagDeletedCountTotal, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the time when the folder was soft deleted.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.3 PidTagDeletedOn Property
        /// </remarks>
        public DateTime? DeletedOn 
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagDeletedOn);
            }

            set
            {
                this.SetTime(Constants.PidTagDeletedOn, value);
            }
        }

        /// <summary>
        ///     Gets or sets the display name of the folder. Sibling folders MUST have unique display names.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.2.5 PidTagDisplayName Property
        /// </remarks>
        public override string DisplayName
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
        ///     Gets or sets identifiers of the FAI messages that are contained in the folder. 
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.2.6 PidTagFolderAssociatedContents Property
        /// </remarks>
        public byte[] FolderAssociatedContents
        {
            get
            {
                return this.GetBinary(Constants.PidTagFolderAssociatedContents);
            }

            set
            {
                this.SetObject(Constants.PidTagFolderAssociatedContents, value);
            }
        }

        /// <summary>
        ///     Gets or sets a FID structure ([MSOXCDATA] section 2.2.1.1) that uniquely identifies a folder.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.5 PidTagFolderId Property
        /// </remarks>
        public long? FolderId
        {
            get
            {
                return this.GetNullableInteger64(Constants.PidTagFolderId);
            }

            set
            {
                this.SetInteger64(Constants.PidTagFolderId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the type of the folder.
        /// </summary>
        /// <remarks>
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Folder type</term>
        ///             <term>Value</term>
        ///             <term>Description</term>
        ///         </listheader>
        ///         <item>
        ///             <term>FOLDER_ROOT</term>
        ///             <term>0</term>
        ///             <term>The Root folder of the folder hierarchy table; that is, a folder that has no parent folder.</term>
        ///         </item>
        ///         <item>
        ///             <term>FOLDER_GENERIC</term>
        ///             <term>1</term>
        ///             <term>A generic folder that contains messages and other folders.</term>
        ///         </item>
        ///         <item>
        ///             <term>FOLDER_SEARCH</term>
        ///             <term>2</term>
        ///             <term>A folder that contains the results of a search, in the form of links to messages that meet search criteria.</term>
        ///         </item>
        ///     </list>
        ///     Reference: MS-OXCFOLD 2.2.2.2.2.7 PidTagFolderType Property
        /// </remarks>
        public int? FolderType
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagFolderType);
            }

            set
            {
                this.SetInteger32(Constants.PidTagFolderType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number of subfolders in the folder. 
        ///     The value of this property monotonically increases every time a subfolder is added to or deleted from the folder. 
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.7 PidTagHierarchyChangeNumber Property
        /// </remarks>
        public int? HierarchyChangeNumber
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagHierarchyChangeNumber);
            }

            set
            {
                this.SetInteger32(Constants.PidTagHierarchyChangeNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the time, in Coordinated Universal Time (UTC), that the folder was last changed.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.11 PidTagLocalCommitTime Property
        /// </remarks>
        public DateTime? LocalCommitTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagLocalCommitTime);
            }

            set
            {
                this.SetTime(Constants.PidTagLocalCommitTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the most recent time that a top level object within a folder was changed. 
        ///     Top level objects include messages and subfolders within the folder but not objects within the folder's subfolders.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.12 PidTagLocalCommitTimeMax Property
        /// </remarks>
        public DateTime? LocalCommitTimeMax
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagLocalCommitTimeMax);
            }

            set
            {
                this.SetTime(Constants.PidTagLocalCommitTimeMax, value);
            }
        }

        /// <summary>
        ///     Gets or sets the aggregate size of messages in the folder. 
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.8 PidTagMessageSize Property
        /// </remarks>
        public int? MessageSize
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagMessageSize);
            }

            set
            {
                this.SetInteger32(Constants.PidTagMessageSize, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the 64-bit version of the MessageSize property. 
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.9 PidTagMessageSizeExtended Property
        /// </remarks>
        public long? MessageSizeExtended
        {
            get
            {
                return this.GetNullableInteger64(Constants.PidTagMessageSize);
            }

            set
            {
                this.SetInteger64(Constants.PidTagMessageSize, value);
            }
        }

        /// <summary>
        ///     Gets or sets a a Folder EntryID structure, as specified in [MS-OXCDATA] section 2.2.4.1,
        ///     that specifies the entry ID of the folder that contains the message or subfolder.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.6 PidTagParentEntryId Property
        /// </remarks>
        public byte[] ParentEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagParentEntryId);
            }

            set
            {
                this.SetBinary(Constants.PidTagParentEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the client's folder permissions. 
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.2.8 PidTagRights Property
        /// </remarks>
        public int? Rights
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRights);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRights, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the folder has any subfolders. 
        ///     The value of this property is nonzero if the folder has subfolders; the value is zero otherwise.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCFOLD 2.2.2.2.1.10 PidTagSubfolders Property
        /// </remarks>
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
    }
}
