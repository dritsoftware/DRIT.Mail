namespace DRIT.Mail.Validation
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Pst.Validation;

    /// <summary>
    /// Provides validation results functionality.
    /// </summary>
    public class ValidationResults
    {
        private readonly List<string> items = new List<string>();

        /// <summary>
        /// Gets a value indicating whether this object is valid.
        /// </summary>
        public bool IsValid => this.items.Count == 0;

        /// <summary>
        /// Gets or sets the items value.
        /// </summary>
        public IReadOnlyList<string> Items => this.items;

        /// <summary>
        /// Adds the specified item.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public void Add(string message)
        {
            if (message != null)
            {
                this.items.Add(message);
            }
        }

        /// <summary>
        /// Adds the range.
        /// </summary>
        /// <param name="messages">Specifies the messages value.</param>
        public void AddRange(IEnumerable<string> messages)
        {
            if (messages != null)
            {
                foreach (var m in messages)
                {
                    this.Add(m);
                }
            }
        }
    }

    /// <summary>
    /// Validates PST and MSG files. A validation changes nothing: a file that does not exist is not created, a file is
    /// opened for reading only, and a stream that was passed in is left open.
    /// </summary>
    public static class MailValidator
    {
        private const int MaxEmbeddedDepth = 16;

        /// <summary>
        /// Validates a PST file.
        /// </summary>
        /// <param name="fileName">The path of the PST file.</param>
        /// <returns>The problems that were found (an empty result for a valid file).</returns>
        /// <remarks>
        /// The file is opened for reading only, so a read-only file can be validated. A missing or empty file is reported
        /// as a problem and is not created or overwritten.
        /// </remarks>
        public static ValidationResults ValidatePst(string fileName)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));
            var results = new ValidationResults();
            try
            {
                using (var pst = PstFile.OpenRead(fileName))
                {
                    var validator = new PstValidator(pst);
                    validator.Validate();
                    results.AddRange(validator.Results.Items);
                }
            }
            catch (Exception ex)
            {
                results.Add("PST validation failed: " + ex.Message);
            }

            return results;
        }

        /// <summary>
        /// Validates a PST in a stream.
        /// </summary>
        /// <param name="stream">The stream that contains the PST; it is left open and its content is not changed.</param>
        /// <returns>The problems that were found (an empty result for a valid file).</returns>
        public static ValidationResults ValidatePst(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            var results = new ValidationResults();
            long position = stream.CanSeek ? stream.Position : 0;
            try
            {
                if (stream.CanSeek && stream.Length == 0)
                {
                    // the PstFile constructor would create a new PST in an empty stream
                    throw new InvalidDataException("The stream is empty, so it does not contain a PST file.");
                }

                // a read-only view that does not close the stream of the caller
                using (var pst = new PstFile(new ReadOnlyViewStream(stream)))
                {
                    var validator = new PstValidator(pst);
                    validator.Validate();
                    results.AddRange(validator.Results.Items);
                }
            }
            catch (Exception ex)
            {
                results.Add("PST validation failed: " + ex.Message);
            }
            finally
            {
                if (stream.CanSeek)
                {
                    stream.Position = position;
                }
            }

            return results;
        }

        /// <summary>
        /// Validates an MSG file: it has to load, and its message class, text, recipients and attachments (also the
        /// attached messages) have to be readable.
        /// </summary>
        /// <param name="fileName">The path of the MSG file.</param>
        /// <returns>The problems that were found (an empty result for a valid file).</returns>
        public static ValidationResults ValidateMsg(string fileName)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));
            var results = new ValidationResults();
            try
            {
                using (var msg = MsgMapiMessage.Load(fileName))
                {
                    ValidateMessage(msg, string.Empty, 0, results);
                }
            }
            catch (Exception ex)
            {
                results.Add("MSG validation failed: " + ex.Message);
            }

            return results;
        }

        /// <summary>
        /// Validates an MSG in a stream.
        /// </summary>
        /// <param name="stream">The stream that contains the MSG; it is read from its current position and left open.</param>
        /// <returns>The problems that were found (an empty result for a valid file).</returns>
        public static ValidationResults ValidateMsg(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            var results = new ValidationResults();
            try
            {
                // the message reads its streams when they are asked for, and disposing it closes its stream: it works on
                // a copy, so the stream of the caller stays open
                using (var copy = new MemoryStream())
                {
                    stream.CopyTo(copy);
                    copy.Position = 0;
                    using (var msg = MsgMapiMessage.Load(copy))
                    {
                        ValidateMessage(msg, string.Empty, 0, results);
                    }
                }
            }
            catch (Exception ex)
            {
                results.Add("MSG validation failed: " + ex.Message);
            }

            return results;
        }

        private static void ValidateMessage(MapiMessage message, string where, int depth, ValidationResults results)
        {
            string prefix = where.Length == 0 ? string.Empty : where + ": ";

            Check(results, prefix + "message class", () =>
            {
                if (string.IsNullOrWhiteSpace(message.MessageClass))
                {
                    results.Add(prefix + "the message has no message class.");
                }
            });
            Check(results, prefix + "subject", () => { var unused = message.Subject; });
            Check(results, prefix + "text body", () => { var unused = message.Body; });
            Check(results, prefix + "HTML body", () => { var unused = message.BodyHtml; });

            Check(results, prefix + "recipients", () =>
            {
                int index = 0;
                foreach (var recipient in message.Recipients)
                {
                    index++;
                    var current = recipient;
                    Check(results, prefix + "recipient " + index, () =>
                    {
                        var unused1 = current.DisplayName;
                        var unused2 = current.EmailAddress;
                        var unused3 = current.RecipientType;
                    });
                }
            });

            Check(results, prefix + "attachments", () =>
            {
                int index = 0;
                foreach (var attachment in message.Attachments)
                {
                    index++;
                    string name = prefix + "attachment " + index;
                    var current = attachment;
                    Check(results, name, () =>
                    {
                        var unused = current.AttachLongFilename;
                        if (current.IsEmbeddedMessage)
                        {
                            var embedded = current.EmbeddedMessage;
                            if (embedded == null)
                            {
                                results.Add(name + ": the attached message cannot be read.");
                            }
                            else if (depth < MaxEmbeddedDepth)
                            {
                                ValidateMessage(embedded, name, depth + 1, results);
                            }
                        }
                        else
                        {
                            // reading the data is the check: a damaged stream throws
                            var data = current.AttachDataBinary;
                        }
                    });
                }
            });
        }

        private static void Check(ValidationResults results, string what, Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                results.Add(what + " could not be read: " + ex.Message);
            }
        }
    }
}
