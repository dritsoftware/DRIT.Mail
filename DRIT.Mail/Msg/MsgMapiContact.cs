namespace DRIT.Mail.Msg
{
    using System.IO;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    /// Represents the MsgMapiContact class.
    /// </summary>
    public class MsgMapiContact : MapiContact
    {
        private MsgFile MsgFile;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgMapiContact"/> class.
        /// </summary>
        public MsgMapiContact(MsgFile msgFile)
            : base(msgFile.RootEntry, msgFile.RootEntry)
        {
            this.MsgFile = msgFile;
        }

        private MsgMapiContact(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        public static MsgMapiContact Load(string fileFullName)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(fileFullName);
            return Load(compoundFile);
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        public static MsgMapiContact Load(Stream stream)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(stream);
            return Load(compoundFile);
        }

        internal static MsgMapiContact Load(ICompoundFile compoundFile)
        {
            var msgFile = new MsgFile(compoundFile);
            var msgMessage = new MsgMapiContact(msgFile);
            return msgMessage;
        }

        /// <summary>
        /// Creates a new instance.
        /// </summary>
        public static MsgMapiContact Create(Stream stream)
        {
            return Create(stream, Encoding.Unicode);
        }

        /// <summary>
        /// Creates a new instance.
        /// </summary>
        public static MsgMapiContact Create(Stream stream, Encoding encoding)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Create(stream);
            var msgCompoundDocument = new MsgFile(compoundFile,encoding);
            
            var msgContact = new MsgMapiContact(msgCompoundDocument);
            return msgContact;
        }

        /// <summary>
        /// Saves the data to the specified destination.
        /// </summary>
        public void Save()
        {
            this.MsgFile.Save();
        }
    }
}
