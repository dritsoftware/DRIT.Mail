namespace DRIT.Mail.Search
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    /// <summary>
    /// Provides mail searcher functionality.
    /// </summary>
    public static class MailSearcher
    {
        /// <summary>
        /// Processes the search data.
        /// </summary>
        /// <param name="pst">Specifies the pst value.</param>
        /// <param name="criteria">Specifies the criteria value.</param>
        public static IEnumerable<IMailMessage> Search(PstFile pst, MailSearchCriteria criteria)
        {
            if (pst == null) throw new ArgumentNullException(nameof(pst));
            if (criteria == null) throw new ArgumentNullException(nameof(criteria));

            foreach (var folder in pst.Folders.GetAllFoldersFlatDepthFirst())
            {
                foreach (var message in folder.GetMapiMessages())
                {
                    if (criteria.Matches(message))
                    {
                        yield return new PstMailMessageAdapter(message);
                    }
                }
            }
        }

        /// <summary>
        /// Processes the search data.
        /// </summary>
        /// <param name="msgFile">The msg file used by the operation.</param>
        /// <param name="criteria">Specifies the criteria value.</param>
        public static IEnumerable<IMailMessage> Search(string msgFile, MailSearchCriteria criteria)
        {
            if (msgFile == null) throw new ArgumentNullException(nameof(msgFile));
            if (criteria == null) throw new ArgumentNullException(nameof(criteria));

            // The file is read into memory and closed; the message that is returned does not depend on a stream that
            // this iterator disposes (a result that was kept after the enumeration could not read its body).
            var message = MsgMapiMessage.Load(msgFile);
            if (criteria.Matches(message))
            {
                yield return new MsgMailMessageAdapter(message);
            }
            else
            {
                message.Dispose();
            }
        }

        /// <summary>
        /// Processes the search data.
        /// </summary>
        /// <param name="msgFiles">The msg files used by the operation.</param>
        /// <param name="criteria">Specifies the criteria value.</param>
        public static IEnumerable<IMailMessage> Search(IEnumerable<string> msgFiles, MailSearchCriteria criteria)
        {
            if (msgFiles == null) throw new ArgumentNullException(nameof(msgFiles));
            if (criteria == null) throw new ArgumentNullException(nameof(criteria));

            foreach (var file in msgFiles)
            {
                var message = MsgMapiMessage.Load(file);
                if (criteria.Matches(message))
                {
                    yield return new MsgMailMessageAdapter(message);
                }
                else
                {
                    message.Dispose();
                }
            }
        }

        private sealed class PstMailMessageAdapter : IMailMessage
        {
            private readonly PstMapiMessage message;

            public PstMailMessageAdapter(PstMapiMessage message)
            {
                this.message = message;
            }

            public MapiMessage MapiMessage => this.message;
            public MailMessageFormat SourceFormat => MailMessageFormat.Pst;

            public void Dispose()
            {
                // the message belongs to the PST file, which the caller disposes
            }

            public void Save(string fileName, MailMessageFormat format)
            {
                MailMessageSaver.Save(this.message, fileName, format);
            }

            public void Save(Stream stream, MailMessageFormat format)
            {
                MailMessageSaver.Save(this.message, stream, format);
            }
        }

        private sealed class MsgMailMessageAdapter : IMailMessage
        {
            private readonly MsgMapiMessage message;

            public MsgMailMessageAdapter(MsgMapiMessage message)
            {
                this.message = message;
            }

            public MapiMessage MapiMessage => this.message;
            public MailMessageFormat SourceFormat => MailMessageFormat.Msg;

            public void Dispose()
            {
                this.message.Dispose();
            }

            public void Save(string fileName, MailMessageFormat format)
            {
                MailMessageSaver.Save(this.message, fileName, format);
            }

            public void Save(Stream stream, MailMessageFormat format)
            {
                MailMessageSaver.Save(this.message, stream, format);
            }
        }
    }
}
