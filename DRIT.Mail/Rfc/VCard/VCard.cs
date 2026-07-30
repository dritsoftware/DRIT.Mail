namespace DRIT.Mail.Rfc.VCard
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    ///     A vCard (RFC 6350, RFC 2426, informal 2.1). Immutable after parsing. Construct via
    ///     <see cref="VCardBuilder"/> for writing.
    /// </summary>
    public sealed class VCard
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="VCard"/> class.
        /// </summary>
        /// <param name="version">The vCard version.</param>
        /// <param name="formattedName">The formatted display name (FN), or null.</param>
        /// <param name="name">The structured name (N), or null.</param>
        /// <param name="nicknames">The nicknames (NICKNAME).</param>
        /// <param name="photo">The photo data (PHOTO), or null.</param>
        /// <param name="photoMediaType">The photo media type (e.g. <c>image/jpeg</c>), or null.</param>
        /// <param name="birthday">The birthday (BDAY), or null.</param>
        /// <param name="addresses">The delivery addresses (ADR).</param>
        /// <param name="phoneNumbers">The telephone numbers (TEL).</param>
        /// <param name="emails">The email addresses (EMAIL).</param>
        /// <param name="timeZone">The timezone (TZ), or null.</param>
        /// <param name="geo">The geographic position (GEO), or null.</param>
        /// <param name="title">The job title (TITLE), or null.</param>
        /// <param name="role">The business role (ROLE), or null.</param>
        /// <param name="organization">The organization (ORG), or null.</param>
        /// <param name="categories">The categories (CATEGORIES).</param>
        /// <param name="note">The note (NOTE), or null.</param>
        /// <param name="productId">The product identifier (PRODID), or null.</param>
        /// <param name="revision">The last revision timestamp (REV), or null.</param>
        /// <param name="uid">The unique identifier (UID), or null.</param>
        /// <param name="url">The URL (URL), or null.</param>
        /// <param name="classification">The classification (CLASS), or null.</param>
        /// <param name="extendedProperties">The X-* extension properties.</param>
        /// <param name="allProperties">All raw properties in source order.</param>
        public VCard(
            VCardVersion version,
            string? formattedName,
            VCardName? name,
            IReadOnlyList<string> nicknames,
            byte[]? photo,
            string? photoMediaType,
            DateTime? birthday,
            IReadOnlyList<VCardAddress> addresses,
            IReadOnlyList<VCardPhoneNumber> phoneNumbers,
            IReadOnlyList<VCardEmail> emails,
            string? timeZone,
            VCardGeo? geo,
            string? title,
            string? role,
            string? organization,
            IReadOnlyList<string> categories,
            string? note,
            string? productId,
            DateTimeOffset? revision,
            string? uid,
            string? url,
            VCardClassification? classification,
            IReadOnlyList<VCardProperty> extendedProperties,
            IReadOnlyList<VCardProperty> allProperties)
        {
            this.Version = version;
            this.FormattedName = formattedName;
            this.Name = name;
            this.Nicknames = nicknames;
            this.Photo = photo;
            this.PhotoMediaType = photoMediaType;
            this.Birthday = birthday;
            this.Addresses = addresses;
            this.PhoneNumbers = phoneNumbers;
            this.Emails = emails;
            this.TimeZone = timeZone;
            this.Geo = geo;
            this.Title = title;
            this.Role = role;
            this.Organization = organization;
            this.Categories = categories;
            this.Note = note;
            this.ProductId = productId;
            this.Revision = revision;
            this.Uid = uid;
            this.Url = url;
            this.Classification = classification;
            this.ExtendedProperties = extendedProperties;
            this.AllProperties = allProperties;
        }

        /// <summary>
        ///     Gets the vCard version.
        /// </summary>
        public VCardVersion Version { get; }

        /// <summary>
        ///     Gets the formatted display name (FN), or null if not specified.
        /// </summary>
        public string? FormattedName { get; }

        /// <summary>
        ///     Gets the structured name (N), or null if not specified.
        /// </summary>
        public VCardName? Name { get; }

        /// <summary>
        ///     Gets the nicknames (NICKNAME). May be empty.
        /// </summary>
        public IReadOnlyList<string> Nicknames { get; }

        /// <summary>
        ///     Gets the photo data (PHOTO), or null if not specified.
        /// </summary>
        public byte[]? Photo { get; }

        /// <summary>
        ///     Gets the photo media type (e.g. <c>image/jpeg</c>), or null if not specified.
        /// </summary>
        public string? PhotoMediaType { get; }

        /// <summary>
        ///     Gets the birthday (BDAY), or null if not specified.
        /// </summary>
        public DateTime? Birthday { get; }

        /// <summary>
        ///     Gets the delivery addresses (ADR). May be empty.
        /// </summary>
        public IReadOnlyList<VCardAddress> Addresses { get; }

        /// <summary>
        ///     Gets the telephone numbers (TEL). May be empty.
        /// </summary>
        public IReadOnlyList<VCardPhoneNumber> PhoneNumbers { get; }

        /// <summary>
        ///     Gets the email addresses (EMAIL). May be empty.
        /// </summary>
        public IReadOnlyList<VCardEmail> Emails { get; }

        /// <summary>
        ///     Gets the timezone (TZ), or null if not specified.
        /// </summary>
        public string? TimeZone { get; }

        /// <summary>
        ///     Gets the geographic position (GEO), or null if not specified.
        /// </summary>
        public VCardGeo? Geo { get; }

        /// <summary>
        ///     Gets the job title (TITLE), or null if not specified.
        /// </summary>
        public string? Title { get; }

        /// <summary>
        ///     Gets the business role (ROLE), or null if not specified.
        /// </summary>
        public string? Role { get; }

        /// <summary>
        ///     Gets the organization (ORG), or null if not specified.
        /// </summary>
        public string? Organization { get; }

        /// <summary>
        ///     Gets the categories (CATEGORIES). May be empty.
        /// </summary>
        public IReadOnlyList<string> Categories { get; }

        /// <summary>
        ///     Gets the note (NOTE), or null if not specified.
        /// </summary>
        public string? Note { get; }

        /// <summary>
        ///     Gets the product identifier (PRODID), or null if not specified.
        /// </summary>
        public string? ProductId { get; }

        /// <summary>
        ///     Gets the last revision timestamp (REV), or null if not specified.
        /// </summary>
        public DateTimeOffset? Revision { get; }

        /// <summary>
        ///     Gets the unique identifier (UID), or null if not specified.
        /// </summary>
        public string? Uid { get; }

        /// <summary>
        ///     Gets the URL, or null if not specified.
        /// </summary>
        public string? Url { get; }

        /// <summary>
        ///     Gets the classification (CLASS), or null if not specified.
        /// </summary>
        public VCardClassification? Classification { get; }

        /// <summary>
        ///     Gets the X-* extension properties. May be empty.
        /// </summary>
        public IReadOnlyList<VCardProperty> ExtendedProperties { get; }

        /// <summary>
        ///     Gets all raw properties in source order, including those covered by the typed
        ///     accessors. Use this for round-tripping or for properties not in the typed model.
        /// </summary>
        public IReadOnlyList<VCardProperty> AllProperties { get; }

        /// <summary>
        ///     Loads a single <see cref="VCard"/> from the specified file. If the file contains
        ///     multiple vCards, the first is returned.
        /// </summary>
        public static VCard Load(string fileName)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using var stream = File.OpenRead(fileName);
            return Load(stream);
        }

        /// <summary>
        ///     Loads a single <see cref="VCard"/> from the specified stream. If the stream
        ///     contains multiple vCards, the first is returned.
        /// </summary>
        public static VCard Load(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using var reader = new VCardReader(stream);
            return reader.Read();
        }

        /// <summary>
        ///     Loads all vCards from the specified stream.
        /// </summary>
        public static IReadOnlyList<VCard> LoadAll(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using var reader = new VCardReader(stream);
            return reader.ReadAll();
        }

        /// <summary>
        ///     Loads all vCards from the specified file.
        /// </summary>
        public static IReadOnlyList<VCard> LoadAll(string fileName)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using var stream = File.OpenRead(fileName);
            return LoadAll(stream);
        }

        /// <summary>
        ///     Writes this vCard to the specified stream.
        /// </summary>
        /// <param name="stream">The destination stream.</param>
        /// <param name="version">
        ///     The version to write. If null, the version of this vCard is used.
        /// </param>
        public void Write(Stream stream, VCardVersion? version = null)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using var writer = new VCardWriter(stream, true);
            writer.Write(this, version ?? this.Version);
        }

        /// <summary>
        ///     Writes this vCard to the specified file.
        /// </summary>
        /// <param name="fileName">The destination file name.</param>
        /// <param name="version">
        ///     The version to write. If null, the version of this vCard is used.
        /// </param>
        public void Write(string fileName, VCardVersion? version = null)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using var stream = File.Create(fileName);
            this.Write(stream, version);
        }
    }
}