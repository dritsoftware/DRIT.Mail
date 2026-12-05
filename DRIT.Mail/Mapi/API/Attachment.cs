namespace DRIT.Mail.Mapi.API
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi;

    /// <summary>
    /// Provides attachment functionality.
    /// </summary>
    public class Attachment
    {
        private MapiAttachment mapiAttachment;

        internal static byte[] TNEFTag = new byte[] { 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x14, 0x03, 0x0A, 0x01 };

        internal static byte[] StorageTag = new byte[] { 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x14, 0x03, 0x0A, 0x03, 0x02, 0x01 };

        internal static byte[] MIMETag = new byte[] { 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x14, 0x03, 0x0A, 0x04 };

        /// <summary>
        /// Initializes a new instance of the <see cref="Attachment"/> class.
        /// </summary>
        /// <param name="mapiAttachment">The mapi attachment used by the operation.</param>
        public Attachment(MapiAttachment mapiAttachment)
        {
            this.mapiAttachment = mapiAttachment;
        }

        
        /// <summary>
        ///     Gets or sets the size in bytes of the attachment object.
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.5 PidTagAttachSize Property
        /// </remarks>
        public int? Size
        {
            get
            {
                return this.mapiAttachment.AttachSize;
            }

            set
            {
                this.mapiAttachment.AttachSize = value;
            }
        }

        /// <summary>
        ///     Gets or sets a number that identifies the Attachment object within its Message object.
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.6 PidTagAttachNumber Property
        /// </remarks>
        public int? Number
        {
            get
            {
                return this.mapiAttachment.AttachNumber;
            }

            set
            {
                this.mapiAttachment.AttachNumber = value;
            }
        }

        /// <summary>
        ///     Gets or sets the contents of the file to be attached..
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.7 PidTagAttachDataBinary Property
        /// </remarks>
        public byte[] DataBinary
        {
            get
            {
                return this.mapiAttachment.AttachDataBinary;
            }

            set
            {
                this.mapiAttachment.AttachDataBinary = value;
            }
        }

        /// <summary>
        /// Gets or sets the method value.
        /// </summary>
        public AttachMethodValue? Method
        {
            get
            {
                var value = this.mapiAttachment.AttachMethod;
                if (!value.HasValue)
                {
                    return null;
                }

                return (AttachMethodValue)value.Value;
            }

            set
            {
                if (!value.HasValue)
                {
                    this.mapiAttachment.AttachMethod = null;
                    return;
                }
                this.mapiAttachment.AttachMethod = (int)value;
            }
        }

        /// <summary>
        /// Gets or sets the long filename value.
        /// </summary>
        public string LongFilename
        {
            get
            {
                return this.mapiAttachment.AttachLongFilename;
            }

            set
            {
                this.mapiAttachment.AttachLongFilename = value;
            }
        }

        /// <summary>
        /// Gets or sets the filename value.
        /// </summary>
        public string Filename
        {
            get
            {
                return this.mapiAttachment.AttachFilename;
            }

            set
            {
                this.mapiAttachment.AttachFilename = value;
            }
        }

        /// <summary>
        /// Gets or sets the extension value.
        /// </summary>
        public string Extension
        {
            get
            {
                return this.mapiAttachment.AttachExtension;
            }

            set
            {
                this.mapiAttachment.AttachExtension = value;
            }
        }

        /// <summary>
        /// Gets or sets the flags value.
        /// </summary>
        public AttachFlagValues? Flags
        {
            get
            {
                var value = this.mapiAttachment.AttachFlags;
                if (!value.HasValue)
                {
                    return null;
                }

                return (AttachFlagValues)value.Value;
            }

            set
            {
                if (!value.HasValue)
                {
                    this.mapiAttachment.AttachFlags = null;
                    return;
                }
                this.mapiAttachment.AttachFlags = (int)value;
            }
        }

        /// <summary>
        /// Sets the tneftag.
        /// </summary>
        public void SetTNEFTag()
        {
            this.mapiAttachment.AttachTag = TNEFTag;
        }

        /// <summary>
        /// Sets the storage tag.
        /// </summary>
        public void SetStorageTag()
        {
            this.mapiAttachment.AttachTag = StorageTag;
        }

        /// <summary>
        /// Sets the mimetag.
        /// </summary>
        public void SetMIMETag()
        {
            this.mapiAttachment.AttachTag = MIMETag;
        }

        /// <summary>
        /// Processes the from file data.
        /// </summary>
        /// <param name="fileFullName">The file full name used by the operation.</param>
        public void FromFile(string fileFullName)
        {
            var fileInfo = new FileInfo(fileFullName);
            this.DataBinary = File.ReadAllBytes(fileFullName);
            this.LongFilename = Path.GetFileName(fileFullName);
            //TODO 8.3
            this.Filename = this.LongFilename;
            this.Extension = Path.GetExtension(fileFullName);
            this.Size = Convert.ToInt32(fileInfo.Length);
            this.Number = this.Size;
        }

        /// <summary>
        /// Saves the data to the specified destination.
        /// </summary>
        /// <param name="path">The file or path to process.</param>
        public void Save(string path)
        {
            File.WriteAllBytes(Path.Combine(path, this.LongFilename), this.DataBinary);
        }
    }
}
