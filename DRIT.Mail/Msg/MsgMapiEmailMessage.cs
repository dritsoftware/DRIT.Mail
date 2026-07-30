namespace DRIT.Mail.Msg
{
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    /// Represents the MsgMapiEmailMessage class.
    /// </summary>
    public class MsgMapiEmailMessage : MapiEmailMessage
    {
        private MsgFile _msgFile;

        
 
        internal MsgMapiEmailMessage(MsgFile msgFile)
            : base(msgFile.RootEntry, msgFile.RootEntry)
        {
            this._msgFile = msgFile;
            
        }

        /// <summary>
        /// Creates a new instance.
        /// </summary>
        public static MsgMapiEmailMessage Create(Stream stream)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Create(stream);
            var msgCompoundDocument = new MsgFile(compoundFile, System.Text.Encoding.Unicode);
            var msgMessage = new MsgMapiEmailMessage(msgCompoundDocument);
            return msgMessage;
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        public static MsgMapiEmailMessage Load(string fileFullName)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Create(fileFullName);
            return Load(compoundFile);
        }

        internal static MsgMapiEmailMessage Load(ICompoundFile compoundFile)
        {
            var msgCompoundDocument = new MsgFile(compoundFile);
            var msgMessage = new MsgMapiEmailMessage(msgCompoundDocument);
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
                return this.MsgFile;
            }
        }

        /// <summary>
        /// Saves the data to the specified destination.
        /// </summary>
        public void Save()
        {
            this._msgFile.Save();
        }
    }
}
