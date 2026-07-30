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
    /// Represents the MailSearcher class.
    /// </summary>
    public static class MailSearcher
    {
        /// <summary>
        /// The Search method.
        /// </summary>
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
        /// The Search method.
        /// </summary>
        public static IEnumerable<IMailMessage> Search(string msgFile, MailSearchCriteria criteria)
        {
            if (msgFile == null) throw new ArgumentNullException(nameof(msgFile));
            if (criteria == null) throw new ArgumentNullException(nameof(criteria));

            byte[] fileData;
            using (var fileStream = File.OpenRead(msgFile))
            using (var memoryStream = new MemoryStream())
            {
                fileStream.CopyTo(memoryStream);
                fileData = memoryStream.ToArray();
            }

            using (var stream = new MemoryStream(fileData))
            {
                var message = MsgMapiMessage.Load(stream);
                if (criteria.Matches(message))
                {
                    yield return new MsgMailMessageAdapter(message);
                }
            }
        }

        /// <summary>
        /// The Search method.
        /// </summary>
        public static IEnumerable<IMailMessage> Search(IEnumerable<string> msgFiles, MailSearchCriteria criteria)
        {
            if (msgFiles == null) throw new ArgumentNullException(nameof(msgFiles));
            if (criteria == null) throw new ArgumentNullException(nameof(criteria));

            foreach (var file in msgFiles)
            {
                byte[] fileData;
                using (var fileStream = File.OpenRead(file))
                using (var memoryStream = new MemoryStream())
                {
                    fileStream.CopyTo(memoryStream);
                    fileData = memoryStream.ToArray();
                }

                using (var stream = new MemoryStream(fileData))
                {
                    var message = MsgMapiMessage.Load(stream);
                    if (criteria.Matches(message))
                    {
                        yield return new MsgMailMessageAdapter(message);
                    }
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

            public void Save(string fileName, MailMessageFormat format)
            {
                if (fileName == null) throw new ArgumentNullException(nameof(fileName));
                using var stream = File.Create(fileName);
                this.Save(stream, format);
            }

            public void Save(Stream stream, MailMessageFormat format)
            {
                switch (format)
                {
                    case MailMessageFormat.Msg:
                        Conversion.MailMessageConverter.PstMessageToMsg(this.message, stream);
                        break;
                    case MailMessageFormat.Eml:
                        Conversion.MailMessageConverter.MapiMessageToEml(this.message, stream);
                        break;
                    default:
                        throw new NotSupportedException($"Saving to format '{format}' is not supported.");
                }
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

            public void Save(string fileName, MailMessageFormat format)
            {
                if (fileName == null) throw new ArgumentNullException(nameof(fileName));
                using var stream = File.Create(fileName);
                this.Save(stream, format);
            }

            public void Save(Stream stream, MailMessageFormat format)
            {
                switch (format)
                {
                    case MailMessageFormat.Msg:
                        this.message.Save();
                        break;
                    case MailMessageFormat.Eml:
                        Conversion.MailMessageConverter.MapiMessageToEml(this.message, stream);
                        break;
                    default:
                        throw new NotSupportedException($"Saving to format '{format}' is not supported.");
                }
            }
        }
    }
}
