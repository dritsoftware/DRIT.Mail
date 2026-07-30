namespace DRIT.Mail.Msg
{
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    /// Represents the MsgMapiMessage class.
    /// </summary>
    public class MsgMapiMessage : MapiMessage
    {
        private MsgFile _msgFile;

        //private MsgMessage(IMapiPropertyReader mapiPropertyReader)
        //    : base(mapiPropertyReader)
        //{
        //}

        internal MsgMapiMessage(MsgFile msgFile)
            : base(msgFile.RootEntry, msgFile.RootEntry)
        {
            this._msgFile = msgFile;
        }

        /// <summary>
        /// Creates a new instance.
        /// </summary>
        public static MsgMapiMessage Create(Stream stream)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Create(stream);
            var msgCompoundDocument = new MsgFile(compoundFile);
            var msgMessage = new MsgMapiMessage(msgCompoundDocument);
            return msgMessage;
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        public static MsgMapiMessage Load(string fileFullName)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(fileFullName);
            var msgCompoundDocument = new MsgFile(compoundFile);
            var msgMessage = new MsgMapiMessage(msgCompoundDocument);
            return msgMessage;
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        public static MsgMapiMessage Load(Stream stream)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(stream);
            var msgCompoundDocument = new MsgFile(compoundFile);
            var msgMessage = new MsgMapiMessage(msgCompoundDocument);
            return msgMessage;
        }

        internal static MsgMapiMessage Load(ICompoundFile compoundFile)
        {
            var msgCompoundDocument = new MsgFile(compoundFile);
            var msgMessage = new MsgMapiMessage(msgCompoundDocument);
            return msgMessage;
        }

        /// <summary>
        /// The Encoding method.
        /// </summary>
        public Encoding Encoding
        {
            get
            {
                return this._msgFile.Encoding;
            }
        }

        /// <summary>
        /// The Attachments method.
        /// </summary>
        public override IList<MapiAttachment> Attachments
        {
            get
            {
                return this._msgFile.Attachments;
            }
        }

        /// <summary>
        /// The EmbeddedMessages method.
        /// </summary>
        public IList<MsgMapiMessage> EmbeddedMessages
        {
            get
            {
                return this._msgFile.EmbeddedMessages;
            }
        }

        /// <summary>
        /// The Recipients method.
        /// </summary>
        public override IList<IMapiRecipient> Recipients
        {
            get
            {
                return this._msgFile.Recipients;
            }
        }

        internal MsgFile MsgFile
        {
            get
            {
                return this._msgFile;
            }
        }

        /// <summary>
        /// Saves the data to the specified destination.
        /// </summary>
        public void Save()
        {
            this._msgFile.Save();
        }

        /// <summary>
        /// The AddAttachmentFrom method.
        /// </summary>
        protected override void AddAttachmentFrom(MapiAttachment source)
        {
            this._msgFile.MsgAttachmentList.Add(source);
        }
    }
}
