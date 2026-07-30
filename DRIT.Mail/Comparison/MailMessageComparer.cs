namespace DRIT.Mail.Comparison
{
    using System;

    using DRIT.Mail.Mapi;

    /// <summary>
    /// Compares two MAPI objects (messages, contacts, appointments) and reports
    /// the differences between them.
    /// </summary>
    public class MailMessageComparer
    {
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

            CompareString(result, "Subject", a.Subject, b.Subject);
            CompareString(result, "Body", a.Body, b.Body);
            CompareString(result, "BodyHtml", a.BodyHtml, b.BodyHtml);
            CompareString(result, "MessageClass", a.MessageClass, b.MessageClass);
            CompareString(result, "SenderName", a.SenderName, b.SenderName);
            CompareString(result, "SenderEmailAddress", a.SenderEmailAddress, b.SenderEmailAddress);

            if (a.Recipients.Count != b.Recipients.Count)
            {
                result.Add($"Recipient count differs: {a.Recipients.Count} vs {b.Recipients.Count}");
            }

            if (a.Attachments.Count != b.Attachments.Count)
            {
                result.Add($"Attachment count differs: {a.Attachments.Count} vs {b.Attachments.Count}");
            }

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

            CompareString(result, "DisplayName", a.DisplayName, b.DisplayName);
            CompareString(result, "GivenName", a.GivenName, b.GivenName);
            CompareString(result, "Surname", a.Surname, b.Surname);
            CompareString(result, "CompanyName", a.CompanyName, b.CompanyName);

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

            return result;
        }

        private static void CompareString(MailMessageDifferences result, string propertyName, string a, string b)
        {
            if (!string.Equals(a ?? string.Empty, b ?? string.Empty, StringComparison.Ordinal))
            {
                result.Add($"{propertyName} differs: '{a}' vs '{b}'");
            }
        }
    }
}