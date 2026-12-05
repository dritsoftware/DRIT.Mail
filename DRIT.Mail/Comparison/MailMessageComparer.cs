namespace DRIT.Mail.Comparison
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Compares two MAPI objects (messages, contacts, appointments) and reports
    /// the differences between them.
    /// </summary>
    /// <remarks>
    /// Texts are compared with their line breaks normalized (CRLF, CR and LF are the same, and a line break at the end does not count; white space at the ends of the subject and of names does not count), times to the second and
    /// recipients and attachments as sets (the order does not matter): a recipient by type, address and name, an
    /// attachment by name and content.
    /// </remarks>
    public class MailMessageComparer
    {
        private const int MaxEmbeddedDepth = 8;

        /// <summary>
        /// Compares two <see cref="MapiMessage"/> instances and returns the differences.
        /// </summary>
        /// <param name="a">The first message to compare, or <c>null</c>.</param>
        /// <param name="b">The second message to compare, or <c>null</c>.</param>
        /// <returns>
        /// A <see cref="MailMessageDifferences"/> instance whose
        /// <see cref="MailMessageDifferences.Differences"/> list describes each mismatch.
        /// </returns>
        public MailMessageDifferences Compare(MapiMessage a, MapiMessage b)
        {
            var result = new MailMessageDifferences();
            if (a == null && b == null)
            {
                return result;
            }

            if (a == null || b == null)
            {
                result.Add("One message is null, the other is not.");
                return result;
            }

            CompareMessages(result, a, b, string.Empty, 0);
            return result;
        }

        /// <summary>
        /// Compares two <see cref="MapiContact"/> instances and returns the differences.
        /// </summary>
        /// <param name="a">The first contact to compare, or <c>null</c>.</param>
        /// <param name="b">The second contact to compare, or <c>null</c>.</param>
        /// <returns>
        /// A <see cref="MailMessageDifferences"/> instance whose
        /// <see cref="MailMessageDifferences.Differences"/> list describes each mismatch.
        /// </returns>
        public MailMessageDifferences Compare(MapiContact a, MapiContact b)
        {
            var result = new MailMessageDifferences();
            if (a == null && b == null)
            {
                return result;
            }

            if (a == null || b == null)
            {
                result.Add("One contact is null, the other is not.");
                return result;
            }

            var fields = new Dictionary<string, Func<MapiContact, string>>
            {
                ["DisplayName"] = c => c.DisplayName,
                ["GivenName"] = c => c.GivenName,
                ["MiddleName"] = c => c.MiddleName,
                ["Surname"] = c => c.Surname,
                ["Nickname"] = c => c.Nickname,
                ["DisplayNamePrefix"] = c => c.DisplayNamePrefix,
                ["Generation"] = c => c.Generation,
                ["CompanyName"] = c => c.CompanyName,
                ["Title"] = c => c.Title,
                ["DepartmentName"] = c => c.DepartmentName,
                ["Email1EmailAddress"] = c => c.Email1EmailAddress,
                ["Email2EmailAddress"] = c => c.Email2EmailAddress,
                ["Email3EmailAddress"] = c => c.Email3EmailAddress,
                ["BusinessTelephoneNumber"] = c => c.BusinessTelephoneNumber,
                ["Business2TelephoneNumber"] = c => c.Business2TelephoneNumber,
                ["HomeTelephoneNumber"] = c => c.HomeTelephoneNumber,
                ["Home2TelephoneNumber"] = c => c.Home2TelephoneNumber,
                ["MobileTelephoneNumber"] = c => c.MobileTelephoneNumber,
                ["PagerTelephoneNumber"] = c => c.PagerTelephoneNumber,
                ["CarTelephoneNumber"] = c => c.CarTelephoneNumber,
                ["OtherTelephoneNumber"] = c => c.OtherTelephoneNumber,
                ["BusinessFaxNumber"] = c => c.BusinessFaxNumber,
                ["HomeFaxNumber"] = c => c.HomeFaxNumber,
                ["WorkAddressStreet"] = c => c.WorkAddressStreet,
                ["WorkAddressCity"] = c => c.WorkAddressCity,
                ["WorkAddressState"] = c => c.WorkAddressState,
                ["WorkAddressPostalCode"] = c => c.WorkAddressPostalCode,
                ["WorkAddressCountry"] = c => c.WorkAddressCountry,
                ["HomeAddressStreet"] = c => c.HomeAddressStreet,
                ["HomeAddressCity"] = c => c.HomeAddressCity,
                ["HomeAddressStateOrProvince"] = c => c.HomeAddressStateOrProvince,
                ["HomeAddressPostalCode"] = c => c.HomeAddressPostalCode,
                ["HomeAddressCountry"] = c => c.HomeAddressCountry,
                ["OtherAddressStreet"] = c => c.OtherAddressStreet,
                ["OtherAddressCity"] = c => c.OtherAddressCity,
                ["OtherAddressStateOrProvince"] = c => c.OtherAddressStateOrProvince,
                ["OtherAddressPostalCode"] = c => c.OtherAddressPostalCode,
                ["OtherAddressCountry"] = c => c.OtherAddressCountry,
                ["PersonalHomePage"] = c => c.PersonalHomePage,
                ["BusinessHomePage"] = c => c.BusinessHomePage,
                ["Body"] = c => c.Body,
                ["Birthday"] = c => FormatDate(c.Birthday),
            };

            foreach (var field in fields)
            {
                CompareString(result, field.Key, field.Value(a), field.Value(b));
            }

            CompareAttachments(result, a, b, string.Empty, 0);
            return result;
        }

        /// <summary>
        /// Compares two <see cref="MapiAppointment"/> instances and returns the differences.
        /// </summary>
        /// <param name="a">The first appointment to compare, or <c>null</c>.</param>
        /// <param name="b">The second appointment to compare, or <c>null</c>.</param>
        /// <returns>
        /// A <see cref="MailMessageDifferences"/> instance whose
        /// <see cref="MailMessageDifferences.Differences"/> list describes each mismatch.
        /// </returns>
        public MailMessageDifferences Compare(MapiAppointment a, MapiAppointment b)
        {
            var result = new MailMessageDifferences();
            if (a == null && b == null)
            {
                return result;
            }

            if (a == null || b == null)
            {
                result.Add("One appointment is null, the other is not.");
                return result;
            }

            CompareString(result, "Subject", a.Subject, b.Subject);
            CompareString(result, "Location", a.Location, b.Location);
            CompareString(result, "Body", a.Body, b.Body);
            CompareString(result, "MessageClass", a.MessageClass, b.MessageClass);
            CompareString(result, "AppointmentStartWhole", FormatTime(a.AppointmentStartWhole), FormatTime(b.AppointmentStartWhole));
            CompareString(result, "AppointmentEndWhole", FormatTime(a.AppointmentEndWhole), FormatTime(b.AppointmentEndWhole));
            CompareString(result, "AllDay", (a.AppointmentSubType == true).ToString(), (b.AppointmentSubType == true).ToString());
            CompareString(result, "BusyStatus", Convert.ToString(a.BusyStatus, CultureInfo.InvariantCulture), Convert.ToString(b.BusyStatus, CultureInfo.InvariantCulture));
            CompareString(result, "Sensitivity", Convert.ToString(a.Sensitivity ?? 0, CultureInfo.InvariantCulture), Convert.ToString(b.Sensitivity ?? 0, CultureInfo.InvariantCulture));
            CompareString(result, "SenderEmailAddress", a.SenderEmailAddress, b.SenderEmailAddress);
            CompareString(result, "Recurrence", Hash(a.AppointmentRecur), Hash(b.AppointmentRecur));
            CompareRecipients(result, a, b, string.Empty);
            return result;
        }

        private static void CompareMessages(MailMessageDifferences result, MapiMessage a, MapiMessage b, string where, int depth)
        {
            string prefix = where.Length == 0 ? string.Empty : where + ": ";
            var inner = new MailMessageDifferences();

            CompareString(inner, "Subject", a.Subject?.Trim(), b.Subject?.Trim());
            CompareString(inner, "Body", a.Body, b.Body);
            CompareString(inner, "BodyHtml", a.BodyHtml, b.BodyHtml);
            CompareString(inner, "MessageClass", a.MessageClass, b.MessageClass);
            CompareString(inner, "SenderName", a.SenderName?.Trim(), b.SenderName?.Trim());
            CompareString(inner, "SenderEmailAddress", a.SenderEmailAddress, b.SenderEmailAddress);
            CompareString(inner, "Importance", (a.Importance ?? 1).ToString(CultureInfo.InvariantCulture), (b.Importance ?? 1).ToString(CultureInfo.InvariantCulture));
            CompareString(inner, "Sensitivity", (a.Sensitivity ?? 0).ToString(CultureInfo.InvariantCulture), (b.Sensitivity ?? 0).ToString(CultureInfo.InvariantCulture));
            CompareString(
                inner,
                "ClientSubmitTime",
                FormatTime(a.GetNullableTime(Constants.PidTagClientSubmitTime)),
                FormatTime(b.GetNullableTime(Constants.PidTagClientSubmitTime)));
            CompareString(
                inner,
                "MessageDeliveryTime",
                FormatTime(a.GetNullableTime(Constants.PidTagMessageDeliveryTime)),
                FormatTime(b.GetNullableTime(Constants.PidTagMessageDeliveryTime)));

            CompareRecipients(inner, a, b, string.Empty);
            CompareAttachments(inner, a, b, where, depth);

            foreach (var difference in inner.Differences)
            {
                result.Add(prefix + difference);
            }
        }

        private static void CompareRecipients(MailMessageDifferences result, MapiMessage a, MapiMessage b, string prefix)
        {
            var left = RecipientKeys(a);
            var right = RecipientKeys(b);
            if (left.Count != right.Count)
            {
                result.Add(prefix + "Recipient count differs: " + left.Count + " vs " + right.Count);
            }

            ReportSetDifference(result, prefix + "Recipient", left, right);
        }

        private static List<string> RecipientKeys(MapiMessage message)
        {
            var keys = new List<string>();
            if (message.Recipients != null)
            {
                foreach (var recipient in message.Recipients)
                {
                    string type = recipient.RecipientType == 2 ? "Cc" : (recipient.RecipientType == 3 ? "Bcc" : "To");
                    string address = (recipient.EmailAddress ?? string.Empty).Trim().ToLowerInvariant();
                    string name = (recipient.DisplayName ?? string.Empty).Trim();
                    keys.Add(type + " " + (address.Length == 0 ? "(no address)" : address) + (name.Length == 0 || name == recipient.EmailAddress ? string.Empty : " (" + name + ")"));
                }
            }

            return keys;
        }

        private static void CompareAttachments(MailMessageDifferences result, MapiMessage a, MapiMessage b, string where, int depth)
        {
            string prefix = where.Length == 0 ? string.Empty : where + ": ";
            var left = AttachmentKeys(a, out var leftEmbedded);
            var right = AttachmentKeys(b, out var rightEmbedded);
            if (left.Count != right.Count)
            {
                result.Add(prefix + "Attachment count differs: " + left.Count + " vs " + right.Count);
            }

            ReportSetDifference(result, prefix + "Attachment", left, right);

            // attached messages are compared with each other in the order in which they are attached
            int count = Math.Min(leftEmbedded.Count, rightEmbedded.Count);
            for (int i = 0; i < count; i++)
            {
                if (depth < MaxEmbeddedDepth)
                {
                    var inner = new MailMessageDifferences();
                    CompareMessages(inner, leftEmbedded[i], rightEmbedded[i], string.Empty, depth + 1);
                    foreach (var difference in inner.Differences)
                    {
                        result.Add(prefix + "Attached message " + (i + 1) + ": " + difference);
                    }
                }
            }
        }

        private static List<string> AttachmentKeys(MapiMessage message, out List<MapiMessage> embedded)
        {
            var keys = new List<string>();
            embedded = new List<MapiMessage>();
            if (message.Attachments == null)
            {
                return keys;
            }

            foreach (var attachment in message.Attachments)
            {
                string name = !string.IsNullOrEmpty(attachment.AttachLongFilename) ? attachment.AttachLongFilename : attachment.AttachFilename;
                if (attachment.IsEmbeddedMessage)
                {
                    keys.Add((name ?? "message") + " (attached message)");
                    if (attachment.EmbeddedMessage != null)
                    {
                        embedded.Add(attachment.EmbeddedMessage);
                    }

                    continue;
                }

                byte[] data = attachment.AttachDataBinary ?? new byte[0];
                keys.Add((name ?? "(no name)") + " (" + data.Length.ToString(CultureInfo.InvariantCulture) + " bytes, " + Hash(data) + ")");
            }

            return keys;
        }

        /// <summary>Reports what is in one list and not in the other, comparing the lists as sets with counts.</summary>
        private static void ReportSetDifference(MailMessageDifferences result, string what, List<string> left, List<string> right)
        {
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var key in left)
            {
                counts[key] = counts.TryGetValue(key, out var n) ? n + 1 : 1;
            }

            var onlyRight = new List<string>();
            foreach (var key in right)
            {
                if (counts.TryGetValue(key, out var n) && n > 0)
                {
                    counts[key] = n - 1;
                }
                else
                {
                    onlyRight.Add(key);
                }
            }

            foreach (var pair in counts)
            {
                for (int i = 0; i < pair.Value; i++)
                {
                    result.Add(what + " only in the first: " + pair.Key);
                }
            }

            foreach (var key in onlyRight)
            {
                result.Add(what + " only in the second: " + key);
            }
        }

        private static string Hash(byte[] data)
        {
            if (data == null)
            {
                return string.Empty;
            }

            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(data);
                var sb = new StringBuilder(16);
                for (int i = 0; i < 8; i++)
                {
                    sb.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
                }

                return sb.ToString();
            }
        }

        private static string FormatTime(DateTime? time)
        {
            if (!time.HasValue)
            {
                return string.Empty;
            }

            // to the second, as UTC (the times of a message are UTC)
            DateTime value = time.Value.Kind == DateTimeKind.Local ? time.Value.ToUniversalTime() : time.Value;
            return value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + "Z";
        }

        private static string FormatDate(DateTime? time)
        {
            return time.HasValue ? time.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : string.Empty;
        }

        private static string NormalizeLineBreaks(string text)
        {
            // the line breaks are the same whatever they are, and so is a line break at the end of the text (a MIME
            // writer ends the last line of a body)
            return text == null ? string.Empty : text.Replace("\r\n", "\n").Replace('\r', '\n').TrimEnd('\n');
        }

        private static void CompareString(MailMessageDifferences result, string propertyName, string a, string b)
        {
            if (!string.Equals(NormalizeLineBreaks(a), NormalizeLineBreaks(b), StringComparison.Ordinal))
            {
                result.Add($"{propertyName} differs: '{a}' vs '{b}'");
            }
        }
    }
}
