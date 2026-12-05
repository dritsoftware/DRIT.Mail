namespace DRIT.Mail.Msg
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    /// Provides msg mapi appointment functionality.
    /// </summary>
    public class MsgMapiAppointment : MapiAppointment, IDisposable
    {
        private MsgFile MsgFile;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgMapiAppointment"/> class.
        /// </summary>
        /// <param name="msgFile">The msg file used by the operation.</param>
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
        /// <param name="fileFullName">The file full name used by the operation.</param>
        public static MsgMapiAppointment Load(string fileFullName)
        {
            var compoundDocument = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(fileFullName);
            return Load(compoundDocument);
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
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
        /// <param name="stream">The stream used to read or write the data.</param>
        public static MsgMapiAppointment Create(Stream stream)
        {
            var compoundDocument = MsgCompoundFileFactory.CreateCompoundFileFactory().Create(stream);
            var msgCompoundDocument = new MsgFile(compoundDocument, System.Text.Encoding.Unicode);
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

        /// <summary>
        ///     Closes the file that the message was loaded from or created in. A message that is an embedded message of another one
        ///     has no file of its own: the file stays open until the message that has it is closed.
        /// </summary>
        public void Dispose()
        {
            this.MsgFile.Dispose();
        }
    }
}
