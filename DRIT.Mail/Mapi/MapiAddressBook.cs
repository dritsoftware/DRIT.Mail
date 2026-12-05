namespace DRIT.Mail.Mapi
{
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Represents an Address Book object.
    /// </summary>
    /// <remarks>
    ///     MS-OXOABK
    /// </remarks>
    public class MapiAddressBook :AbstractMapiItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiAddressBook"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        internal MapiAddressBook(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {

        }

        /// <summary>
        ///     Gets or sets a displayable form of an Address Book object.
        /// </summary>
        /// <remarks>
        ///     When the Address Book object is a mail user, the DisplayName property is the full name of the mail user.
        ///     When the object is a distribution list, the value of the DisplayName property is the name of the distribution list that would be displayed when addressing messages to that distribution list. 
        ///     When the object is a Department object, the PidTagDisplayName property value contains the name of that department.
        ///     When the object is any other Address Book object, the value of the PidTagDisplayName property is the displayable name of that object.
        ///     <para>
        ///         MS-OXOABK 2.2.3.1 PidTagDisplayName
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
        ///     Gets or sets an entry ID that identifies an Address Book object on an NSPI server. 
        /// </summary>
        /// <remarks>
        ///     2.2.3.2 PidTagEntryId
        /// </remarks>
        public byte[] EntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagEntryId);
            }

            set
            {
                this.SetBinary(Constants.PidTagEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the EntryId property, expressed in Permanent Entry ID format. 
        /// </summary>
        /// <remarks>
        ///     2.2.3.3 PidTagTemplateid
        /// </remarks>
        public byte[] Templateid
        {
            get
            {
                return this.GetBinary(Constants.PidTagTemplateid);
            }

            set
            {
                this.SetBinary(Constants.PidTagTemplateid, value);
            }
        }

        /// <summary>
        ///     Gets or sets a unique binary-comparable identifier for an Address Book object.
        /// </summary>
        /// <remarks>
        ///     2.2.3.4 PidTagRecordKey
        /// </remarks>
        public override byte[] RecordKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagRecordKey);
            }

            set
            {
                this.SetBinary(Constants.PidTagRecordKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that is formed by concatenating the ASCII string "EX: " followed by the DN for the object converted to all uppercase, followed by a zero-byte value. This value MUST be present for all Address Book objects on an NSPI server and
        ///     MUST be in the aforementioned format.
        /// </summary>
        /// <remarks>
        ///     2.2.3.4 PidTagRecordKey
        /// </remarks>
        public override byte[] SearchKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagSearchKey);
            }

            set
            {
                this.SetBinary(Constants.PidTagSearchKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that identifies an object on an NSPI server. 
        /// </summary>
        /// <remarks>
        ///     2.2.3.6 PidTagInstanceKey
        /// </remarks>
        public byte[] InstanceKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagInstanceKey);
            }

            set
            {
                this.SetBinary(Constants.PidTagInstanceKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets a a displayable form of an Address Book object that can be rendered in the client user's own code page.
        /// </summary>
        /// <remarks>
        ///     2.2.3.7 PidTagAddressBookDisplayNamePrintable
        /// </remarks>
        public string AddressBookDisplayNamePrintable
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookDisplayNamePrintable);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookDisplayNamePrintable, value);
            }
        }

        /// <summary>
        ///     Gets or sets a displayable form of an Address Book object that can be rendered in the client user's own code page.
        /// </summary>
        /// <remarks>
        ///     2.2.3.8 PidTagTransmittableDisplayName
        /// </remarks>
        public string TransmittableDisplayName
        {
            get
            {
                return this.GetString(Constants.PidTagTransmittableDisplayName);
            }

            set
            {
                this.SetString(Constants.PidTagTransmittableDisplayName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the phonetic representation of the PidTagDisplayName property.
        /// </summary>
        /// <remarks>
        ///     2.2.3.9 PidTagAddressBookPhoneticDisplayName
        /// </remarks>
        public string AddressBookPhoneticDisplayName
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookPhoneticDisplayName);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookPhoneticDisplayName, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that specifies the type of an object.
        /// </summary>
        /// <remarks>
        ///     2.2.3.10 PidTagObjectType
        /// </remarks>
        public override int? ObjectType
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagObjectType);
            }

            set
            {
                this.SetInteger32(Constants.PidTagObjectType, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates how to display an Address Book object in a table or as an addressee on a message.
        /// </summary>
        /// <remarks>
        ///     2.2.3.11 PidTagDisplayType
        /// </remarks>
        public int? DisplayType
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagDisplayType);
            }

            set
            {
                this.SetInteger32(Constants.PidTagDisplayType, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates how to display an Address Book object  in a table or as a recipient on a message.
        /// </summary>
        /// <remarks>
        ///     2.2.3.12 PidTagDisplayTypeEx
        /// </remarks>
        public int? DisplayTypeEx
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagDisplayTypeEx);
            }

            set
            {
                this.SetInteger32(Constants.PidTagDisplayTypeEx, value);
            }
        }

        /// <summary>
        ///     Gets or sets an Address Book object's e-mail address type. 
        /// </summary>
        /// <remarks>
        ///     It MUST have the value "EX" for all objects on an NSPI server.
        ///     The AddressType property is not present on objects in an offline address book (OAB).
        ///     <para>
        ///         2.2.3.13 PidTagAddressType
        ///     </para>
        /// </remarks>
        public string AddressType
        {
            get
            {
                return this.GetString(Constants.PidTagAddressType);
            }

            set
            {
                this.SetString(Constants.PidTagAddressType, value);
            }
        }


        /// <summary>
        ///     Gets or sets an Address Book object's e-mail address type. 
        /// </summary>
        /// <remarks>
        ///     It MUST have the value "EX" for all objects on an NSPI server.
        ///     The AddressType property is not present on objects in an offline address book (OAB).
        ///     <para>
        ///         2.2.3.13 PidTagAddressType
        ///     </para>
        /// </remarks>
        public string EmailAddress
        {
            get
            {
                return this.GetString(Constants.PidTagEmailAddress);
            }

            set
            {
                this.SetString(Constants.PidTagEmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets the DN of an Address Book object in DN format. 
        /// </summary>
        /// <remarks>
        ///     Its value, if present, MUST match the value for the PidTagEmailAddress property.
        ///     <para>
        ///         2.2.3.13 PidTagAddressBookObjectDistinguishedName
        ///     </para>
        /// </remarks>
        public string AddressBookObjectDistinguishedName
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookObjectDistinguishedName);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookObjectDistinguishedName, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the the email-enabled entity represented by an Address Book object can receive all message content,including Rich Text Format (RTF) and other embedded objects. 
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         2.2.3.18 PidTagSendRichInfo
        ///     </para>
        /// </remarks>
        public bool? SendRichInfo
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagSendRichInfo);
            }

            set
            {
                this.SetBoolean(Constants.PidTagSendRichInfo, value);
            }
        }

        /// <summary>
        ///     Gets or sets a bitmask of message-encoding preferences for mail sent to an e-mail-enabled entity that is represented by an Address Book object.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         2.2.3.19 PidTagSendInternetEncoding
        ///     </para>
        /// </remarks>
        public int? SendInternetEncoding
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagSendInternetEncoding);
            }

            set
            {
                this.SetInteger32(Constants.PidTagSendInternetEncoding, value);
            }
        }

        /// <summary>
        ///     Gets or sets an Address Book object's alias, which is an alternative name by which the object can be identified.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         2.2.3.20 PidTagAccount
        ///     </para>
        /// </remarks>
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
        ///     Gets or sets an Address Book object's Simple Mail Transfer Protocol (SMTP) address.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         2.2.3.21 PidTagSmtpAddress
        ///     </para>
        /// </remarks>
        public string SmtpAddress
        {
            get
            {
                return this.GetString(Constants.PidTagSmtpAddress);
            }

            set
            {
                this.SetString(Constants.PidTagSmtpAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets the foreign system e-mail address of an Address Book object.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         2.2.3.22 PidTagAddressBookTargetAddress
        ///     </para>
        /// </remarks>
        public string AddressBookTargetAddress
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookTargetAddress);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookTargetAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets alternate e-mail addresses for an Address Book object.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         2.2.3.23 PidTagAddressBookProxyAddresses
        ///     </para>
        /// </remarks>
        public string[] AddressBookProxyAddresses
        {
            get
            {
                return this.GetMultipleString(Constants.PidTagAddressBookProxyAddresses);
            }

            set
            {
                this.SetMultipleString(Constants.PidTagAddressBookProxyAddresses, value);
            }
        }

        /// <summary>
        ///     Gets or sets a signed integer that specifies the seniority order of Address Book objects that represent members of
        ///     a department and are referenced by a Department object or departmental group, with larger
        ///     values specifying members that are more senior. 
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         2.2.3.24 PidTagAddressBookSeniorityIndex
        ///     </para>
        /// </remarks>
        public int? AddressBookSeniorityIndex
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAddressBookSeniorityIndex);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAddressBookSeniorityIndex, value);
            }
        }

        /// <summary>
        ///     Gets or sets a GUID that uniquely identifies an Address Book object. 
        /// </summary>
        /// <remarks>
        ///     2.2.3.25 PidTagAddressBookObjectGuid
        /// </remarks>
        public byte[] AddressBookObjectGuid
        {
            get
            {
                return this.GetBinary(Constants.PidTagAddressBookObjectGuid);
            }

            set
            {
                this.SetBinary(Constants.PidTagAddressBookObjectGuid, value);
            }
        }

        /// <summary>
        ///     Gets or sets the locale ID and translations of the default mail tip.
        /// </summary>
        /// <remarks>
        ///     An example of this value is "enUS:Hello" or "es:Hola".
        ///     <para>
        ///         2.2.3.26 PidTagAddressBookSenderHintTranslations
        ///     </para>
        /// </remarks>
        public string[] AddressBookSenderHintTranslations
        {
            get
            {
                return this.GetMultipleString(Constants.PidTagAddressBookSenderHintTranslations);
            }

            set
            {
                this.SetMultipleString(Constants.PidTagAddressBookSenderHintTranslations, value);
            }
        }

        /// <summary>
        ///     Gets or sets the maximum size of a message that a recipient can receive. 
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         2.2.3.27 PidTagAddressBookDeliveryContentLength
        ///     </para>
        /// </remarks>
        public int? AddressBookDeliveryContentLength
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAddressBookDeliveryContentLength);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAddressBookDeliveryContentLength, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether moderation is enabled for the mail user or distribution list. 
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         2.2.3.28 PidTagAddressBookModerationEnabled
        ///     </para>
        /// </remarks>
        public bool? AddressBookModerationEnabled
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagAddressBookModerationEnabled);
            }

            set
            {
                this.SetBoolean(Constants.PidTagAddressBookModerationEnabled, value);
            }
        }

        /// <summary>
        ///     Gets or sets the total number of recipients in a specified distribution list. 
        /// </summary>
        /// <remarks>
        ///     This value includes the members of all the distribution lists that are members of the specified distribution list.
        ///     This property is calculated during OAB generation and is not available on the NSPI server.
        ///     <para>
        ///         2.2.3.29 PidTagAddressBookDistributionListMemberCount
        ///     </para>
        /// </remarks>
        public int? AddressBookDistributionListMemberCount
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAddressBookDistributionListMemberCount);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAddressBookDistributionListMemberCount, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number of external recipients (2) in a specified distribution list. 
        /// </summary>
        /// <remarks>
        ///     This property is calculated during OAB generation and is not available on the NSPI server.
        ///     <para>
        ///         2.2.3.30 PidTagAddressBookDistributionListExternalMemberCount
        ///     </para>
        /// </remarks>
        public int? AddressBookDistributionListExternalMemberCount
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAddressBookDistributionListExternalMemberCount);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAddressBookDistributionListExternalMemberCount, value);
            }
        }

        /// <summary>
        ///     Gets or sets a comment about the purpose or content of an Address Book object. 
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         2.2.3.31 PidTagComment
        ///     </para>
        /// </remarks>
        public string Comment
        {
            get
            {
                return this.GetString(Constants.PidTagComment);
            }

            set
            {
                this.SetString(Constants.PidTagComment, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that must be present on all Address Book objects on an NSPI server and MUST contain the following 16 bytes:
        ///     0xDC, 0xA7, 0x40, 0xC8, 0xC0, 0x42, 0x10, 0x1A, 0xB4, 0xB9, 0x08, 0x00, 0x2B, 0x2F, 0xE1, 0x82. 
        /// </summary>
        /// <remarks>
        ///     2.2.3.32 PidTagMappingSignature
        /// </remarks>
        public byte[] MappingSignature
        {
            get
            {
                return this.GetBinary(Constants.PidTagMappingSignature);
            }

            set
            {
                this.SetBinary(Constants.PidTagMappingSignature, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates which page of a display template to display first. 
        /// </summary>
        /// <remarks>
        ///     This value MUST be present on all Address Book objects on an NSPI server, and it MUST have the value 0 (zero).
        ///     <para>
        ///         2.2.3.33 PidTagInitialDetailsPane
        ///     </para>
        /// </remarks>
        public int? InitialDetailsPane
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagInitialDetailsPane);
            }

            set
            {
                this.SetInteger32(Constants.PidTagInitialDetailsPane, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that is limited to Recipient objects. 
        /// </summary>
        /// <remarks>
        ///     The AddressBookDisplayTypeExtended property should be present on objects on an NSPI server or an offline address book (OAB).
        ///     <para>
        ///         2.2.3.35 PidTagAddressBookDisplayTypeExtended
        ///     </para>
        /// </remarks>
        public int? AddressBookDisplayTypeExtended
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAddressBookDisplayTypeExtended);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAddressBookDisplayTypeExtended, value);
            }
        }

        #region 2.2.4 Properties that Apply to Mail User Objects

        /// <summary>
        ///    Gets or sets a mail user's family name.
        /// </summary>
        /// <remarks>
        ///     2.2.4.1 PidTagSurname
        /// </remarks>
        public string Surname
        {
            get
            {
                return this.GetString(Constants.PidTagSurname);
            }

            set
            {
                this.SetString(Constants.PidTagSurname,value);
            }
        }

        /// <summary>
        ///    Gets or sets a mail user's given name.
        /// </summary>
        /// <remarks>
        ///     2.2.4.2 PidTagGivenName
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
        ///    Gets or sets the initials for parts of a mail user's full name.
        /// </summary>
        /// <remarks>
        ///     2.2.4.3 PidTagInitials
        /// </remarks>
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
        ///    Gets or sets a mail user's job title.
        /// </summary>
        /// <remarks>
        ///     2.2.4.4 PidTagTitle
        /// </remarks>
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
        ///    Gets or sets a mail user's office location.
        /// </summary>
        /// <remarks>
        ///     2.2.4.5 PidTagOfficeLocation
        /// </remarks>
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
        ///    Gets or sets a name for the department in which a mail user works.
        /// </summary>
        /// <remarks>
        ///     2.2.4.6 PidTagDepartmentName
        /// </remarks>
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
        ///    Gets or sets a mail user's company name.
        /// </summary>
        /// <remarks>
        ///     2.2.4.7 PidTagCompanyName
        /// </remarks>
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
        ///    Gets or sets the name of a mail user's administrative assistant.
        /// </summary>
        /// <remarks>
        ///     2.2.4.8 PidTagAssistant
        /// </remarks>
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
        ///    Gets or sets the the DN of a mail user's manager.
        /// </summary>
        /// <remarks>
        ///     2.2.4.9 PidTagAddressBookManagerDistinguishedName
        /// </remarks>
        public string AddressBookManagerDistinguishedName
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookManagerDistinguishedName);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookManagerDistinguishedName, value);
            }
        }

        /// <summary>
        ///    Gets or sets the phonetic representation of the PidTagGivenName property.
        /// </summary>
        /// <remarks>
        ///     2.2.4.10 PidTagAddressBookPhoneticGivenName
        /// </remarks>
        public string AddressBookPhoneticGivenName
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookPhoneticGivenName);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookPhoneticGivenName, value);
            }
        }

        /// <summary>
        ///    Gets or sets the phonetic representation of the Surname property.
        /// </summary>
        /// <remarks>
        ///     2.2.4.11 PidTagAddressBookPhoneticSurname
        /// </remarks>
        public string AddressBookPhoneticSurname
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookPhoneticSurname);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookPhoneticSurname, value);
            }
        }

        /// <summary>
        ///    Gets or sets the phonetic representation of the CompanyName property.
        /// </summary>
        /// <remarks>
        ///     2.2.4.12 PidTagAddressBookPhoneticCompanyName
        /// </remarks>
        public string AddressBookPhoneticCompanyName
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookPhoneticCompanyName);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookPhoneticCompanyName, value);
            }
        }

        /// <summary>
        ///    Gets or sets the phonetic representation of the DepartmentName property.
        /// </summary>
        /// <remarks>
        ///     2.2.4.13 PidTagAddressBookPhoneticDepartmentName
        /// </remarks>
        public string AddressBookPhoneticDepartmentName
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookPhoneticDepartmentName);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookPhoneticDepartmentName, value);
            }
        }

        /// <summary>
        ///    Gets or sets a mail user's street address.
        /// </summary>
        /// <remarks>
        ///     2.2.4.14 PidTagStreetAddress
        /// </remarks>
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
        ///    Gets or sets the number or identifier of a mail user's post office box.
        /// </summary>
        /// <remarks>
        ///     2.2.4.15 PidTagPostOfficeBox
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
        ///    Gets or sets the name of a mail user's locality, such as the town or city.
        /// </summary>
        /// <remarks>
        ///     2.2.4.16 PidTagLocality
        /// </remarks>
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
        ///    Gets or sets the name of a mail user's state or province.
        /// </summary>
        /// <remarks>
        ///     2.2.4.17 PidTagStateOrProvince
        /// </remarks>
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
        ///    Gets or sets the postal code for a mail user's postal address.
        /// </summary>
        /// <remarks>
        ///     2.2.4.18 PidTagPostalCode
        /// </remarks>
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
        ///    Gets or sets the name of a mail user's country/region.
        /// </summary>
        /// <remarks>
        ///     2.2.4.19 PidTagCountry
        /// </remarks>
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
        ///    Gets or sets a mail user's home street address.
        /// </summary>
        /// <remarks>
        ///     2.2.4.20 PidTagHomeAddressStreet
        /// </remarks>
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
        ///    Gets or sets the primary telephone number of a mail user's place of business.
        /// </summary>
        /// <remarks>
        ///     2.2.4.21 PidTagBusinessTelephoneNumber
        /// </remarks>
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
        ///    Gets or sets the primary telephone number of a mail user's home.
        /// </summary>
        /// <remarks>
        ///     2.2.4.22 PidTagHomeTelephoneNumber
        /// </remarks>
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
        ///    Gets or sets a secondary telephone number at a mail user's place of business.
        /// </summary>
        /// <remarks>
        ///     2.2.4.23 PidTagBusiness2TelephoneNumber
        /// </remarks>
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
        ///    Gets or sets secondary telephone numbers at a mail user's place of business.
        /// </summary>
        /// <remarks>
        ///     2.2.4.24 PidTagBusiness2TelephoneNumbers
        /// </remarks>
        public string[] Business2TelephoneNumbers
        {
            get
            {
                return this.GetMultipleString(Constants.PidTagBusiness2TelephoneNumbers);
            }

            set
            {
                this.SetMultipleString(Constants.PidTagBusiness2TelephoneNumbers, value);
            }
        }

        /// <summary>
        ///    Gets or sets a secondary telephone number at a mail user's home.
        /// </summary>
        /// <remarks>
        ///     2.2.4.25 PidTagHome2TelephoneNumber
        /// </remarks>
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
        ///    Gets or sets secondary telephone numbers at a mail user's home.
        /// </summary>
        /// <remarks>
        ///     2.2.4.26 PidTagHome2TelephoneNumbers
        /// </remarks>
        public string[] Home2TelephoneNumbers
        {
            get
            {
                return this.GetMultipleString(Constants.PidTagHome2TelephoneNumbers);
            }

            set
            {
                this.SetMultipleString(Constants.PidTagHome2TelephoneNumbers, value);
            }
        }

        /// <summary>
        ///    Gets or sets a mail user's mobile telephone number.
        /// </summary>
        /// <remarks>
        ///     2.2.4.27 PidTagMobileTelephoneNumber
        /// </remarks>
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
        ///    Gets or sets a mail user's pager telephone number.
        /// </summary>
        /// <remarks>
        ///     2.2.4.28 PidTagPagerTelephoneNumber
        /// </remarks>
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
        ///    Gets or sets the telephone number of a mail user's primary fax machine.
        /// </summary>
        /// <remarks>
        ///     2.2.4.29 PidTagPrimaryFaxNumber
        /// </remarks>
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
        ///    Gets or sets a mail user's telex number.
        /// </summary>
        /// <remarks>
        ///     2.2.4.30 PidTagTelexNumber
        /// </remarks>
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
        ///    Gets or sets the telephone number of a mail user's administrative assistant.
        /// </summary>
        /// <remarks>
        ///     2.2.4.31 PidTagAssistantTelephoneNumber
        /// </remarks>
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
        ///    Gets or sets a keyword that identifies the mail user to the mail user's system administrator.
        /// </summary>
        /// <remarks>
        ///     2.2.4.32 PidTagKeyword
        /// </remarks>
        public string Keyword
        {
            get
            {
                return this.GetString(Constants.PidTagKeyword);
            }

            set
            {
                this.SetString(Constants.PidTagKeyword, value);
            }
        }

        /// <summary>
        ///   Gets or sets the common name of a messaging user for use in a message header.
        /// </summary>
        /// <remarks>
        ///     2.2.4.33 PidTagMessageHandlingSystemCommonName
        /// </remarks>
        public string MessageHandlingSystemCommonName
        {
            get
            {
                return this.GetString(Constants.PidTagMessageHandlingSystemCommonName);
            }

            set
            {
                this.SetString(Constants.PidTagMessageHandlingSystemCommonName, value);
            }
        }

        /// <summary>
        ///   Gets or sets the user certificate value.
        /// </summary>
        /// <remarks>
        ///     2.2.4.34 PidTagUserCertificate
        /// </remarks>
        public byte[] UserCertificate
        {
            get
            {
                return this.GetBinary(Constants.PidTagUserCertificate);
            }

            set
            {
                this.SetBinary(Constants.PidTagUserCertificate, value);
            }
        }

        /// <summary>
        ///   Gets or sets ASN.1 DER encoded X.509 certificates for a mail user.
        /// </summary>
        /// <remarks>
        ///     Each binary value MUST be an ASN.1 DER encoded X.509 certificate, as specified in [RFC3280].
        /// 
        ///     2.2.4.35 PidTagAddressBookX509Certificate
        /// </remarks>
        public byte[][] AddressBookX509Certificate
        {
            get
            {
                return this.GetMultipleBinary(Constants.PidTagAddressBookX509Certificate);
            }

            set
            {
                this.SetMultipleBinary(Constants.PidTagAddressBookX509Certificate, value);
            }
        }

        /// <summary>
        ///   Gets or sets a list certificate for a mail user.
        /// </summary>
        /// <remarks>
        ///     Each binary value MUST be either an ASN.1 DER encoded SignedData Type binary large object (BLOB) that contains the user's certificates and is signed with the user's certificate, as specified in [RFC3852], or a binary property as specified in the following paragraph.
        /// 
        ///     2.2.4.36 PidTagUserX509Certificate TODO
        /// </remarks>
        public byte[][] UserX509Certificate
        {
            get
            {
                return this.GetMultipleBinary(Constants.PidTagUserX509Certificate);
            }

            set
            {
                this.SetMultipleBinary(Constants.PidTagUserX509Certificate, value);
            }
        }

        /// <summary>
        ///   Gets or sets the DN (1) of a mail user.
        /// </summary>
        /// <remarks>
        ///     2.2.4.37 PidTagAddressBookHomeMessageDatabase
        /// </remarks>
        public string AddressBookHomeMessageDatabase
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookHomeMessageDatabase);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookHomeMessageDatabase, value);
            }
        }

        /// <summary>
        ///    Gets or sets the Address Book object of a mailbox server that contains a list of names by which a server is known to the various transports in use by the network.
        /// </summary>
        /// <remarks>
        ///     2.2.4.38 PidTagAddressBookNetworkAddress
        /// </remarks>
        public string[] AddressBookNetworkAddress
        {
            get
            {
                return this.GetMultipleString(Constants.PidTagAddressBookNetworkAddress);
            }

            set
            {
                this.SetMultipleString(Constants.PidTagAddressBookNetworkAddress, value);
            }
        }

        /// <summary>
        ///   Gets or sets the DN (1) of the Organization object of the mail user's organization.
        /// </summary>
        /// <remarks>
        ///     2.2.4.39 PidTagAddressBookOrganizationalUnitRootDistinguishedName
        /// </remarks>
        public string AddressBookOrganizationalUnitRootDistinguishedName
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookOrganizationalUnitRootDistinguishedName);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookOrganizationalUnitRootDistinguishedName, value);
            }
        }

        /// <summary>
        ///   Gets or sets an image of a mail user's photo in Joint Photographic Experts Group (JPEG) format.
        /// </summary>
        /// <remarks>
        ///     2.2.4.40 PidTagThumbnailPhoto
        /// </remarks>
        public byte[] ThumbnailPhoto
        {
            get
            {
                return this.GetBinary(Constants.PidTagThumbnailPhoto);
            }

            set
            {
                this.SetBinary(Constants.PidTagThumbnailPhoto, value);
            }
        }

        /// <summary>
        ///   Gets or sets an Advanced Systems Format binary media object, as specified in [ASF] section 9.5, that contains a recording of the mail user's name pronunciation.
        /// </summary>
        /// <remarks>
        ///     2.2.4.41 PidTagSpokenName
        /// </remarks>
        public byte[] SpokenName
        {
            get
            {
                return this.GetBinary(Constants.PidTagSpokenName);
            }

            set
            {
                this.SetBinary(Constants.PidTagSpokenName, value);
            }
        }
        
        #endregion

        /// <summary>
        ///   Gets or sets the original display name for an entry copied from an address book to a personal address book or other writable address book.
        /// </summary>
        /// <remarks>
        ///    Reference: Outlook 2013 MAPI Reference > Reference > Properties > PidTagOriginalDisplayName Canonical Property
        /// </remarks>
        public string OriginalDisplayName
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalDisplayName);
            }

            set
            {
                this.SetString(Constants.PidTagOriginalDisplayName,value);
            }
        }

        
    }
}
