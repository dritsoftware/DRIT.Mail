namespace DRIT.Mail.Rfc.VCard
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Shared;
    using DRIT.Mail.Rfc.VCard.Parsing;

    /// <summary>
    ///     Writes vCard data (RFC 6350, RFC 2426, informal 2.1) to a stream.
    /// </summary>
    public sealed class VCardWriter : IDisposable
    {
        private const int MaxLineOctets = 75;

        private readonly Stream stream;
        private readonly bool leaveOpen;

        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public VCardWriter(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="leaveOpen">The leave open used by the operation.</param>
        public VCardWriter(Stream stream, bool leaveOpen)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.leaveOpen = leaveOpen;
        }

        /// <summary>
        ///     Writes a single vCard to the stream.
        /// </summary>
        /// <param name="card">The vCard to write.</param>
        /// <param name="version">The version to write.</param>
        public void Write(VCard card, VCardVersion version)
        {
            if (card == null)
            {
                throw new ArgumentNullException(nameof(card));
            }

            var sb = new StringBuilder();
            sb.Append("BEGIN:VCARD\r\n");
            sb.Append("VERSION:").Append(FormatVersion(version)).Append("\r\n");

            WriteProperties(sb, card, version);

            sb.Append("END:VCARD\r\n");

            byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());
            this.stream.Write(bytes, 0, bytes.Length);
        }

        private static void WriteProperties(StringBuilder sb, VCard card, VCardVersion version)
        {
            if (card.FormattedName != null)
            {
                WriteProperty(sb, "FN", null, VCardTextEncoder.Escape(card.FormattedName));
            }

            if (card.Name != null)
            {
                WriteProperty(sb, "N", null, FormatName(card.Name));
            }

            if (card.Nicknames.Count > 0)
            {
                WriteProperty(sb, "NICKNAME", null, FormatMultiValue(card.Nicknames));
            }

            if (card.Photo != null)
            {
                WritePhoto(sb, card.Photo, card.PhotoMediaType, version);
            }

            if (card.Birthday.HasValue)
            {
                WriteProperty(sb, "BDAY", null, FormatBirthday(card.Birthday.Value, version));
            }

            foreach (var address in card.Addresses)
            {
                WriteAddress(sb, address, version);
            }

            foreach (var phone in card.PhoneNumbers)
            {
                WritePhone(sb, phone, version);
            }

            foreach (var email in card.Emails)
            {
                WriteEmail(sb, email, version);
            }

            if (card.TimeZone != null)
            {
                WriteProperty(sb, "TZ", null, VCardTextEncoder.Escape(card.TimeZone));
            }

            if (card.Geo != null)
            {
                WriteProperty(sb, "GEO", null, FormatGeo(card.Geo));
            }

            if (card.Title != null)
            {
                WriteProperty(sb, "TITLE", null, VCardTextEncoder.Escape(card.Title));
            }

            if (card.Role != null)
            {
                WriteProperty(sb, "ROLE", null, VCardTextEncoder.Escape(card.Role));
            }

            if (card.Organization != null || card.OrganizationalUnits.Count > 0)
            {
                // ORG is structured: the organization name, then the units, separated by semicolons
                var org = new StringBuilder(VCardTextEncoder.Escape(card.Organization ?? string.Empty));
                foreach (string unit in card.OrganizationalUnits)
                {
                    org.Append(';').Append(VCardTextEncoder.Escape(unit));
                }

                WriteProperty(sb, "ORG", null, org.ToString());
            }

            if (card.Categories.Count > 0)
            {
                WriteProperty(sb, "CATEGORIES", null, FormatMultiValue(card.Categories));
            }

            if (card.Note != null)
            {
                WriteProperty(sb, "NOTE", null, VCardTextEncoder.Escape(card.Note));
            }

            if (card.ProductId != null)
            {
                WriteProperty(sb, "PRODID", null, VCardTextEncoder.Escape(card.ProductId));
            }

            if (card.Revision.HasValue)
            {
                WriteProperty(sb, "REV", null, FormatRevision(card.Revision.Value, version));
            }

            if (card.Uid != null)
            {
                WriteProperty(sb, "UID", null, VCardTextEncoder.Escape(card.Uid));
            }

            if (card.Url != null)
            {
                WriteProperty(sb, "URL", null, VCardTextEncoder.Escape(card.Url));
            }

            if (card.Classification.HasValue)
            {
                WriteProperty(sb, "CLASS", null, FormatClassification(card.Classification.Value));
            }

            foreach (var ext in card.ExtendedProperties)
            {
                WriteRawProperty(sb, ext);
            }
        }

        private static void WriteProperty(StringBuilder sb, string name, string? parameters, string value)
        {
            string header = name;
            if (!string.IsNullOrEmpty(parameters))
            {
                header = name + ";" + parameters;
            }

            string line = header + ":" + value;
            FoldAndAppend(sb, line);
            sb.Append("\r\n");
        }

        private static void WriteRawProperty(StringBuilder sb, VCardProperty property)
        {
            var sb2 = new StringBuilder();
            sb2.Append(property.Name);
            foreach (var p in property.Parameters)
            {
                sb2.Append(';').Append(p.Name);
                if (p.Value.Length > 0)
                {
                    sb2.Append('=').Append(p.Value);
                }
            }

            sb2.Append(':').Append(property.Value);
            FoldAndAppend(sb, sb2.ToString());
            sb.Append("\r\n");
        }

        private static void WritePhoto(StringBuilder sb, byte[] photo, string? mediaType, VCardVersion version)
        {
            string base64 = Base64.Encode(photo);
            if (version == VCardVersion.V40)
            {
                string type = mediaType ?? "image/jpeg";
                WriteProperty(sb, "PHOTO", "MEDIATYPE=" + type, "data:" + type + ";base64," + base64);
            }
            else
            {
                string type = ExtractImageSubtype(mediaType);
                WriteProperty(sb, "PHOTO", "ENCODING=base64;TYPE=" + type, base64);
            }
        }

        private static void WriteAddress(StringBuilder sb, VCardAddress address, VCardVersion version)
        {
            var value = new StringBuilder();
            value.Append(VCardTextEncoder.Escape(address.PostOfficeBox ?? string.Empty)).Append(';');
            value.Append(VCardTextEncoder.Escape(address.ExtendedAddress ?? string.Empty)).Append(';');
            value.Append(VCardTextEncoder.Escape(address.Street ?? string.Empty)).Append(';');
            value.Append(VCardTextEncoder.Escape(address.Locality ?? string.Empty)).Append(';');
            value.Append(VCardTextEncoder.Escape(address.Region ?? string.Empty)).Append(';');
            value.Append(VCardTextEncoder.Escape(address.PostalCode ?? string.Empty)).Append(';');
            value.Append(VCardTextEncoder.Escape(address.Country ?? string.Empty));

            string parameters = FormatAddressParameters(address, version);
            WriteProperty(sb, "ADR", parameters, value.ToString());
        }

        private static void WritePhone(StringBuilder sb, VCardPhoneNumber phone, VCardVersion version)
        {
            string parameters = FormatTypeParameters(phone.Types, phone.IsPreferred, version, MapPhoneType);
            WriteProperty(sb, "TEL", parameters, VCardTextEncoder.Escape(phone.Number));
        }

        private static void WriteEmail(StringBuilder sb, VCardEmail email, VCardVersion version)
        {
            string parameters = FormatTypeParameters(email.Types, email.IsPreferred, version, MapEmailType);
            WriteProperty(sb, "EMAIL", parameters, VCardTextEncoder.Escape(email.Address));
        }

        private static string FormatName(VCardName name)
        {
            var sb = new StringBuilder();
            sb.Append(VCardTextEncoder.Escape(name.FamilyName ?? string.Empty)).Append(';');
            sb.Append(VCardTextEncoder.Escape(name.GivenName ?? string.Empty)).Append(';');
            sb.Append(VCardTextEncoder.Escape(name.AdditionalNames ?? string.Empty)).Append(';');
            sb.Append(VCardTextEncoder.Escape(name.HonorificPrefixes ?? string.Empty)).Append(';');
            sb.Append(VCardTextEncoder.Escape(name.HonorificSuffixes ?? string.Empty));
            return sb.ToString();
        }

        private static string FormatMultiValue(IReadOnlyList<string> values)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < values.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(',');
                }

                sb.Append(VCardTextEncoder.Escape(values[i]));
            }

            return sb.ToString();
        }

        private static string FormatGeo(VCardGeo geo)
        {
            return FormatDouble(geo.Latitude) + ";" + FormatDouble(geo.Longitude);
        }

        private static string FormatBirthday(DateTime birthday, VCardVersion version)
        {
            if (version == VCardVersion.V40)
            {
                return birthday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            return birthday.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        }

        private static string FormatRevision(DateTimeOffset revision, VCardVersion version)
        {
            if (version == VCardVersion.V40)
            {
                return revision.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
            }

            return revision.UtcDateTime.ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture);
        }

        private static string FormatClassification(VCardClassification classification)
        {
            switch (classification)
            {
                case VCardClassification.Public:
                    return "PUBLIC";
                case VCardClassification.Private:
                    return "PRIVATE";
                case VCardClassification.Confidential:
                    return "CONFIDENTIAL";
                default:
                    return "PUBLIC";
            }
        }

        private static string FormatVersion(VCardVersion version)
        {
            switch (version)
            {
                case VCardVersion.V21:
                    return "2.1";
                case VCardVersion.V40:
                    return "4.0";
                default:
                    return "3.0";
            }
        }

        private static string FormatAddressParameters(VCardAddress address, VCardVersion version)
        {
            var parts = new List<string>();
            if (address.IsPreferred)
            {
                parts.Add(version == VCardVersion.V40 ? "PREF=1" : "TYPE=pref");
            }

            foreach (var t in address.Types)
            {
                parts.Add("TYPE=" + MapAddressType(t));
            }

            if (address.Label != null && version != VCardVersion.V40)
            {
                parts.Add("LABEL=\"" + VCardTextEncoder.Escape(address.Label) + "\"");
            }

            return string.Join(";", parts);
        }

        private static string FormatTypeParameters<T>(
            IReadOnlyList<T> types,
            bool isPreferred,
            VCardVersion version,
            Func<T, string> map)
        {
            var values = new List<string>();
            if (isPreferred)
            {
                values.Add("pref");
            }

            foreach (var t in types)
            {
                values.Add(map(t).ToLowerInvariant());
            }

            if (values.Count == 0)
            {
                return string.Empty;
            }

            if (version == VCardVersion.V21)
            {
                // vCard 2.1 uses bare types: ;WORK;VOICE
                return string.Join(";", values);
            }

            // vCard 3.0/4.0: TYPE=work,voice
            return "TYPE=" + string.Join(",", values);
        }

        private static string MapAddressType(VCardAddressType type)
        {
            switch (type)
            {
                case VCardAddressType.Domestic:
                    return "dom";
                case VCardAddressType.International:
                    return "intl";
                case VCardAddressType.Postal:
                    return "postal";
                case VCardAddressType.Parcel:
                    return "parcel";
                case VCardAddressType.Home:
                    return "home";
                case VCardAddressType.Work:
                    return "work";
                default:
                    return "home";
            }
        }

        private static string MapPhoneType(VCardPhoneType type)
        {
            switch (type)
            {
                case VCardPhoneType.Home:
                    return "home";
                case VCardPhoneType.Work:
                    return "work";
                case VCardPhoneType.Voice:
                    return "voice";
                case VCardPhoneType.Fax:
                    return "fax";
                case VCardPhoneType.Msg:
                    return "msg";
                case VCardPhoneType.Cell:
                    return "cell";
                case VCardPhoneType.Pager:
                    return "pager";
                case VCardPhoneType.BBS:
                    return "bbs";
                case VCardPhoneType.Modem:
                    return "modem";
                case VCardPhoneType.Car:
                    return "car";
                case VCardPhoneType.ISDN:
                    return "isdn";
                case VCardPhoneType.Video:
                    return "video";
                case VCardPhoneType.PCS:
                    return "pcs";
                case VCardPhoneType.Preferred:
                    return "pref";
                default:
                    return "voice";
            }
        }

        private static string MapEmailType(VCardEmailType type)
        {
            switch (type)
            {
                case VCardEmailType.Internet:
                    return "internet";
                case VCardEmailType.X400:
                    return "x400";
                case VCardEmailType.Preferred:
                    return "pref";
                default:
                    return "internet";
            }
        }

        private static string ExtractImageSubtype(string? mediaType)
        {
            if (string.IsNullOrEmpty(mediaType))
            {
                return "JPEG";
            }

            int slash = mediaType.IndexOf('/');
            string sub = slash >= 0 ? mediaType.Substring(slash + 1) : mediaType;
            return sub.ToUpperInvariant();
        }

        private static string FormatDouble(double value)
        {
            return value.ToString("0.######", CultureInfo.InvariantCulture);
        }

        private static void FoldAndAppend(StringBuilder sb, string line)
        {
            // Fold at 75 octets (UTF-8 bytes). Continuation lines start with a single space.
            byte[] bytes = Encoding.UTF8.GetBytes(line);
            if (bytes.Length <= MaxLineOctets)
            {
                sb.Append(line);
                return;
            }

            int pos = 0;
            bool first = true;
            while (pos < bytes.Length)
            {
                int chunkSize = Math.Min(MaxLineOctets, bytes.Length - pos);

                if (!first)
                {
                    // Continuation lines have one fewer usable byte (the leading space).
                    chunkSize = Math.Min(MaxLineOctets - 1, bytes.Length - pos);
                }

                // Avoid splitting a multi-byte UTF-8 sequence: back up to a lead byte.
                chunkSize = AdjustForUtf8Boundary(bytes, pos, chunkSize);

                string chunk = Encoding.UTF8.GetString(bytes, pos, chunkSize);
                if (!first)
                {
                    sb.Append("\r\n ");
                }

                sb.Append(chunk);
                pos += chunkSize;
                first = false;
            }
        }

        private static int AdjustForUtf8Boundary(byte[] bytes, int pos, int size)
        {
            if (size <= 0)
            {
                return size;
            }

            int end = pos + size;
            if (end >= bytes.Length)
            {
                return size;
            }

            // A UTF-8 continuation byte has the top two bits set to 10.
            // Walk back until the byte at end-1 is not a continuation byte that starts a split sequence.
            while (end > pos + 1 && (bytes[end] & 0xC0) == 0x80)
            {
                end--;
            }

            return end - pos;
        }

        /// <summary>
        /// Processes the dispose data.
        /// </summary>
        public void Dispose()
        {
            if (!this.leaveOpen)
            {
                this.stream.Dispose();
            }
        }
    }
}
