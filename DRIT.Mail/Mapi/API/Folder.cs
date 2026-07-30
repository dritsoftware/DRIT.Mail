namespace DRIT.Mail.Mapi.API
{
    using System.Collections.Generic;

    using DRIT.Mail.Mapi;

    /// <summary>
    /// Represents the Folder class.
    /// </summary>
    public class Folder
    {
        private MapiFolder _mapiFolder;

        /// <summary>
        /// Initializes a new instance of the <see cref="Folder"/> class.
        /// </summary>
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
        /// The AssociateContentCount method.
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
        /// The Comment method.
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
        /// The Hidden method.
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
        /// The Class method.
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
        /// The ContainerClass method.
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
        /// The ContentCount method.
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
        /// The ContentUnreadCount method.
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
        /// The DeletedCountTotal method.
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
        /// The DisplayName method.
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
        /// The FolderId method.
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
        /// The HasSubfolders method.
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
        /// The Type method.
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
        /// The AddSubFolder method.
        /// </summary>
        public virtual void AddSubFolder(Folder folder)
        {
            this._subFolders.Add(folder);
            this.HasSubfolders = true;
            folder.ParentFolder = this;
        }

        /// <summary>
        /// The ParentFolder method.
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
