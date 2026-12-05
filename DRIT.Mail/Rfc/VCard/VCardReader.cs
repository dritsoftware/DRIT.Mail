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
    ///     Reads vCard data (RFC 6350, RFC 2426, informal 2.1) from a stream.
    /// </summary>
    public sealed class VCardReader : IDisposable
    {
        private readonly Stream stream;
        private readonly bool leaveOpen;

        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardReader"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public VCardReader(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardReader"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="leaveOpen">The leave open used by the operation.</param>
        public VCardReader(Stream stream, bool leaveOpen)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.leaveOpen = leaveOpen;
        }

        /// <summary>
        ///     Reads the first vCard from the stream. Returns null if no vCard is found.
        /// </summary>
        public VCard? Read()
        {
            var all = this.ReadAll();
            return all.Count > 0 ? all[0] : null;
        }

        /// <summary>
        ///     Reads all vCards from the stream.
        /// </summary>
        public IReadOnlyList<VCard> ReadAll()
        {
            var lines = ReadAllLines(this.stream);
            var cards = new List<VCard>();

            int i = 0;
            while (i < lines.Count)
            {
                string line = lines[i];
                if (IsPropertyName(line, "BEGIN") && IsPropertyValue(line, "VCARD"))
                {
                    var blockLines = new List<string>();
                    i++;
                    while (i < lines.Count)
                    {
                        string blockLine = lines[i];
                        if (IsPropertyName(blockLine, "END") && IsPropertyValue(blockLine, "VCARD"))
                        {
                            i++;
                            break;
                        }

                        blockLines.Add(blockLine);
                        i++;
                    }

                    var card = BuildVCard(blockLines);
                    if (card != null)
                    {
                        cards.Add(card);
                    }
                }
                else
                {
                    i++;
                }
            }

            return cards;
        }

        internal static VCard? BuildVCard(List<string> blockLines)
        {
            var properties = new List<VCardProperty>();
            foreach (string line in blockLines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                properties.Add(VCardPropertyParser.Parse(line));
            }

            if (properties.Count == 0)
            {
                return null;
            }

            return BuildVCardFromProperties(properties);
        }

        internal static VCard BuildVCardFromProperties(List<VCardProperty> properties)
        {
            VCardVersion version = VCardVersion.V30;
            string? formattedName = null;
            VCardName? name = null;
            var nicknames = new List<string>();
            byte[]? photo = null;
            string? photoMediaType = null;
            DateTime? birthday = null;
            var addresses = new List<VCardAddress>();
            var phoneNumbers = new List<VCardPhoneNumber>();
            var emails = new List<VCardEmail>();
            string? timeZone = null;
            VCardGeo? geo = null;
            string? title = null;
            string? role = null;
            string? organization = null;
            IReadOnlyList<string> organizationalUnits = Array.Empty<string>();
            var categories = new List<string>();
            string? note = null;
            string? productId = null;
            DateTimeOffset? revision = null;
            string? uid = null;
            string? url = null;
            VCardClassification? classification = null;
            var extended = new List<VCardProperty>();

            foreach (var prop in properties)
            {
                string pname = prop.Name;
                if (string.IsNullOrEmpty(pname))
                {
                    continue;
                }

                // "item1.EMAIL" is the property EMAIL in the group "item1" (RFC 6350 §3.3)
                int groupEnd = pname.LastIndexOf('.');
                if (groupEnd >= 0)
                {
                    pname = pname.Substring(groupEnd + 1);
                    if (pname.Length == 0)
                    {
                        continue;
                    }
                }

                switch (pname.ToUpperInvariant())
                {
                    case "VERSION":
                        version = ParseVersion(prop.Value);
                        break;
                    case "FN":
                        formattedName = Unescape(prop.Value);
                        break;
                    case "N":
                        name = ParseName(prop.Value);
                        break;
                    case "NICKNAME":
                        nicknames.AddRange(ParseMultiValue(prop.Value));
                        break;
                    case "PHOTO":
                        var (photoData, photoType) = ParsePhoto(prop);
                        if (photoData != null)
                        {
                            photo = photoData;
                            photoMediaType = photoType;
                        }

                        break;
                    case "BDAY":
                        birthday = ParseBirthday(prop.Value);
                        break;
                    case "ADR":
                        var addr = ParseAddress(prop);
                        if (addr != null)
                        {
                            addresses.Add(addr);
                        }

                        break;
                    case "TEL":
                        var phone = ParsePhone(prop);
                        if (phone != null)
                        {
                            phoneNumbers.Add(phone);
                        }

                        break;
                    case "EMAIL":
                        var email = ParseEmail(prop);
                        if (email != null)
                        {
                            emails.Add(email);
                        }

                        break;
                    case "TZ":
                        timeZone = Unescape(prop.Value);
                        break;
                    case "GEO":
                        geo = ParseGeo(prop.Value);
                        break;
                    case "TITLE":
                        title = Unescape(prop.Value);
                        break;
                    case "ROLE":
                        role = Unescape(prop.Value);
                        break;
                    case "ORG":
                        organization = ParseOrg(prop.Value);
                        organizationalUnits = ParseOrgUnits(prop.Value);
                        break;
                    case "CATEGORIES":
                        categories.AddRange(ParseMultiValue(prop.Value));
                        break;
                    case "NOTE":
                        note = Unescape(prop.Value);
                        break;
                    case "PRODID":
                        productId = Unescape(prop.Value);
                        break;
                    case "REV":
                        revision = ParseRevision(prop.Value);
                        break;
                    case "UID":
                        uid = Unescape(prop.Value);
                        break;
                    case "URL":
                        url = Unescape(prop.Value);
                        break;
                    case "CLASS":
                        classification = ParseClassification(prop.Value);
                        break;
                    default:
                        if (pname.StartsWith("X-", StringComparison.OrdinalIgnoreCase))
                        {
                            extended.Add(prop);
                        }

                        break;
                }
            }

            var card = new VCard(
                version,
                formattedName,
                name,
                nicknames,
                photo,
                photoMediaType,
                birthday,
                addresses,
                phoneNumbers,
                emails,
                timeZone,
                geo,
                title,
                role,
                organization,
                categories,
                note,
                productId,
                revision,
                uid,
                url,
                classification,
                extended,
                properties);
            card.OrganizationalUnits = organizationalUnits;
            return card;
        }

        private static string Unescape(string text)
        {
            return VCardTextDecoder.Unescape(text);
        }

        private static VCardVersion ParseVersion(string value)
        {
            string v = value.Trim();
            if (v.Equals("2.1", StringComparison.OrdinalIgnoreCase))
            {
                return VCardVersion.V21;
            }

            if (v.Equals("4.0", StringComparison.OrdinalIgnoreCase))
            {
                return VCardVersion.V40;
            }

            return VCardVersion.V30;
        }

        private static VCardName ParseName(string value)
        {
            string[] parts = VCardPropertyParser.SplitStructured(value, ';');
            string? family = GetOrNull(parts, 0);
            string? given = GetOrNull(parts, 1);
            string? additional = GetOrNull(parts, 2);
            string? prefix = GetOrNull(parts, 3);
            string? suffix = GetOrNull(parts, 4);
            return new VCardName(
                family != null ? Unescape(family) : null,
                given != null ? Unescape(given) : null,
                additional != null ? Unescape(additional) : null,
                prefix != null ? Unescape(prefix) : null,
                suffix != null ? Unescape(suffix) : null);
        }

        private static string? GetOrNull(string[] parts, int index)
        {
            if (index < 0 || index >= parts.Length)
            {
                return null;
            }

            string v = parts[index];
            return v.Length == 0 ? null : v;
        }

        private static IReadOnlyList<string> ParseMultiValue(string value)
        {
            string[] parts = VCardPropertyParser.SplitStructured(value, ',');
            var result = new List<string>();
            foreach (string p in parts)
            {
                string unescaped = Unescape(p);
                if (unescaped.Length > 0)
                {
                    result.Add(unescaped);
                }
            }

            return result;
        }

        private static VCardGeo? ParseGeo(string value)
        {
            string[] parts = VCardPropertyParser.SplitStructured(value, ';');
            if (parts.Length < 2)
            {
                return null;
            }

            if (!double.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double lat))
            {
                return null;
            }

            if (!double.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double lon))
            {
                return null;
            }

            return new VCardGeo(lat, lon);
        }

        private static string? ParseOrg(string value)
        {
            string[] parts = VCardPropertyParser.SplitStructured(value, ';');
            if (parts.Length == 0)
            {
                return null;
            }

            string first = parts[0];
            return first.Length == 0 ? null : Unescape(first);
        }

        private static IReadOnlyList<string> ParseOrgUnits(string value)
        {
            string[] parts = VCardPropertyParser.SplitStructured(value, ';');
            var units = new List<string>();
            for (int i = 1; i < parts.Length; i++)
            {
                string unit = Unescape(parts[i]);
                if (unit.Length > 0)
                {
                    units.Add(unit);
                }
            }

            return units;
        }

        private static DateTime? ParseBirthday(string value)
        {
            string v = value.Trim();
            if (v.Length == 0)
            {
                return null;
            }

            string[] formats =
            {
                "yyyy-MM-dd",
                "yyyyMMdd",
                "yyyy-MM-ddTHH:mm:ssZ",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyyMMddTHHmmssZ",
                "yyyyMMddTHHmmss",
            };

            foreach (string fmt in formats)
            {
                if (DateTime.TryParseExact(v, fmt, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }
            }

            if (DateTime.TryParse(v, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime general))
            {
                return general;
            }

            return null;
        }

        private static DateTimeOffset? ParseRevision(string value)
        {
            string v = value.Trim();
            if (v.Length == 0)
            {
                return null;
            }

            string[] formats =
            {
                "yyyy-MM-ddTHH:mm:ssZ",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyyMMddTHHmmssZ",
                "yyyyMMddTHHmmss",
                "yyyy-MM-dd",
                "yyyyMMdd",
            };

            foreach (string fmt in formats)
            {
                if (DateTimeOffset.TryParseExact(v, fmt, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset result))
                {
                    return result;
                }
            }

            if (DateTimeOffset.TryParse(v, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset general))
            {
                return general;
            }

            return null;
        }

        private static VCardClassification? ParseClassification(string value)
        {
            string v = value.Trim().ToUpperInvariant();
            switch (v)
            {
                case "PUBLIC":
                    return VCardClassification.Public;
                case "PRIVATE":
                    return VCardClassification.Private;
                case "CONFIDENTIAL":
                    return VCardClassification.Confidential;
                default:
                    return null;
            }
        }

        private static (byte[]? data, string? mediaType) ParsePhoto(VCardProperty property)
        {
            string value = property.Value;

            // vCard 4.0 data URI: data:image/jpeg;base64,<base64>
            if (value.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                int comma = value.IndexOf(',');
                if (comma < 0)
                {
                    return (null, null);
                }

                string header = value.Substring(5, comma - 5);
                string base64Data = value.Substring(comma + 1);

                string mediaType = "image/jpeg";
                int semi = header.IndexOf(';');
                if (semi >= 0)
                {
                    mediaType = header.Substring(0, semi);
                }
                else if (header.Length > 0)
                {
                    mediaType = header;
                }

                return (Base64.Decode(base64Data), mediaType);
            }

            // vCard 2.1/3.0: ENCODING=base64 or ENCODING=b
            string? encoding = GetParameterValue(property.Parameters, "ENCODING");
            if (encoding != null &&
                (encoding.Equals("base64", StringComparison.OrdinalIgnoreCase) ||
                 encoding.Equals("b", StringComparison.OrdinalIgnoreCase)))
            {
                string? type = GetParameterValue(property.Parameters, "TYPE");
                string? mediaType = type != null ? ToImageMediaType(type) : "image/jpeg";
                return (Base64.Decode(value), mediaType);
            }

            return (null, null);
        }

        private static VCardAddress? ParseAddress(VCardProperty property)
        {
            string[] parts = VCardPropertyParser.SplitStructured(property.Value, ';');
            string? poBox = GetOrNull(parts, 0);
            string? extended = GetOrNull(parts, 1);
            string? street = GetOrNull(parts, 2);
            string? locality = GetOrNull(parts, 3);
            string? region = GetOrNull(parts, 4);
            string? postalCode = GetOrNull(parts, 5);
            string? country = GetOrNull(parts, 6);

            var types = new List<VCardAddressType>();
            bool isPreferred = false;
            foreach (string t in VCardPropertyParser.GetTypeValues(property.Parameters))
            {
                string lower = t.ToLowerInvariant();
                if (lower == "pref")
                {
                    isPreferred = true;
                    continue;
                }

                VCardAddressType? at = MapAddressType(lower);
                if (at.HasValue)
                {
                    types.Add(at.Value);
                }
            }

            string? label = GetParameterValue(property.Parameters, "LABEL");
            if (label != null)
            {
                label = Unescape(label);
            }

            return new VCardAddress(
                poBox != null ? Unescape(poBox) : null,
                extended != null ? Unescape(extended) : null,
                street != null ? Unescape(street) : null,
                locality != null ? Unescape(locality) : null,
                region != null ? Unescape(region) : null,
                postalCode != null ? Unescape(postalCode) : null,
                country != null ? Unescape(country) : null,
                label,
                types,
                isPreferred);
        }

        private static VCardPhoneNumber? ParsePhone(VCardProperty property)
        {
            string number = Unescape(property.Value);

            // vCard 4: TEL;VALUE=uri:tel:+1-555-0100 (RFC 3966); the number is what is after the scheme
            if (number.StartsWith("tel:", StringComparison.OrdinalIgnoreCase))
            {
                number = number.Substring(4);
            }

            if (number.Length == 0)
            {
                return null;
            }

            var types = new List<VCardPhoneType>();
            bool isPreferred = false;
            foreach (string t in VCardPropertyParser.GetTypeValues(property.Parameters))
            {
                string lower = t.ToLowerInvariant();
                if (lower == "pref")
                {
                    isPreferred = true;
                    continue;
                }

                VCardPhoneType? pt = MapPhoneType(lower);
                if (pt.HasValue)
                {
                    types.Add(pt.Value);
                }
            }

            return new VCardPhoneNumber(number, types, isPreferred);
        }

        private static VCardEmail? ParseEmail(VCardProperty property)
        {
            string address = Unescape(property.Value);
            if (address.Length == 0)
            {
                return null;
            }

            var types = new List<VCardEmailType>();
            bool isPreferred = false;
            foreach (string t in VCardPropertyParser.GetTypeValues(property.Parameters))
            {
                string lower = t.ToLowerInvariant();
                if (lower == "pref")
                {
                    isPreferred = true;
                    continue;
                }

                VCardEmailType? et = MapEmailType(lower);
                if (et.HasValue)
                {
                    types.Add(et.Value);
                }
            }

            if (types.Count == 0)
            {
                types.Add(VCardEmailType.Internet);
            }

            return new VCardEmail(address, types, isPreferred);
        }

        private static VCardAddressType? MapAddressType(string value)
        {
            switch (value)
            {
                case "dom":
                    return VCardAddressType.Domestic;
                case "intl":
                    return VCardAddressType.International;
                case "postal":
                    return VCardAddressType.Postal;
                case "parcel":
                    return VCardAddressType.Parcel;
                case "home":
                    return VCardAddressType.Home;
                case "work":
                    return VCardAddressType.Work;
                default:
                    return null;
            }
        }

        private static VCardPhoneType? MapPhoneType(string value)
        {
            switch (value)
            {
                case "home":
                    return VCardPhoneType.Home;
                case "work":
                    return VCardPhoneType.Work;
                case "voice":
                    return VCardPhoneType.Voice;
                case "fax":
                    return VCardPhoneType.Fax;
                case "msg":
                    return VCardPhoneType.Msg;
                case "cell":
                    return VCardPhoneType.Cell;
                case "pager":
                    return VCardPhoneType.Pager;
                case "bbs":
                    return VCardPhoneType.BBS;
                case "modem":
                    return VCardPhoneType.Modem;
                case "car":
                    return VCardPhoneType.Car;
                case "isdn":
                    return VCardPhoneType.ISDN;
                case "video":
                    return VCardPhoneType.Video;
                case "pcs":
                    return VCardPhoneType.PCS;
                default:
                    return null;
            }
        }

        private static VCardEmailType? MapEmailType(string value)
        {
            switch (value)
            {
                case "internet":
                    return VCardEmailType.Internet;
                case "x400":
                    return VCardEmailType.X400;
                default:
                    return null;
            }
        }

        private static string? GetParameterValue(IReadOnlyList<VCardParameter> parameters, string name)
        {
            foreach (var p in parameters)
            {
                if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase) && p.Value.Length > 0)
                {
                    return p.Value;
                }
            }

            return null;
        }

        private static string ToImageMediaType(string type)
        {
            string t = type.Trim().ToUpperInvariant();
            if (t.StartsWith("IMAGE/"))
            {
                return type.Trim();
            }

            return "image/" + t.ToLowerInvariant();
        }

        private static bool IsPropertyName(string line, string name)
        {
            if (line.Length < name.Length + 1)
            {
                return false;
            }

            for (int i = 0; i < name.Length; i++)
            {
                if (char.ToUpperInvariant(line[i]) != name[i])
                {
                    return false;
                }
            }

            return line[name.Length] == ':';
        }

        private static bool IsPropertyValue(string line, string value)
        {
            int colon = line.IndexOf(':');
            if (colon < 0)
            {
                return false;
            }

            string v = line.Substring(colon + 1).Trim();
            return v.Equals(value, StringComparison.OrdinalIgnoreCase);
        }

        private static List<string> ReadAllLines(Stream stream)
        {
            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            using var lineReader = new VCardLineReader(stream, Encoding.UTF8, true);
            var lines = new List<string>();
            string? line;
            while ((line = lineReader.ReadLine()) != null)
            {
                lines.Add(line);
            }

            return lines;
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
