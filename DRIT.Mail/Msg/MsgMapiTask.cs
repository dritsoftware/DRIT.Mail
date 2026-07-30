namespace DRIT.Mail.Msg
{
    using System.IO;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    /// Represents the MsgMapiTask class.
    /// </summary>
    public class MsgMapiTask : MapiTask
    {
        private MsgFile MsgFile;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgMapiTask"/> class.
        /// </summary>
        public MsgMapiTask(MsgFile msgFile)
            : base(msgFile.RootEntry, msgFile.RootEntry)
        {
            this.MsgFile = msgFile;
        }

        private MsgMapiTask(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        public static MsgMapiTask Load(string fileFullName)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(fileFullName);
            return Load(compoundFile);
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        public static MsgMapiTask Load(Stream stream)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(stream);
            return Load(compoundFile);
        }

        internal static MsgMapiTask Load(ICompoundFile compoundFile)
        {
            var msgFile = new MsgFile(compoundFile);
            var msgMessage = new MsgMapiTask(msgFile);
            return msgMessage;
        }

        /// <summary>
        /// Creates a new instance.
        /// </summary>
        public static MsgMapiTask Create(Stream stream)
        {
            return Create(stream, Encoding.Unicode);
        }

        /// <summary>
        /// Creates a new instance.
        /// </summary>
        public static MsgMapiTask Create(Stream stream, Encoding encoding)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Create(stream);
            var msgCompoundDocument = new MsgFile(compoundFile, encoding);

            var msgContact = new MsgMapiTask(msgCompoundDocument);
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
