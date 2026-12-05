namespace DRIT.Mail.Mapi.API
{
    using System.Collections.Generic;

    using DRIT.Mail.Mapi;

    /// <summary>
    /// Provides folder functionality.
    /// </summary>
    public class Folder
    {
        private MapiFolder _mapiFolder;

        /// <summary>
        /// Initializes a new instance of the <see cref="Folder"/> class.
        /// </summary>
        /// <param name="mapiFolder">The mapi folder used by the operation.</param>
        public Folder(MapiFolder mapiFolder)
        {
            this._mapiFolder = mapiFolder;
            this.ContentCount = 0;
            this.ContentUnreadCount = 0;
            this.HasSubfolders = false;
            this._subFolders = new List<Folder>();
        }

        private List<Folder> _subFolders;

        private Folder parentFolder;

        /// <summary>
        /// Gets or sets the associate content count value.
        /// </summary>
        public int? AssociateContentCount
        {
            get
            {
                return this._mapiFolder.AssociateContentCount;
            }

            set
            {
                this._mapiFolder.AssociateContentCount = value;
            }
        }

        /// <summary>
        /// Gets or sets the comment value.
        /// </summary>
        public string Comment
        {
            get
            {
                return this._mapiFolder.Comment;
            }

            set
            {
                this._mapiFolder.Comment = value;
            }
        }

        /// <summary>
        /// Gets or sets the hidden value.
        /// </summary>
        public bool? Hidden
        {
            get
            {
                return this._mapiFolder.AttributeHidden;
            }

            set
            {
                this._mapiFolder.AttributeHidden = value;
            }
        }

        /// <summary>
        /// Gets or sets the class value.
        /// </summary>
        public Class? Class
        {
            get
            {
                return ClassConverter.ConvertFromContainerClass(this.ContainerClass);
            }

            set
            {
                this.ContainerClass = ClassConverter.ConvertToContainerClass(value);
            }
        }

        /// <summary>
        /// Gets or sets the container class value.
        /// </summary>
        public string ContainerClass
        {
            get
            {
                return this._mapiFolder.ContainerClass;
            }

            set
            {
                this._mapiFolder.ContainerClass = value;
            }
        }

        /// <summary>
        /// Gets or sets the content count value.
        /// </summary>
        public int? ContentCount
        {
            get
            {
                return this._mapiFolder.ContentCount;
            }

            set
            {
                this._mapiFolder.ContentCount = value;
            }
        }

        /// <summary>
        /// Gets or sets the content unread count value.
        /// </summary>
        public int? ContentUnreadCount
        {
            get
            {
                return this._mapiFolder.ContentUnreadCount;
            }

            set
            {
                this._mapiFolder.ContentUnreadCount = value;
            }
        }

        /// <summary>
        /// Gets or sets the deleted count total value.
        /// </summary>
        public int? DeletedCountTotal
        {
            get
            {
                return this._mapiFolder.DeletedCountTotal;
            }

            set
            {
                this._mapiFolder.DeletedCountTotal = value;
            }
        }

        /// <summary>
        /// Gets or sets the display name value.
        /// </summary>
        public string DisplayName
        {
            get
            {
                return this._mapiFolder.DisplayName;
            }

            set
            {
                this._mapiFolder.DisplayName = value;
            }
        }

        /// <summary>
        /// Gets or sets the folder id value.
        /// </summary>
        public long? FolderId
        {
            get
            {
                return this._mapiFolder.FolderId;
            }

            set
            {
                this._mapiFolder.FolderId = value;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this object has subfolders.
        /// </summary>
        public bool? HasSubfolders
        {
            get
            {
                return this._mapiFolder.Subfolders;
            }

            internal set
            {
                this._mapiFolder.Subfolders = value;
            }
        }

        /// <summary>
        /// Gets or sets the type value.
        /// </summary>
        public FolderType? Type
        {
            get
            {
                if (!this._mapiFolder.FolderType.HasValue)
                {
                    return null;
                }
                return (FolderType)this._mapiFolder.FolderType.Value;
            }

            set
            {
                if (value == null)
                {
                    this._mapiFolder.FolderType = null;
                    return;
                }

                this._mapiFolder.FolderType = (int)value.Value;
            }

        }

        /// <summary>
        /// Adds the sub folder.
        /// </summary>
        /// <param name="folder">The folder to process.</param>
        public virtual void AddSubFolder(Folder folder)
        {
            this._subFolders.Add(folder);
            this.HasSubfolders = true;
            folder.ParentFolder = this;
        }

        /// <summary>
        /// Gets or sets the parent folder value.
        /// </summary>
        public Folder ParentFolder
        {
            get
            {
                return this.parentFolder;
            }
            internal set
            {
                this.parentFolder = value;
            }
        }
    }
}
