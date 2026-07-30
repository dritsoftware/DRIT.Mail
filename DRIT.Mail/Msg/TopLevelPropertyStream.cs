using System.IO;
using DRIT.Mail.Msg.Office.Compound;

namespace DRIT.Mail.Msg
{
    /// <summary>
    /// Represents the TopLevelPropertyStream class.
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
        public TopLevelPropertyStream(ICompoundStream stream) : base(stream)
        {
            this.HeaderSize = TopLevelPropertyStreamHeader.Size;
        }

        private void CreateHeader()
        {
            this.Header = new TopLevelPropertyStreamHeader();
            this.Header.Reserved1 = 0;
            this.Header.NextAttachmentID = 1;
            this.Header.NextRecipientID = 1;
            this.Header.AttachmentCount = 0;
            this.Header.RecipientCount = 0;
            this.Header.Reserved2 = 0;
        }
        /// <summary>
        /// Gets or sets the Header.
        /// </summary>
        public TopLevelPropertyStreamHeader Header { get; set; }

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
