using System.IO;
using DRIT.Mail.Msg.Office.Compound;

namespace DRIT.Mail.Msg
{
    /// <summary>
    /// Represents the EmbeddedMessagePropertyStream class.
    /// </summary>
    internal class EmbeddedMessagePropertyStream : CachedPropertyStream
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EmbeddedMessagePropertyStream"/> class.
        /// </summary>
        public EmbeddedMessagePropertyStream()
        {
            this.HeaderSize = EmbeddedMessagePropertyStreamHeader.Size;
            this.CreateHeader();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmbeddedMessagePropertyStream"/> class.
        /// </summary>
        public EmbeddedMessagePropertyStream(ICompoundStream stream)
            : base(stream)
        {
            this.HeaderSize = EmbeddedMessagePropertyStreamHeader.Size;
        }

        /// <summary>
        /// Gets or sets the Header.
        /// </summary>
        public EmbeddedMessagePropertyStreamHeader Header { get; set; }

        private void CreateHeader()
        {
            this.Header = new EmbeddedMessagePropertyStreamHeader();
            this.Header.Reserved = 0;
            this.Header.NextAttachmentID = 1;
            this.Header.NextRecipientID = 1;
            this.Header.AttachmentCount = 0;
            this.Header.RecipientCount = 0;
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
