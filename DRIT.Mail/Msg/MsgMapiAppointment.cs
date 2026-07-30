namespace DRIT.Mail.Msg
{
    using System.IO;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    /// Represents the MsgMapiAppointment class.
    /// </summary>
    public class MsgMapiAppointment : MapiAppointment
    {
        private MsgFile MsgFile;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgMapiAppointment"/> class.
        /// </summary>
        public MsgMapiAppointment(MsgFile msgFile)
            : base(msgFile.RootEntry, msgFile.RootEntry)
        {
            this.MsgFile = msgFile;
        }

        private MsgMapiAppointment(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        public static MsgMapiAppointment Load(string fileFullName)
        {
            var compoundDocument = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(fileFullName);
            return Load(compoundDocument);
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        public static MsgMapiAppointment Load(Stream stream)
        {
            var compoundDocument = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(stream);
            return Load(compoundDocument);
        }

        internal static MsgMapiAppointment Load(ICompoundFile compoundFile)
        {
            var msgFile = new MsgFile(compoundFile);
            var msgMessage = new MsgMapiAppointment(msgFile);
            return msgMessage;
        }

        /// <summary>
        /// Creates a new instance.
        /// </summary>
        public static MsgMapiAppointment Create(Stream stream)
        {
            var compoundDocument = MsgCompoundFileFactory.CreateCompoundFileFactory().Create(stream);
            var msgCompoundDocument = new MsgFile(compoundDocument);
            var msgContact = new MsgMapiAppointment(msgCompoundDocument);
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
