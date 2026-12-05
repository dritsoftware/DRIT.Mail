using System.IO;
using DRIT.Mail.Msg.Office.Compound;

namespace DRIT.Mail.Msg
{
    /// <summary>
    /// Provides top level property stream functionality.
    /// </summary>
    internal class TopLevelPropertyStream : CachedPropertyStream
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TopLevelPropertyStream"/> class.
        /// </summary>
        public TopLevelPropertyStream()
        {
            this.HeaderSize = TopLevelPropertyStreamHeader.Size;
            this.CreateHeader();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TopLevelPropertyStream"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public TopLevelPropertyStream(ICompoundStream stream) : base(stream)
        {
            this.HeaderSize = TopLevelPropertyStreamHeader.Size;
        }

        private void CreateHeader()
        {
            this.Header = new TopLevelPropertyStreamHeader();
            this.Header.Reserved1 = 0;
            this.Header.NextAttachmentID = 0;
            this.Header.NextRecipientID = 0;
            this.Header.AttachmentCount = 0;
            this.Header.RecipientCount = 0;
            this.Header.Reserved2 = 0;
        }
        /// <summary>
        /// Gets or sets the header value.
        /// </summary>
        public TopLevelPropertyStreamHeader Header { get; set; }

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
