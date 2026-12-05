using System.IO;
using DRIT.Mail.Msg.Office.Compound;

namespace DRIT.Mail.Msg
{
    /// <summary>
    /// Provides attachment and recipient property stream functionality.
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
        /// <param name="stream">The stream used to read or write the data.</param>
        public AttachmentAndRecipientPropertyStream(ICompoundStream stream)
            : base(stream)
        {
            this.HeaderSize = AttachmentAndRecipientPropertyStreamHeader.Size;
        }

        /// <summary>
        /// Gets or sets the header value.
        /// </summary>
        public AttachmentAndRecipientPropertyStreamHeader Header { get; set; }

        private void CreateHeader()
        {
            this.Header = new AttachmentAndRecipientPropertyStreamHeader();
            this.Header.Reserved = 0;
        }

        /// <summary>
        /// Reads the header.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        protected override void ReadHeader(Stream stream)
        {
            this.Header.Read(stream);
        }

        /// <summary>
        /// Writes the header.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        protected override void WriteHeader(Stream stream)
        {
            this.Header.Write(stream);
        }
    }
}
