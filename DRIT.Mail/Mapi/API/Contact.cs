namespace DRIT.Mail.Mapi.API
{
    using System;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API.Contacts;

    /// <summary>
    ///     Represents a contact item (IPM.Contact), extending <see cref="Message"/> with
    ///     contact-specific properties defined in [MS-OXOCNTC].
    /// </summary>
    public class Contact : Message
    {
        private MapiContact _mapiContact;

        /// <summary>
        ///     Initialises a new instance of <see cref="Contact"/> backed by the given MAPI contact node.
        /// </summary>
        /// <param name="mapiContact">The underlying MAPI contact property accessor.</param>
        public Contact(MapiContact mapiContact)
            : base(mapiContact)
        {
            this._mapiContact = mapiContact;

            this.HomeAddress = new MapiContactHomeAddress(this._mapiContact);
            this.WorkAddress = new MapiContactWorkAddress(this._mapiContact);
            this.OtherAddress = new MapiContactOtherAddress(this._mapiContact);
            this.PostalAddress = new MapiContactAddress(this._mapiContact);
        }

        /// <summary>
        ///     Creates a new <see cref="Contact"/> with default property values applied.
        /// </summary>
        /// <param name="mapiContact">The underlying MAPI contact node.</param>
        /// <returns>A new <see cref="Contact"/> instance with default values set.</returns>
        public static Contact CreateNew(MapiContact mapiContact)
        {
            var contact = new Contact(mapiContact);
            contact.SetDefaultValues();
            return contact;
        }

        internal void Create()
        {
            //TODO 0xFFFFFFFD, 0xFFFFFFFE, 0xFFFFFFFF are uint values. This does not fitn in MS-DTYP INT32
            this._mapiContact.FileUnderList = new int[] { 0x00000000, 0x00003001, 0x00003A06, 0x00003A11, 0x00003A16, 0x00008017, 0x00008018, 0x00008019, 0x00008030, 0x00008031, 0x00008032, 0x00008033, 0x00008034, 0x00008035, 0x00008036, 0x00008037, 0x00008038 };
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        protected override void SetDefaultValues()
        {
            base.SetDefaultValues();
        }

        /// <summary>
        ///     Gets or sets the billing information for the contact.
        /// </summary>
        public string BillingInformation
        {
            get
            {
                return this._mapiContact.Billing;
            }

            set
            {
                this._mapiContact.Billing = value;
            }
        }

        /// <summary>
        ///     Gets the home address of the contact.
        /// </summary>
        public IAddress HomeAddress { get; private set; }

        /// <summary>
        ///     Gets the work address of the contact.
        /// </summary>
        public IAddress WorkAddress { get; private set; }

        /// <summary>
        ///     Gets the other (additional) address of the contact.
        /// </summary>
        public IAddress OtherAddress { get; private set; }

        /// <summary>
        ///     Gets the postal address of the contact, which mirrors the address selected by <see cref="PostalAddressId"/>.
        /// </summary>
        public IAddress PostalAddress { get; private set; }

        /// <summary>
        ///     Gets the resolved display string used to file the contact, derived from <c>PidLidFileUnderId</c>.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCNTC 2.2.1.1.12 PidLidFileUnder and 2.2.1.1.13 PidLidFileUnderId Properties
        /// </remarks>
        public string FileUnder
        {
            get
            {
                if (this._mapiContact.FileUnderId.Value == 0x00000000)
                {
                    return string.Empty;
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00003001)
                {
                    return this._mapiContact.DisplayName;
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00003A06)
                {
                    return this._mapiContact.GivenName;
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00003A11)
                {
                    return this._mapiContact.Surname;
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00003A16)
                {
                    return this._mapiContact.CompanyName;
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008017)
                {
                    return string.Format(
                        "{0}, {1} {2}",
                        this._mapiContact.Surname,
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName);
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008018)
                {
                    return string.Format(
                        "{0}\r\n{1}, {2} {3}",
                        this._mapiContact.CompanyName,
                        this._mapiContact.Surname,
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName);
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008019)
                {
                    return string.Format(
                        "{0}, {1} {2}\r\n{3}",
                        this._mapiContact.Surname,
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName,
                        this._mapiContact.CompanyName);
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008030)
                {
                    return string.Format(
                        "{0}{1} {2}",
                        this._mapiContact.Surname,
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName);
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008031)
                {
                    return string.Format(
                        "{0} {1} {2}",
                        this._mapiContact.Surname,
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName);
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008032)
                {
                    return string.Format(
                        "{0}\r\n{1}{2} {3}",
                        this._mapiContact.CompanyName,
                        this._mapiContact.Surname,
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName);
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008033)
                {
                    return string.Format(
                        "{0}\r\n{1} {2} {3}",
                        this._mapiContact.CompanyName,
                        this._mapiContact.Surname,
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName);
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008034)
                {
                    return string.Format(
                        "{0}{1} {2}\r\n{3}",
                        this._mapiContact.Surname,
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName,
                        this._mapiContact.CompanyName);
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008035)
                {
                    return string.Format(
                        "{0} {1} {2}\r\n{3}",
                        this._mapiContact.Surname,
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName,
                        this._mapiContact.CompanyName);
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008036)
                {
                    return string.Format(
                        "{0} {1} {2} {3}",
                        this._mapiContact.Surname,
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName,
                        this._mapiContact.Generation);
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008037)
                {
                    return string.Format(
                        "{0} {1} {2} {3}",
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName,
                        this._mapiContact.Surname,
                        this._mapiContact.Generation);
                }
                else if (this._mapiContact.FileUnderId.Value == 0x00008038)
                {
                    return string.Format(
                        "{0}{1} {2} {3}",
                        this._mapiContact.Surname,
                        this._mapiContact.GivenName,
                        this._mapiContact.MiddleName,
                        this._mapiContact.Generation);
                }
                else if (this._mapiContact.FileUnderId.Value == 0xFFFFFFFD || this._mapiContact.FileUnderId.Value == 0xFFFFFFFE || this._mapiContact.FileUnderId.Value == 0xFFFFFFFF)
                {
                    return this._mapiContact.FileUnder;
                }

                throw new ArgumentOutOfRangeException("Invalid FileUnderId value");
            }
        }

        /// <summary>
        ///     Gets or sets which address (<see cref="HomeAddress"/>, <see cref="WorkAddress"/>, <see cref="OtherAddress"/>, or none)
        ///     is used as the primary postal address.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCNTC 2.2.1.3.3 PidLidPostalAddressId Property
        /// </remarks>
        public PostalAddressId? PostalAddressId
        {
            get
            {
                if (!this._mapiContact.PostalAddressId.HasValue)
                {
                    return null;
                }

                return (PostalAddressId)this._mapiContact.PostalAddressId.Value;
            }

            set
            {
                if (!value.HasValue)
                {
                    this._mapiContact.PostalAddressId = null;
                }
                else
                {
                    this._mapiContact.PostalAddressId = (int)value.Value;
                }
                
                this.UpdatePostalAddress();
            }
        }

        private void UpdatePostalAddress()
        {
            if (!this.PostalAddressId.HasValue || this.PostalAddressId.Value == Contacts.PostalAddressId.NoAddress)
            {
                this.PostalAddress.Set(new Address());
            }
            else if (this.PostalAddressId.Value == Contacts.PostalAddressId.HomeAddress)
            {
                this.PostalAddress.Set(this.HomeAddress);       
            }
            else if (this.PostalAddressId.Value == Contacts.PostalAddressId.WorkAddress)
            {
                this.PostalAddress.Set(this.WorkAddress);
            }
            else if (this.PostalAddressId.Value == Contacts.PostalAddressId.OtherAddress)
            {
                this.PostalAddress.Set(this.OtherAddress);
            }
        }

        
    }
}
