using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.API
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.MessagingLayer;

    /// <summary>
    ///     PST file-specific implementation of <see cref="IAttachmentList"/>.
    /// </summary>
    public class PstAttachmentList : IAttachmentList
    {
        private PstMapiEmailMessage _pstMapiEmailMessage;

        /// <summary>
        ///     Wraps the attachment list of the given PST email message.
        /// </summary>
        /// <param name="pstMapiEmailMessage">The underlying PST MAPI email message.</param>
        public PstAttachmentList(PstMapiEmailMessage pstMapiEmailMessage)
        {
            if (pstMapiEmailMessage == null)
            {
                throw new ArgumentNullException(nameof(pstMapiEmailMessage));
            }
            this._pstMapiEmailMessage = pstMapiEmailMessage;
        }

        /// <summary>
        ///     Adds a file from disk as an attachment to the message.
        /// </summary>
        /// <param name="fileFullName">The full path of the file to attach.</param>
        public void AddFromFile(string fileFullName)
        {
            var mapiAttachment = new MapiAttachment();
            var attachment = new Attachment(mapiAttachment);
            attachment.FromFile(fileFullName);
            this._pstMapiEmailMessage.Attachments.Add(mapiAttachment);
        }

        /// <summary>
        ///     Creates a new, empty <see cref="Attachment"/> and adds it to the collection.
        /// </summary>
        /// <returns>The newly created <see cref="Attachment"/> instance.</returns>
        public Attachment Create()
        {
            var mapiAttachment = new MapiAttachment();
            var pstNodeAttachmentList = this._pstMapiEmailMessage.Attachments as PstNodeAttachmentList;
            MapiAttachment created;
            if (pstNodeAttachmentList != null)
            {
                created = pstNodeAttachmentList.AddAndReturn(mapiAttachment);
            }
            else
            {
                this._pstMapiEmailMessage.Attachments.Add(mapiAttachment);
                int lastIndex = this._pstMapiEmailMessage.Attachments.Count - 1;
                created = this._pstMapiEmailMessage.Attachments[lastIndex];
            }
            return new Attachment(created);
        }

        /// <summary>
        ///     Retrieves an attachment by its long file name.
        /// </summary>
        /// <param name="longFileName">The long file name to search for.</param>
        /// <returns>The matching <see cref="Attachment"/>, or <see langword="null"/> if not found.</returns>
        public Attachment GetByLongFileName(string longFileName)
        {
            foreach (MapiAttachment mapiAttachment in this._pstMapiEmailMessage.Attachments)
            {
                if (mapiAttachment.AttachLongFilename == longFileName)
                {
                    return new Attachment(mapiAttachment);
                }
            }
            return null;
        }

        /// <summary>
        ///     Retrieves an attachment by its ordinal number.
        /// </summary>
        /// <param name="number">The zero-based attachment number.</param>
        /// <returns>The matching <see cref="Attachment"/>, or <see langword="null"/> if not found.</returns>
        public Attachment GetByNumber(int number)
        {
            foreach (MapiAttachment mapiAttachment in this._pstMapiEmailMessage.Attachments)
            {
                if (mapiAttachment.AttachNumber.HasValue && mapiAttachment.AttachNumber.Value == number)
                {
                    return new Attachment(mapiAttachment);
                }
            }
            return null;
        }
    }
}