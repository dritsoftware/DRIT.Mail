namespace DRIT.Mail.Mapi
{
    using System;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Provides mapi contact functionality.
    /// </summary>
    public class MapiContact : MapiMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiContact"/> class.
        /// </summary>
        public MapiContact():this(new StubMapiPropertyReaderWriter())
        {
            
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiContact"/> class.
        /// </summary>
        /// <param name="mapiPropertyReaderWriter">The mapi property reader writer used by the operation.</param>
        internal MapiContact(AbstractMapiPropertyReaderWriter mapiPropertyReaderWriter)
            : this(mapiPropertyReaderWriter, mapiPropertyReaderWriter)
        {
           
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiContact"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        internal MapiContact(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        #region Contact Name Properties

        /// <summary>
        ///     Gets or sets the nickname of the contact. This property is optional.
        /// </summary>
        /// <remarks>
        ///     This property is optional.
        /// </remarks>
        public string Nickname
        {
            get
            {
                return this.GetString(Constants.PidTagNickname);
            }

            set
            {
                this.SetString(Constants.PidTagNickname, value);
            }
        }

        /// <summary>
        ///     Gets or sets the generation suffix of the contact, such as "Jr.", "Sr.", or "III".
        /// </summary>
        /// <remarks>
        ///     This property is optional.
        /// </remarks>
        public string Generation
        {
            get
            {
                return this.GetString(Constants.PidTagGeneration);
            }

            set
            {
                this.SetString(Constants.PidTagGeneration, value);
            }
        }

        /// <summary>
        ///     Gets or sets the title of the contact, such as "Mr." or "Mrs.".
        /// </summary>
        /// <remarks>
        ///     This property is optional.
        /// </remarks>
        public string DisplayNamePrefix
        {
            get
            {
                return this.GetString(Constants.PidTagDisplayNamePrefix);
            }

            set
            {
                this.SetString(Constants.PidTagDisplayNamePrefix, value);
            }
        }

        /// <summary>
        ///     Gets or sets the surname (family name) of the contact.
        /// </summary>
        /// <remarks>
        ///     This property is optional.
        /// </remarks>
        public string Surname
        {
            get
            {
                return this.GetString(Constants.PidTagSurname);
            }

            set
            {
                this.SetString(Constants.PidTagSurname, value);
            }
        }

        /// <summary>
        ///     Gets or sets the middle name(s) of the contact.
        /// </summary>
        /// <remarks>
        ///     This property is optional.
        /// </remarks>
        public string MiddleName
        {
            get
            {
                return this.GetString(Constants.PidTagMiddleName);
            }

            set
            {
                this.SetString(Constants.PidTagMiddleName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the given name (first name) of the contact (3).
        /// </summary>
        /// <remarks>
        ///     This property is optional.
        /// </remarks>
        public string GivenName
        {
            get
            {
                return this.GetString(Constants.PidTagGivenName);
            }

            set
            {
                this.SetString(Constants.PidTagGivenName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the initials of the contact. This property is optional.
        /// </summary>
        public string Initials
        {
            get
            {
                return this.GetString(Constants.PidTagInitials);
            }

            set
            {
                this.SetString(Constants.PidTagInitials, value);
            }
        }

        /// <summary>
        ///     Gets or sets the full name of the contact.
        /// </summary>
        /// <remarks>
        ///     The full name is formatted according to an implementation-dependent algorithm that
        ///     uses the values of the DisplayNamePrefix, GivenName, MiddleName, Surname,
        ///     and Generation properties.
        ///     <para>
        ///         Reference: MS-OXOCNTC 2.2.1.1.8 PidTagDisplayName Property
        ///     </para>
        /// </remarks>
        public override string DisplayName
        {
            get
            {
                return this.GetString(Constants.PidTagDisplayName);
            }

            set
            {
                this.SetString(Constants.PidTagDisplayName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the phonetic pronunciation of the contact's (3) given name.
        /// </summary>
        /// <remarks>
        ///     This property is optional.
        /// </remarks>
        public string YomiFirstName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidYomiFirstName);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidYomiFirstName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the phonetic pronunciation of the contact's (3) surname.
        /// </summary>
        /// <remarks>
        ///     This property is optional.
        /// </remarks>
        public string YomiLastName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidYomiLastName);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidYomiLastName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name under which to file this contact when displaying a list of contacts.
        /// </summary>
        public string FileUnder
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidFileUnder);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidFileUnder, value);
            }
        }

        /// <summary>
        ///     Gets or sets how to format the value of the PidLidFileUnder property (section 2.2.1.1.11) by using the values of
        ///     other Contact Name properties.
        /// </summary>
        /// <remarks>
        ///     
        /// </remarks>
        public int? FileUnderId
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Address, Constants.PidLidFileUnderId);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Address, Constants.PidLidFileUnderId, value.Value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of possible values for the FileUnderId property.
        ///     Each value in this multivalue property MUST be one of the allowed values for the FileUnderId property.
        /// </summary>
        /// <remarks>
        ///     The FileUnderList property is set by the client, but it is never used by either the client or the server.
        ///     This property is optional.
        /// </remarks>
        public int[] FileUnderList
        {
            get
            {
                return this.GetMultipleInteger32(PropertySetIdentifier.Address, Constants.PidLidFileUnderList);
            }

            set
            {
                this.SetMultipleInteger32(PropertySetIdentifier.Address, Constants.PidLidFileUnderList, value);
            }
        }

        #endregion

        #region Electronic Address Properties

        #region Email1

        /// <summary>
        ///     Gets or sets the user-readable display name for the email address of the contact.
        /// </summary>
        public string Email1DisplayName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail1DisplayName);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail1DisplayName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the address type of the electronic address for the contact
        /// </summary>
        /// <remarks>
        ///     If one of these properties is present, the property value MUST be a valid address type.
        ///     Address types commonly used by the client and server are "SMTP" and "EX".
        /// </remarks>
        public string Email1AddressType
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail1AddressType);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail1AddressType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the email address of the contact.
        /// </summary>
        /// <remarks>
        ///     The format of an email address is determined by its address type.
        ///     Therefore, the values of these properties MUST be appropriate for the address types specified for these email
        ///     addresses.
        /// </remarks>
        public string Email1EmailAddress
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail1EmailAddress);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail1EmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Simple Mail Transfer Protocol (SMTP) email address corresponding to the email address specified
        ///     insection 2.2.1.2.3 for the Contact object.
        /// </summary>
        public string Email1OriginalDisplayName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail1OriginalDisplayName);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail1OriginalDisplayName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the EntryID of the object corresponding to this electronic address.
        ///     It MUST be either a one-off EntryID for this electronic address or a valid Address Book object EntryID.
        /// </summary>
        public byte[] Email1OriginalEntryId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Address, Constants.PidLidEmail1OriginalEntryId);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Address, Constants.PidLidEmail1OriginalEntryId, value);
            }
        }

        #endregion

        #region Email2

        /// <summary>
        /// Gets or sets the email2 display name value.
        /// </summary>
        public string Email2DisplayName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail2DisplayName);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail2DisplayName, value);
            }
        }

        /// <summary>
        /// Gets or sets the email2 address type value.
        /// </summary>
        public string Email2AddressType
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail2AddressType);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail2AddressType, value);
            }
        }

        /// <summary>
        /// Gets or sets the email2 email address value.
        /// </summary>
        public string Email2EmailAddress
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail2EmailAddress);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail2EmailAddress, value);
            }
        }

        /// <summary>
        /// Gets or sets the email2 original display name value.
        /// </summary>
        public string Email2OriginalDisplayName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail2OriginalDisplayName);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail2OriginalDisplayName, value);
            }
        }

        /// <summary>
        /// Gets or sets the email2 original entry id value.
        /// </summary>
        public byte[] Email2OriginalEntryId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Address, Constants.PidLidEmail2OriginalEntryId);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Address, Constants.PidLidEmail2OriginalEntryId, value);
            }
        }

        #endregion

        #region Email3

        /// <summary>
        /// Gets or sets the email3 display name value.
        /// </summary>
        public string Email3DisplayName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail3DisplayName);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail3DisplayName, value);
            }
        }

        /// <summary>
        /// Gets or sets the email3 address type value.
        /// </summary>
        public string Email3AddressType
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail3AddressType);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail3AddressType, value);
            }
        }

        /// <summary>
        /// Gets or sets the email3 email address value.
        /// </summary>
        public string Email3EmailAddress
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail3EmailAddress);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail3EmailAddress, value);
            }
        }

        /// <summary>
        /// Gets or sets the email3 original display name value.
        /// </summary>
        public string Email3OriginalDisplayName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidEmail3OriginalDisplayName);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidEmail3OriginalDisplayName, value);
            }
        }

        /// <summary>
        /// Gets or sets the email3 original entry id value.
        /// </summary>
        public byte[] Email3OriginalEntryId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Address, Constants.PidLidEmail3OriginalEntryId);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Address, Constants.PidLidEmail3OriginalEntryId, value);
            }
        }

        #endregion

        /// <summary>
        ///     Gets or sets the primary fax number for the contact.
        /// </summary>
        public string PrimaryFaxNumber
        {
            get
            {
                return this.GetString(Constants.PidTagPrimaryFaxNumber);
            }
            set
            {
                this.SetString(Constants.PidTagPrimaryFaxNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the business fax number for the contact.
        /// </summary>
        public string BusinessFaxNumber
        {
            get
            {
                return this.GetString(Constants.PidTagBusinessFaxNumber);
            }

            set
            {
                this.SetString(Constants.PidTagBusinessFaxNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the home fax number for the contact.
        /// </summary>
        public string HomeFaxNumber
        {
            get
            {
                return this.GetString(Constants.PidTagHomeFaxNumber);
            }

            set
            {
                this.SetString(Constants.PidTagHomeFaxNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the address type of the electronic address for the contact. If present, MUST be set to "FAX".
        /// </summary>
        public string Fax1AddressType
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidFax1AddressType);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidFax1AddressType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the address type of the electronic address for the contact. If present, MUST be set to "FAX".
        /// </summary>
        /// <summary>
        /// </summary>
        public string Fax2AddressType
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidFax2AddressType);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidFax2AddressType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the address type of the electronic address for the contact. If present, MUST be set to "FAX".
        /// </summary>
        public string Fax3AddressType
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidFax3AddressType);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidFax3AddressType, value);
            }
        }

        /// <summary>
        ///     Gets or sets a user-friendly combination of the display name and the corresponding fax number for the contact.
        /// </summary>
        /// <remarks>
        ///     If present, SHOULD each contain a user-readable display name, followed by the "@" character, followed by a fax
        ///     number.
        /// </remarks>
        public string Fax1EmailAddress
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidFax1EmailAddress);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidFax1EmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets a user-friendly combination of the display name and the corresponding fax number for the contact.
        /// </summary>
        /// <remarks>
        ///     If present, SHOULD each contain a user-readable display name, followed by the "@" character, followed by a fax
        ///     number.
        /// </remarks>
        /// <summary>
        /// </summary>
        public string Fax2EmailAddress
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidFax2EmailAddress);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidFax2EmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets a user-friendly combination of the display name and the corresponding fax number for the contact.
        /// </summary>
        /// <remarks>
        ///     If present, SHOULD each contain a user-readable display name, followed by the "@" character, followed by a fax
        ///     number.
        /// </remarks>
        /// <summary>
        /// </summary>
        public string Fax3EmailAddress
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidFax3EmailAddress);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidFax3EmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets the normalized subject for the contact.
        /// </summary>
        public string Fax1OriginalDisplayName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidFax1OriginalDisplayName);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidFax1OriginalDisplayName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the normalized subject for the contact.
        /// </summary>
        public string Fax2OriginalDisplayName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidFax2OriginalDisplayName);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidFax2OriginalDisplayName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the normalized subject for the contact.
        /// </summary>
        public string Fax3OriginalDisplayName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidFax3OriginalDisplayName);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidFax3OriginalDisplayName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the one-off EntryID corresponding to this fax address.
        /// </summary>
        public byte[] Fax1OriginalEntryId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Address, Constants.PidLidFax1OriginalEntryId);
            }
            set
            {
                this.SetBinary(PropertySetIdentifier.Address, Constants.PidLidFax1OriginalEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the one-off EntryID corresponding to this fax address.
        /// </summary>
        public byte[] Fax2OriginalEntryId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Address, Constants.PidLidFax2OriginalEntryId);
            }
            set
            {
                this.SetBinary(PropertySetIdentifier.Address, Constants.PidLidFax2OriginalEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the one-off EntryID corresponding to this fax address.
        /// </summary>
        public byte[] Fax3OriginalEntryId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Address, Constants.PidLidFax3OriginalEntryId);
            }
            set
            {
                this.SetBinary(PropertySetIdentifier.Address, Constants.PidLidFax3OriginalEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets which Electronic Address properties are set on the Contact object.
        /// </summary>
        /// <remarks>
        ///     Each PtypInteger32 value in this property MUST be unique in the property and MUST be set to one of the values in
        ///     the following
        ///     table. If this property is set, the PidLidAddressBookProviderArrayType property (section
        ///     2.2.1.2.12) MUST also be set. These two properties MUST be kept synchronized with each other.
        /// </remarks>
        public int[] AddressBookProviderEmailList
        {
            get
            {
                return this.GetMultipleInteger32(
                    PropertySetIdentifier.Address,
                    Constants.PidLidAddressBookProviderEmailList);
            }

            set
            {
                this.SetMultipleInteger32(
                    PropertySetIdentifier.Address,
                    Constants.PidLidAddressBookProviderEmailList,
                    value);
            }
        }

        /// <summary>
        ///     Gets the state of the contact's electronic addresses and represents a set of bit flags.
        /// </summary>
        /// <remarks>
        ///     The value of the AddressBookProviderArrayType property MUST be a combination of flags that specify the
        ///     state of the Contact object. Individual flags are specified in the following table. If this property is
        ///     set, the AddressBookProviderEmailList property MUST be set as well.
        ///     These two properties MUST be kept in sync with each other.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Bit</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Email1 is defined for the contact.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>Email2 is defined for the contact.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>Email3 is defined for the contact.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000008</term>
        ///             <description>Business Fax is defined for the contact.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000010</term>
        ///             <description>Home Fax is defined for the contact.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000020</term>
        ///             <description>Primary Fax is defined for the contact.</description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public int? AddressBookProviderArrayType
        {
            get
            {
                return this.GetNullableInteger32(
                    PropertySetIdentifier.Address,
                    Constants.PidLidAddressBookProviderArrayType);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Address,
                    Constants.PidLidAddressBookProviderArrayType,value);
            }
        }

        #endregion

        #region Physical Address Properties

        #region Home

        /// <summary>
        ///     Gets or sets the street portion of the contact's Home Address.
        ///     These properties can also be used to store the post office box part of the address, if it exists.
        /// </summary>
        public string HomeAddressStreet
        {
            get
            {
                return this.GetString(Constants.PidTagHomeAddressStreet);
            }
            set
            {
                this.SetString(Constants.PidTagHomeAddressStreet, value);
            }
        }

        /// <summary>
        ///     Gets or sets the city or locality portion of the contact's (3) Home Address.
        /// </summary>
        public string HomeAddressCity
        {
            get
            {
                return this.GetString(Constants.PidTagHomeAddressCity);
            }
            set
            {
                this.SetString(Constants.PidTagHomeAddressCity, value);
            }
        }

        /// <summary>
        ///     Gets or sets the state or province portion of the contact's Home Address.
        /// </summary>
        public string HomeAddressStateOrProvince
        {
            get
            {
                return this.GetString(Constants.PidTagHomeAddressStateOrProvince);
            }
            set
            {
                this.SetString(Constants.PidTagHomeAddressStateOrProvince, value);
            }
        }

        /// <summary>
        ///     Gets or sets the postal code (ZIP code) portion of the contact's Home Address.
        /// </summary>
        public string HomeAddressPostalCode
        {
            get
            {
                return this.GetString(Constants.PidTagHomeAddressPostalCode);
            }
            set
            {
                this.SetString(Constants.PidTagHomeAddressPostalCode, value);
            }
        }

        /// <summary>
        ///     Gets or sets the country or region portion of the contact's Home Address.
        /// </summary>
        public string HomeAddressCountry
        {
            get
            {
                return this.GetString(Constants.PidTagHomeAddressCountry);
            }
            set
            {
                this.SetString(Constants.PidTagHomeAddressCountry, value);
            }
        }

        /// <summary>
        ///     Gets or sets the country/region code portion of the contact's Home Address.
        /// </summary>
        public string HomeAddressCountryCode
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidHomeAddressCountryCode);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidHomeAddressCountryCode, value);
            }
        }

        /// <summary>
        ///     Gets or sets the post office box portion of the contact's Home Address.
        /// </summary>
        /// <remarks>
        ///     The client and the server do not use these properties when
        ///     generating the full address or when parsing the full address into components. Instead, they place
        ///     the post office box data as part of the street address.
        /// </remarks>
        public string HomeAddressPostOfficeBox
        {
            get
            {
                return this.GetString(Constants.PidTagHomeAddressPostOfficeBox);
            }
            set
            {
                this.SetString(Constants.PidTagHomeAddressPostOfficeBox, value);
            }
        }

        /// <summary>
        ///     Gets or sets the complete address of the contact's Home Address.
        /// </summary>
        public string HomeAddress
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidHomeAddress);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidHomeAddress, value);
            }
        }

        #endregion

        #region Work

        /// <summary>
        ///     Gets or sets the street portion of the contact's Work Address.
        ///     These properties can also be used to store the post office box part of the address, if it exists.
        /// </summary>
        public string WorkAddressStreet
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressStreet);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressStreet, value);
            }
        }

        /// <summary>
        ///     Gets or sets the city or locality portion of the contact's Work Address.
        /// </summary>
        public string WorkAddressCity
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressCity);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressCity, value);
            }
        }

        /// <summary>
        ///     Gets or sets the state or province portion of the contact's Work Address.
        /// </summary>
        public string WorkAddressState
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressState);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressState, value);
            }
        }

        /// <summary>
        ///     Gets or sets the postal code (ZIP code) portion of the contact's Work Address.
        /// </summary>
        public string WorkAddressPostalCode
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressPostalCode);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressPostalCode, value);
            }
        }

        /// <summary>
        ///     Gets or sets the country or region portion of the contact's Work Address.
        /// </summary>
        public string WorkAddressCountry
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressCountry);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressCountry, value);
            }
        }

        /// <summary>
        ///     Gets or sets the country/region code portion of the contact's Work Address.
        /// </summary>
        public string WorkAddressCountryCode
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressCountryCode);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressCountryCode, value);
            }
        }

        /// <summary>
        ///     Gets or sets the post office box portion of the contact's Work Address.
        /// </summary>
        /// <remarks>
        ///     The client and the server do not use these properties when
        ///     generating the full address or when parsing the full address into components. Instead, they place
        ///     the post office box data as part of the street address.
        /// </remarks>
        public string WorkAddressPostOfficeBox
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressPostOfficeBox);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddressPostOfficeBox, value);
            }
        }

        /// <summary>
        ///     Gets or sets the complete address of the contact's Work Address.
        /// </summary>
        public string WorkAddress
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddress);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidWorkAddress, value);
            }
        }

        #endregion

        #region Other

        /// <summary>
        ///     Gets or sets the street portion of the contact's Other Address.
        ///     These properties can also be used to store the post office box part of the address, if it exists.
        /// </summary>
        public string OtherAddressStreet
        {
            get
            {
                return this.GetString(Constants.PidTagOtherAddressStreet);
            }
            set
            {
                this.SetString(Constants.PidTagOtherAddressStreet, value);
            }
        }

        /// <summary>
        ///     Gets or sets the city or locality portion of the contact's Other Address.
        /// </summary>
        public string OtherAddressCity
        {
            get
            {
                return this.GetString(Constants.PidTagOtherAddressCity);
            }
            set
            {
                this.SetString(Constants.PidTagOtherAddressCity, value);
            }
        }

        /// <summary>
        ///     Gets or sets the state or province portion of the contact's Other Address.
        /// </summary>
        public string OtherAddressStateOrProvince
        {
            get
            {
                return this.GetString(Constants.PidTagOtherAddressStateOrProvince);
            }
            set
            {
                this.SetString(Constants.PidTagOtherAddressStateOrProvince, value);
            }
        }

        /// <summary>
        ///     Gets or sets the postal code (ZIP code) portion of the contact's Other Address.
        /// </summary>
        public string OtherAddressPostalCode
        {
            get
            {
                return this.GetString(Constants.PidTagOtherAddressPostalCode);
            }
            set
            {
                this.SetString(Constants.PidTagOtherAddressPostalCode, value);
            }
        }

        /// <summary>
        ///     Gets or sets the country or region portion of the contact's Other Address.
        /// </summary>
        public string OtherAddressCountry
        {
            get
            {
                return this.GetString(Constants.PidTagOtherAddressCountry);
            }
            set
            {
                this.SetString(Constants.PidTagOtherAddressCountry, value);
            }
        }

        /// <summary>
        ///     Gets or sets the country/region code portion of the contact's Other Address.
        /// </summary>
        public string OtherAddressCountryCode
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidOtherAddressCountryCode);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidOtherAddressCountryCode, value);
            }
        }

        /// <summary>
        ///     Gets or sets the post office box portion of the contact's Other Address.
        /// </summary>
        /// <remarks>
        ///     The client and the server do not use these properties when
        ///     generating the full address or when parsing the full address into components. Instead, they place
        ///     the post office box data as part of the street address.
        /// </remarks>
        public string OtherAddressPostOfficeBox
        {
            get
            {
                return this.GetString(Constants.PidTagOtherAddressPostOfficeBox);
            }
            set
            {
                this.SetString(Constants.PidTagOtherAddressPostOfficeBox, value);
            }
        }

        /// <summary>
        ///     Gets or sets the complete address of the contact's Other Address.
        /// </summary>
        public string OtherAddress
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidOtherAddress);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidOtherAddress, value);
            }
        }

        #endregion

        #region Mailing

        /// <summary>
        ///     Gets or sets the street portion of the contact's Mailing Address.
        ///     These properties can also be used to store the post office box part of the address, if it exists.
        /// </summary>
        public string StreetAddress
        {
            get
            {
                return this.GetString(Constants.PidTagStreetAddress);
            }
            set
            {
                this.SetString(Constants.PidTagStreetAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets the city or locality portion of the contact's Mailing Address.
        /// </summary>
        public string Locality
        {
            get
            {
                return this.GetString(Constants.PidTagLocality);
            }
            set
            {
                this.SetString(Constants.PidTagLocality, value);
            }
        }

        /// <summary>
        ///     Gets or sets the state or province portion of the contact's Mailing Address.
        /// </summary>
        public string StateOrProvince
        {
            get
            {
                return this.GetString(Constants.PidTagStateOrProvince);
            }
            set
            {
                this.SetString(Constants.PidTagStateOrProvince, value);
            }
        }

        /// <summary>
        ///     Gets or sets the postal code (ZIP code) portion of the contact's Mailing Address.
        /// </summary>
        public string PostalCode
        {
            get
            {
                return this.GetString(Constants.PidTagPostalCode);
            }
            set
            {
                this.SetString(Constants.PidTagPostalCode, value);
            }
        }

        /// <summary>
        ///     Gets or sets the country or region portion of the contact's Mailing Address.
        /// </summary>
        public string Country
        {
            get
            {
                return this.GetString(Constants.PidTagCountry);
            }

            set
            {
                this.SetString(Constants.PidTagCountry, value);
            }
        }

        /// <summary>
        ///     Gets or sets the country/region code portion of the contact's Mailing Address.
        /// </summary>
        public string AddressCountryCode
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidAddressCountryCode);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidAddressCountryCode, value);
            }
        }

        /// <summary>
        ///     Gets or sets the post office box portion of the contact's Mailing Address.
        /// </summary>
        /// <remarks>
        ///     The client and the server do not use these properties when
        ///     generating the full address or when parsing the full address into components. Instead, they place
        ///     the post office box data as part of the street address.
        /// </remarks>
        public string PostOfficeBox
        {
            get
            {
                return this.GetString(Constants.PidTagPostOfficeBox);
            }

            set
            {
                this.SetString(Constants.PidTagPostOfficeBox, value);
            }
        }

        /// <summary>
        ///     Gets or sets the complete address of the contact's Mailing Address.
        /// </summary>
        public string PostalAddress
        {
            get
            {
                return this.GetString(Constants.PidTagPostalAddress);
            }

            set
            {
                this.SetString(Constants.PidTagPostalAddress,value);
            }
        }

        /// <summary>
        ///    Gets or sets which physical address is the Mailing Address for this contact. 
        /// </summary>
        /// <remarks>
        ///      If present, the property MUST have one of thevalues specified in the following table. 
        ///      If not set, the client SHOULD assume that the value is 0x00000000.
        ///      This property is optional.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>
        ///                 No address is selected as the Mailing Address.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>The Home Address is the Mailing Address.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>The Work Address is the Mailing Address.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>The Other Address is the Mailing Address.</description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public int? PostalAddressId
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Address, Constants.PidLidPostalAddressId);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Address, Constants.PidLidPostalAddressId, value);
            }
        }
        #endregion

        #endregion

        #region Telephone Properties

        /// <summary>
        ///     Gets or sets the mail user's pager telephone number.
        /// </summary>
        public string PagerTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagPagerTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagPagerTelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets a telephone number to reach the mail user.
        /// </summary>
        public string CallbackTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagCallbackTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagCallbackTelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the primary telephone number of the mail user's place of business.
        /// </summary>
        public string BusinessTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagBusinessTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagBusinessTelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the primary telephone number of the mail user's home.
        /// </summary>
        public string HomeTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagHomeTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagHomeTelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the mail user's primary telephone number.
        /// </summary>
        public string PrimaryTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagPrimaryTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagPrimaryTelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets a secondary telephone number at the mail user's place of business.
        /// </summary>
        public string Business2TelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagBusiness2TelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagBusiness2TelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the mail user's cellular telephone number.
        /// </summary>
        public string MobileTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagMobileTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagMobileTelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the mail user's radio telephone number.
        /// </summary>
        public string RadioTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagRadioTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagRadioTelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the mail user's car telephone number.
        /// </summary>
        public string CarTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagCarTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagCarTelephoneNumber, value);
            }
        }

        /// <summary>
        /// Gets or sets the other telephone number value.
        /// </summary>
        public string OtherTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagOtherTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagOtherTelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the telephone number of the mail user's administrative assistant.
        /// </summary>
        public string AssistantTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagAssistantTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagAssistantTelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets a secondary telephone number at the mail user's home.
        /// </summary>
        public string Home2TelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagHome2TelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagHome2TelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the mail user's telecommunication device for the deaf (TTY/TDD) telephone number.
        /// </summary>
        public string TelecommunicationsDeviceForDeafTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagTelecommunicationsDeviceForDeafTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagTelecommunicationsDeviceForDeafTelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the main telephone number of the mail user's company.
        /// </summary>
        public string CompanyMainTelephoneNumber
        {
            get
            {
                return this.GetString(Constants.PidTagCompanyMainTelephoneNumber);
            }
            set
            {
                this.SetString(Constants.PidTagCompanyMainTelephoneNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the mail user's telex number.
        /// </summary>
        public string TelexNumber
        {
            get
            {
                return this.GetString(Constants.PidTagTelexNumber);
            }
            set
            {
                this.SetString(Constants.PidTagTelexNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Integrated Services Digital Network (ISDN) telephone number of the mail user.
        /// </summary>
        public string IsdnNumber
        {
            get
            {
                return this.GetString(Constants.PidTagIsdnNumber);
            }
            set
            {
                this.SetString(Constants.PidTagIsdnNumber, value);
            }
        }

        #endregion

        #region Event Properties

        /// <summary>
        ///     Gets or sets the birthday of the contact, at 0:00 in the client's local time zone.
        ///     This time is then converted to and saved in Coordinated Universal Time (UTC).
        /// </summary>
        public DateTime? Birthday
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagBirthday);
            }

            set
            {
                this.SetTime(Constants.PidTagBirthday, value);
            }
        }

        /// <summary>
        ///     Gets or sets the birthday of the contact, at 0:00 in the client's local time zone. It is saved without any time
        ///     zone conversions.
        /// </summary>
        public DateTime? BirthdayLocal
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Address, Constants.PidLidBirthdayLocal);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Address, Constants.PidLidBirthdayLocal, value);
            }
        }

        /// <summary>
        ///     Gets the object EntryID of an optional Appointment object that represents the contact's birthday.
        /// </summary>
        public byte[] BirthdayEventEntryId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Address, Constants.PidLidBirthdayEventEntryId);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Address, Constants.PidLidBirthdayEventEntryId,value);
            }
        }

        /// <summary>
        ///     Gets or sets the wedding anniversary of the contact, at 0:00 in the client's local time zone.
        ///     This time is then converted to and saved in UTC.
        /// </summary>
        public DateTime? WeddingAnniversary
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagWeddingAnniversary);
            }
            set
            {
                this.SetTime(Constants.PidTagWeddingAnniversary, value);
            }
        }

        /// <summary>
        ///     Gets or sets the wedding anniversary of the contact, at 0:00 in the client's local time zone.
        ///     It is saved without any time zone conversions.
        /// </summary>
        public DateTime? WeddingAnniversaryLocal
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Address, Constants.PidLidWeddingAnniversaryLocal);
            }
            set
            {
                this.SetTime(PropertySetIdentifier.Address, Constants.PidLidWeddingAnniversaryLocal, value);
            }
        }

        /// <summary>
        ///     Gets the object EntryID of the Appointment object that represents the contact's anniversary.
        /// </summary>
        public byte[] AnniversaryEventEntryId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Address, Constants.PidLidAnniversaryEventEntryId);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Address, Constants.PidLidAnniversaryEventEntryId,value);
            }
        }

        #endregion

        #region Professional Properties

        /// <summary>
        ///     Gets or sets the job title of the contact.
        /// </summary>
        public string Title
        {
            get
            {
                return this.GetString(Constants.PidTagTitle);
            }
            set
            {
                this.SetString(Constants.PidTagTitle, value);
            }
        }

        /// <summary>
        ///     Gets or sets the company that employs the contact.
        /// </summary>
        public string CompanyName
        {
            get
            {
                return this.GetString(Constants.PidTagCompanyName);
            }
            set
            {
                this.SetString(Constants.PidTagCompanyName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the department to which the contact belongs.
        /// </summary>
        public string DepartmentName
        {
            get
            {
                return this.GetString(Constants.PidTagDepartmentName);
            }

            set
            {
                this.SetString(Constants.PidTagDepartmentName, value);
            }
        }

        /// <summary>
        ///     Not used and MUST be ignored by the server. The client MUST set this property to an empty string.
        /// </summary>
        public string Department
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidDepartment);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidDepartment, value);
            }
        }

        /// <summary>
        ///     Gets or sets the location of the office that the contact works in.
        /// </summary>
        public string OfficeLocation
        {
            get
            {
                return this.GetString(Constants.PidTagOfficeLocation);
            }

            set
            {
                this.SetString(Constants.PidTagOfficeLocation, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the contact's manager.
        /// </summary>
        public string ManagerName
        {
            get
            {
                return this.GetString(Constants.PidTagManagerName);
            }
            set
            {
                this.SetString(Constants.PidTagManagerName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the contact's assistant.
        /// </summary>
        public string Assistant
        {
            get
            {
                return this.GetString(Constants.PidTagAssistant);
            }
            set
            {
                this.SetString(Constants.PidTagAssistant, value);
            }
        }

        /// <summary>
        ///     Gets the phonetic pronunciation of the contact's company name.
        /// </summary>
        public string YomiCompanyName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidYomiCompanyName);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidYomiCompanyName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the profession of the contact.
        /// </summary>
        public string Profession
        {
            get
            {
                return this.GetString(Constants.PidTagProfession);
            }
            set
            {
                this.SetString(Constants.PidTagProfession, value);
            }
        }

        #endregion

        #region Other Contact Properties

        /// <summary>
        ///     Gets or sets a value that is equal to the value of the EntryID of the Contact object unless the Contact object is a copy of
        ///     an earlier original.
        /// </summary>
        public byte[] ReferenceEntryId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Common, Constants.PidLidReferenceEntryId);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Common, Constants.PidLidReferenceEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the hobbies of the contact.
        /// </summary>
        public string Hobbies
        {
            get
            {
                return this.GetString(Constants.PidTagHobbies);
            }

            set
            {
                this.SetString(Constants.PidTagHobbies, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the contact's spouse/partner.
        /// </summary>
        public string SpouseName
        {
            get
            {
                return this.GetString(Constants.PidTagSpouseName);
            }

            set
            {
                this.SetString(Constants.PidTagSpouseName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the language that the contact uses.
        /// </summary>
        public string Language
        {
            get
            {
                return this.GetString(Constants.PidTagLanguage);
            }

            set
            {
                this.SetString(Constants.PidTagLanguage, value);
            }
        }

        /// <summary>
        ///     Gets or sets the location of the contact. For example, this could be the building and office number of the contact.
        /// </summary>
        public string Location
        {
            get
            {
                return this.GetString(Constants.PidTagLocation);
            }

            set
            {
                this.SetString(Constants.PidTagLocation, value);
            }
        }

        /// <summary>
        ///     Gets or sets the contact's instant messaging address.
        /// </summary>
        public string InstantMessagingAddress
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidInstantMessagingAddress);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidInstantMessagingAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets an organizational ID number for the contact, such as an employee ID number.
        /// </summary>
        public string OrganizationalIdNumber
        {
            get
            {
                return this.GetString(Constants.PidTagOrganizationalIdNumber);
            }

            set
            {
                this.SetString(Constants.PidTagOrganizationalIdNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the contact's customer ID number.
        /// </summary>
        public string CustomerId
        {
            get
            {
                return this.GetString(Constants.PidTagCustomerId);
            }

            set
            {
                this.SetString(Constants.PidTagCustomerId, value);
            }
        }

        /// <summary>
        ///     Gets or sets specifies the contact's government ID number.
        /// </summary>
        public string GovernmentIdNumber
        {
            get
            {
                return this.GetString(Constants.PidTagGovernmentIdNumber);
            }

            set
            {
                this.SetString(Constants.PidTagGovernmentIdNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets a Uniform Resource Locator (URL) path from which a client can retrieve free/busy status information
        ///     for the contact (3) as an iCalendar file, as specified in [MS-OXCICAL].
        /// </summary>
        public string FreeBusyLocation
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidFreeBusyLocation);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidFreeBusyLocation, value);
            }
        }

        /// <summary>
        ///     Gets or sets the account name of the contact.
        /// </summary>
        public string Account
        {
            get
            {
                return this.GetString(Constants.PidTagAccount);
            }
            set
            {
                this.SetString(Constants.PidTagAccount, value);
            }
        }

        /// <summary>
        ///     Gets or sets the contact's business web page URL.
        /// </summary>
        /// <remarks>
        ///     The value of this property, if present, SHOULD be the same as the value of the
        ///     PidTagBusinessHomePage property (section 2.2.1.10.14).
        ///     This property is optional.
        /// </remarks>
        public string Html
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidHtml);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidHtml, value);
            }
        }

        /// <summary>
        ///     Gets or sets the contact's personal web page URL.
        /// </summary>
        public string PersonalHomePage
        {
            get
            {
                return this.GetString(Constants.PidTagPersonalHomePage);
            }
            set
            {
                this.SetString(Constants.PidTagPersonalHomePage, value);
            }
        }

        /// <summary>
        ///     Gets or sets the contact's (3) business Web page URL.
        /// </summary>
        /// <remarks>
        ///     The value of this property, if present, SHOULD be the same as the value of the PidLidHtml property (section
        ///     2.2.1.10.12).
        ///     This property is optional.
        /// </remarks>
        public string BusinessHomePage
        {
            get
            {
                return this.GetString(Constants.PidTagBusinessHomePage);
            }
            set
            {
                this.SetString(Constants.PidTagBusinessHomePage, value);
            }
        }

        /// <summary>
        ///     Gets or sets the contact's File Transfer Protocol (FTP) URL.
        ///     FTP is a protocol used to transfer data, as specified in [RFC959].
        /// </summary>
        public string FtpSite
        {
            get
            {
                return this.GetString(Constants.PidTagFtpSite);
            }
            set
            {
                this.SetString(Constants.PidTagFtpSite, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the network to which the contact's computer is connected.
        /// </summary>
        public string ComputerNetworkName
        {
            get
            {
                return this.GetString(Constants.PidTagComputerNetworkName);
            }
            set
            {
                this.SetString(Constants.PidTagComputerNetworkName, value);
            }
        }

        /// <summary>
        ///     Gets the names of the contact's children.
        /// </summary>
        public string[] ChildrensNames
        {
            get
            {
                return this.GetMultipleString(Constants.PidTagChildrensNames);
            }

            set
            {
                this.SetMultipleString(Constants.PidTagChildrensNames,value);
            }
        }

        /// <summary>
        ///     Gets or sets the character set used for this Contact object.
        /// </summary>
        public int? ContactCharacterSet
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Address, Constants.PidLidContactCharacterSet);
            }
            set
            {
                this.SetInteger32(PropertySetIdentifier.Address, Constants.PidLidContactCharacterSet, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether to create a Journal object for each action associated with this Contact object.
        /// </summary>
        public bool? AutoLog
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Address, Constants.PidLidAutoLog);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Address, Constants.PidLidAutoLog, value);
            }
        }

        /// <summary>
        ///     Gets or sets the gender of the contact.
        /// </summary>
        /// <remarks>
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x0000</term>
        ///             <description>The contact's gender is unspecified.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x0001</term>
        ///             <description>The contact is female.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x0002</term>
        ///             <description>The contact is male.</description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public short? Gender
        {
            get
            {
                return this.GetNullableInteger16(Constants.PidTagGender);
            }

            set
            {
                this.SetInteger16(Constants.PidTagGender, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the person who referred this contact to the user.
        /// </summary>
        public string ReferredByName
        {
            get
            {
                return this.GetString(Constants.PidTagReferredByName);
            }

            set
            {
                this.SetString(Constants.PidTagReferredByName, value);
            }
        }

        /// <summary>
        ///     Gets a value that can be used to help display the contact information.
        ///     If present, the property MUST have six entries, each corresponding to a visible field in the client's user
        ///     interface.
        /// </summary>
        /// <remarks>
        ///     <list type="table">
        ///         <listheader>
        ///             <term>The value MUST be one of the following</term>
        ///             <term>Meaning</term>
        ///             <term>One-based index into the multivalueproperty</term>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <term>The client SHOULD display the contact's (3) Home Address.</term>
        ///             <term>1</term>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002 or 0x00000000</term>
        ///             <term>The client SHOULD display the contact's (3) Work Address.</term>
        ///             <term>1</term>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <term>The client SHOULD display the contact's (3) Other Address.</term>
        ///             <term>1</term>
        ///         </item>
        ///         <item>
        ///             <term>0x00008080</term>
        ///             <term>The client SHOULD display Email1.</term>
        ///             <term>2</term>
        ///         </item>
        ///         <item>
        ///             <term>0x00008090</term>
        ///             <term>The client SHOULD displayEmail2.</term>
        ///             <term>2</term>
        ///         </item>
        ///         <item>
        ///             <term>0x000080A0</term>
        ///             <term>The client SHOULD display Email3.</term>
        ///             <term>2</term>
        ///         </item>
        ///         <item>
        ///             <term>Property ID of any of the Telephone properties or of any of the fax numbers.</term>
        ///             <term>The client SHOULD display the corresponding property.</term>
        ///             <term>3, 4, 5, 6</term>
        ///         </item>
        ///     </list>
        /// </remarks>
        public int[] ContactItemData
        {
            get
            {
                return this.GetMultipleInteger32(PropertySetIdentifier.Address, Constants.PidLidContactItemData);
            }

            set
            {
                this.SetMultipleInteger32(PropertySetIdentifier.Address, Constants.PidLidContactItemData, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of certificates for the contact.
        /// </summary>
        /// <remarks>
        ///     The format and semantics of this property are specified in [MS-OXOABK].
        /// </remarks>
        public byte[][] UserX509Certificate
        {
            get
            {
                return this.MapiPropertyReader.GetMultipleBinary(Constants.PidTagUserX509Certificate);
            }

            set
            {
                this.SetMultipleBinary(Constants.PidTagUserX509Certificate, value);
            }
        }

        /// <summary>
        ///     Gets or sets the billing information for the contact.
        /// </summary>
        public string Billing
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidBilling);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidBilling, value);
            }
        }

        #endregion

        #region Business Card Properties

        /// <summary>
        ///     Gets or sets the user-customization details for displaying a contact as a business card.
        /// </summary>
        public byte[] BusinessCardDisplayDefinition
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Address, Constants.PidLidBusinessCardDisplayDefinition);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Address, Constants.PidLidBusinessCardDisplayDefinition, value);
            }
        }

        /// <summary>
        ///     Gets or sets the image to be used on a business card, whose value MUST be either a Portable Network Graphics (PNG)
        ///     or Joint Photographic Experts Group (JPEG) stream.
        /// </summary>
        /// <remarks>
        ///     This property SHOULD be used in
        ///     conjunction with the PidLidBusinessCardDisplayDefinition property (section 2.2.1.7.1) as
        ///     follows: the PidLidBusinessCardCardPicture property SHOULD NOT be present on a Contact
        ///     object if the PidLidBusinessCardDisplayDefinition property is not present. This property also
        ///     SHOULD NOT be present if the data in the PidLidBusinessCardDisplayDefinition property does
        ///     not require a card image.
        /// </remarks>
        public byte[] BusinessCardCardPicture
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Address, Constants.PidLidBusinessCardCardPicture);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Address, Constants.PidLidBusinessCardCardPicture, value);
            }
        }

        /// <summary>
        ///     Gets or sets the custom text 1 of a business card representation of a Contact object.
        /// </summary>
        public string ContactUserField1
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidContactUserField1);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidContactUserField1, value);
            }
        }

        /// <summary>
        ///     Gets or sets the custom text 2 of a business card representation of a Contact object.
        /// </summary>
        public string ContactUserField2
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidContactUserField2);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidContactUserField2, value);
            }
        }

        /// <summary>
        ///     Gets or sets the custom text 3 of a business card representation of a Contact object.
        /// </summary>
        public string ContactUserField3
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidContactUserField3);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidContactUserField3, value);
            }
        }

        /// <summary>
        ///     Gets the custom text 4 of a business card representation of a Contact object.
        /// </summary>
        public string ContactUserField4
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Address, Constants.PidLidContactUserField4);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Address, Constants.PidLidContactUserField4, value);
            }
        }

        #endregion
    }
}
