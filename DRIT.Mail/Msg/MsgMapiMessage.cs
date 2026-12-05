namespace DRIT.Mail.Msg
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    /// <summary>
    /// Provides msg mapi message functionality.
    /// </summary>
    public class MsgMapiMessage : MapiMessage, IDisposable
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
        /// <param name="stream">The stream used to read or write the data.</param>
        public static MsgMapiMessage Create(Stream stream)
        {
            var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Create(stream);
            var msgCompoundDocument = new MsgFile(compoundFile, System.Text.Encoding.Unicode);
            var msgMessage = new MsgMapiMessage(msgCompoundDocument);
            return msgMessage;
        }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        /// <param name="fileFullName">The file full name used by the operation.</param>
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
        /// <param name="stream">The stream used to read or write the data.</param>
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
        /// Adds the attachment from.
        /// </summary>
        /// <param name="source">The source of the data.</param>
        protected override void AddAttachmentFrom(MapiAttachment source)
        {
            this._msgFile.MsgAttachmentList.Add(source);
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
