namespace DRIT.Mail.Rfc.VCard
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Builder for constructing <see cref="VCard"/> instances for writing.
    /// </summary>
    public sealed class VCardBuilder
    {
        private VCardVersion version = VCardVersion.V30;
        private string? formattedName;
        private VCardName? name;
        private readonly List<string> nicknames = new List<string>();
        private byte[]? photo;
        private string? photoMediaType;
        private DateTime? birthday;
        private readonly List<VCardAddress> addresses = new List<VCardAddress>();
        private readonly List<VCardPhoneNumber> phoneNumbers = new List<VCardPhoneNumber>();
        private readonly List<VCardEmail> emails = new List<VCardEmail>();
        private string? timeZone;
        private VCardGeo? geo;
        private string? title;
        private string? role;
        private string? organization;
        private string[] organizationalUnits = new string[0];
        private readonly List<string> categories = new List<string>();
        private string? note;
        private string? productId;
        private DateTimeOffset? revision;
        private string? uid;
        private string? url;
        private VCardClassification? classification;
        private readonly List<VCardProperty> extendedProperties = new List<VCardProperty>();

        /// <summary>
        ///     Sets the vCard version. Defaults to <see cref="VCardVersion.V30"/>.
        /// </summary>
        /// <param name="version">Specifies the version value.</param>
        public VCardBuilder Version(VCardVersion version)
        {
            this.version = version;
            return this;
        }

        /// <summary>
        ///     Sets the formatted display name (FN).
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public VCardBuilder FormattedName(string name)
        {
            this.formattedName = name;
            return this;
        }

        /// <summary>
        ///     Sets the structured name (N).
        /// </summary>
        /// <param name="family">Specifies the family value.</param>
        /// <param name="given">Specifies the given value.</param>
        /// <param name="additional">Specifies the additional value.</param>
        /// <param name="prefix">Specifies the prefix value.</param>
        /// <param name="suffix">Specifies the suffix value.</param>
        public VCardBuilder Name(string? family, string? given, string? additional = null, string? prefix = null, string? suffix = null)
        {
            this.name = new VCardName(family, given, additional, prefix, suffix);
            return this;
        }

        /// <summary>
        ///     Sets the structured name (N) from a <see cref="VCardName"/> instance.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public VCardBuilder Name(VCardName? name)
        {
            this.name = name;
            return this;
        }

        /// <summary>
        ///     Adds nicknames (NICKNAME).
        /// </summary>
        /// <param name="nicknames">Specifies the nicknames value.</param>
        public VCardBuilder Nicknames(params string[] nicknames)
        {
            this.nicknames.AddRange(nicknames);
            return this;
        }

        /// <summary>
        ///     Sets the photo (PHOTO) with the specified media type.
        /// </summary>
        /// <param name="data">The data to process.</param>
        /// <param name="mediaType">The media type used by the operation.</param>
        public VCardBuilder Photo(byte[] data, string mediaType)
        {
            this.photo = data;
            this.photoMediaType = mediaType;
            return this;
        }

        /// <summary>
        ///     Sets the birthday (BDAY).
        /// </summary>
        /// <param name="birthday">Specifies the birthday value.</param>
        public VCardBuilder Birthday(DateTime birthday)
        {
            this.birthday = birthday;
            return this;
        }

        /// <summary>
        ///     Adds a delivery address (ADR) configured by the specified callback.
        /// </summary>
        /// <param name="configure">Specifies the configure value.</param>
        public VCardBuilder Address(Action<VCardAddressBuilder> configure)
        {
            if (configure == null)
            {
                throw new ArgumentNullException(nameof(configure));
            }

            var builder = new VCardAddressBuilder();
            configure(builder);
            this.addresses.Add(builder.Build());
            return this;
        }

        /// <summary>
        ///     Adds a telephone number (TEL) with the specified types.
        /// </summary>
        /// <param name="number">Specifies the number value.</param>
        /// <param name="types">Specifies the types value.</param>
        public VCardBuilder PhoneNumber(string number, params VCardPhoneType[] types)
        {
            this.phoneNumbers.Add(new VCardPhoneNumber(number, types, false));
            return this;
        }

        /// <summary>
        ///     Adds an email address (EMAIL) with the specified types.
        /// </summary>
        /// <param name="address">Specifies the address value.</param>
        /// <param name="types">Specifies the types value.</param>
        public VCardBuilder Email(string address, params VCardEmailType[] types)
        {
            this.emails.Add(new VCardEmail(address, types, false));
            return this;
        }

        /// <summary>
        ///     Sets the timezone (TZ).
        /// </summary>
        /// <param name="timeZone">The time zone used by the operation.</param>
        public VCardBuilder TimeZone(string? timeZone)
        {
            this.timeZone = timeZone;
            return this;
        }

        /// <summary>
        ///     Sets the geographic position (GEO).
        /// </summary>
        /// <param name="latitude">Specifies the latitude value.</param>
        /// <param name="longitude">Specifies the longitude value.</param>
        public VCardBuilder Geo(double latitude, double longitude)
        {
            this.geo = new VCardGeo(latitude, longitude);
            return this;
        }

        /// <summary>
        ///     Sets the job title (TITLE).
        /// </summary>
        /// <param name="title">Specifies the title value.</param>
        public VCardBuilder Title(string? title)
        {
            this.title = title;
            return this;
        }

        /// <summary>
        ///     Sets the business role (ROLE).
        /// </summary>
        /// <param name="role">Specifies the role value.</param>
        public VCardBuilder Role(string? role)
        {
            this.role = role;
            return this;
        }

        /// <summary>
        ///     Sets the organization (ORG).
        /// </summary>
        /// <param name="organization">Specifies the organization value.</param>
        public VCardBuilder Organization(string? organization)
        {
            this.organization = organization;
            return this;
        }

        /// <summary>
        ///     Sets the organizational units (the parts of ORG after the organization name, such as the department).
        /// </summary>
        /// <param name="units">The units, from the largest to the smallest.</param>
        public VCardBuilder OrganizationalUnits(params string[] units)
        {
            this.organizationalUnits = units ?? new string[0];
            return this;
        }

        /// <summary>
        ///     Adds categories (CATEGORIES).
        /// </summary>
        /// <param name="categories">Specifies the categories value.</param>
        public VCardBuilder Categories(params string[] categories)
        {
            this.categories.AddRange(categories);
            return this;
        }

        /// <summary>
        ///     Sets the note (NOTE).
        /// </summary>
        /// <param name="note">Specifies the note value.</param>
        public VCardBuilder Note(string? note)
        {
            this.note = note;
            return this;
        }

        /// <summary>
        ///     Sets the product identifier (PRODID).
        /// </summary>
        /// <param name="productId">The product id identifier.</param>
        public VCardBuilder ProductId(string? productId)
        {
            this.productId = productId;
            return this;
        }

        /// <summary>
        ///     Sets the last revision timestamp (REV).
        /// </summary>
        /// <param name="revision">Specifies the revision value.</param>
        public VCardBuilder Revision(DateTimeOffset revision)
        {
            this.revision = revision;
            return this;
        }

        /// <summary>
        ///     Sets the unique identifier (UID).
        /// </summary>
        /// <param name="uid">The uid identifier.</param>
        public VCardBuilder Uid(string? uid)
        {
            this.uid = uid;
            return this;
        }

        /// <summary>
        ///     Sets the URL.
        /// </summary>
        /// <param name="url">Specifies the url value.</param>
        public VCardBuilder Url(string? url)
        {
            this.url = url;
            return this;
        }

        /// <summary>
        ///     Sets the classification (CLASS).
        /// </summary>
        /// <param name="classification">Specifies the classification value.</param>
        public VCardBuilder Classification(VCardClassification? classification)
        {
            this.classification = classification;
            return this;
        }

        /// <summary>
        ///     Adds an X-* extension property.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="value">The value to process.</param>
        public VCardBuilder ExtendedProperty(string name, string value)
        {
            this.extendedProperties.Add(new VCardProperty(name, value));
            return this;
        }

        /// <summary>
        ///     Builds the <see cref="VCard"/>.
        /// </summary>
        public VCard Build()
        {
            var allProperties = new List<VCardProperty>();
            allProperties.Add(new VCardProperty("VERSION", FormatVersion(this.version)));
            if (this.formattedName != null)
            {
                allProperties.Add(new VCardProperty("FN", this.formattedName));
            }

            if (this.name != null)
            {
                allProperties.Add(new VCardProperty("N", string.Empty));
            }

            allProperties.AddRange(this.extendedProperties);

            var card = new VCard(
                this.version,
                this.formattedName,
                this.name,
                this.nicknames,
                this.photo,
                this.photoMediaType,
                this.birthday,
                this.addresses,
                this.phoneNumbers,
                this.emails,
                this.timeZone,
                this.geo,
                this.title,
                this.role,
                this.organization,
                this.categories,
                this.note,
                this.productId,
                this.revision,
                this.uid,
                this.url,
                this.classification,
                this.extendedProperties,
                allProperties);
            card.OrganizationalUnits = this.organizationalUnits;
            return card;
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
    }
}
