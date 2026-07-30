using System.IO;
using DRIT.Mail.Msg.Office.Compound;

namespace DRIT.Mail.Msg
{
    /// <summary>
    /// Represents the AttachmentAndRecipientPropertyStream class.
    /// </summary>
    internal class AttachmentAndRecipientPropertyStream : CachedPropertyStream
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AttachmentAndRecipientPropertyStream"/> class.
        /// </summary>
        public AttachmentAndRecipientPropertyStream()
        {
            this.HeaderSize = AttachmentAndRecipientPropertyStreamHeader.Size;
            this.CreateHeader();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AttachmentAndRecipientPropertyStream"/> class.
        /// </summary>
        public AttachmentAndRecipientPropertyStream(ICompoundStream stream)
            : base(stream)
        {
            this.HeaderSize = AttachmentAndRecipientPropertyStreamHeader.Size;
        }

        /// <summary>
        /// Gets or sets the Header.
        /// </summary>
        public AttachmentAndRecipientPropertyStreamHeader Header { get; set; }

        private void CreateHeader()
        {
            this.Header = new AttachmentAndRecipientPropertyStreamHeader();
            this.Header.Reserved = 0;
        }

        /// <summary>
        /// The ReadHeader method.
        /// </summary>
        protected override void ReadHeader(Stream stream)
        {
            this.Header.Read(stream);
        }

        /// <summary>
        /// The WriteHeader method.
        /// </summary>
        protected override void WriteHeader(Stream stream)
        {
            this.Header.Write(stream);
        }
    }
}
