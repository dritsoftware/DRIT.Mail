using System.IO;
using DRIT.Mail.Msg.Office.Compound;

namespace DRIT.Mail.Msg
{
    /// <summary>
    /// Provides embedded message property stream functionality.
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
        /// <param name="stream">The stream used to read or write the data.</param>
        public EmbeddedMessagePropertyStream(ICompoundStream stream)
            : base(stream)
        {
            this.HeaderSize = EmbeddedMessagePropertyStreamHeader.Size;
        }

        /// <summary>
        /// Gets or sets the header value.
        /// </summary>
        public EmbeddedMessagePropertyStreamHeader Header { get; set; }

        private void CreateHeader()
        {
            this.Header = new EmbeddedMessagePropertyStreamHeader();
            this.Header.Reserved = 0;
            this.Header.NextAttachmentID = 0;
            this.Header.NextRecipientID = 0;
            this.Header.AttachmentCount = 0;
            this.Header.RecipientCount = 0;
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
