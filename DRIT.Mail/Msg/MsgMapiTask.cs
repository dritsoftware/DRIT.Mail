namespace DRIT.Mail.Msg
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    /// Provides msg mapi task functionality.
    /// </summary>
    public class MsgMapiTask : MapiTask, IDisposable
    {
        private MsgFile MsgFile;

        /// <summary>
        /// Initializes a new instance of the <see cref="MsgMapiTask"/> class.
        /// </summary>
        /// <param name="msgFile">The msg file used by the operation.</param>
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
        /// <param name="fileFullName">The file full name used by the operation.</param>
        public static MsgMapiTask Load(string fileFullName)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(fileFullName);
            return Load(compoundFile);
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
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
        /// <param name="stream">The stream used to read or write the data.</param>
        public static MsgMapiTask Create(Stream stream)
        {
            return Create(stream, Encoding.Unicode);
        }

        /// <summary>
        /// Creates a new instance.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="encoding">The encoding to use.</param>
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
