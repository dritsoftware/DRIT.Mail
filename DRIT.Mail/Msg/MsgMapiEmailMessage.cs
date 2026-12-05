namespace DRIT.Mail.Msg
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    /// Provides msg mapi email message functionality.
    /// </summary>
    public class MsgMapiEmailMessage : MapiEmailMessage, IDisposable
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
        /// <param name="stream">The stream used to read or write the data.</param>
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
        /// <param name="fileFullName">The file full name used by the operation.</param>
        public static MsgMapiEmailMessage Load(string fileFullName)
        {
            // Load, not Create: Create makes the file new and empties it.
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(fileFullName);
            return Load(compoundFile);
        }

        /// <summary>
        ///     Loads a message from a stream.
        /// </summary>
        /// <param name="stream">The stream with the MSG file.</param>
        public static MsgMapiEmailMessage Load(Stream stream)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(stream);
            return Load(compoundFile);
        }

        internal static MsgMapiEmailMessage Load(ICompoundFile compoundFile)
        {
            var msgCompoundDocument = new MsgFile(compoundFile);
            var msgMessage = new MsgMapiEmailMessage(msgCompoundDocument);
            return msgMessage;
        }

        /// <summary>
        /// Gets or sets the encoding value.
        /// </summary>
        public Encoding Encoding
        {
            get
            {
                return this._msgFile.Encoding;
            }
        }

        /// <summary>
        /// Gets or sets the attachments value.
        /// </summary>
        public override IList<MapiAttachment> Attachments
        {
            get
            {
                return this._msgFile.Attachments;
            }
        }

        /// <summary>
        /// Gets or sets the embedded messages value.
        /// </summary>
        public IList<MsgMapiMessage> EmbeddedMessages
        {
            get
            {
                return this._msgFile.EmbeddedMessages;
            }
        }

        /// <summary>
        /// Gets or sets the recipients value.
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
        ///     Closes the file that the message was loaded from or created in. A message that is an embedded message of another one
        ///     has no file of its own: the file stays open until the message that has it is closed.
        /// </summary>
        public void Dispose()
        {
            this._msgFile.Dispose();
        }
    }
}
