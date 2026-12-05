namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using System.IO;
    using System.Text;
    using DRIT.Mail.Mapi.Structures;
    using DRIT.Mail.Pst.Shared.IO;

    /// <summary>
    ///      Represents a single recipient belonging to a Message object.
    /// </summary>
    internal class RecipientRow
    {
        private string addressType;

        private string emailAddress;

        private string displayName;

        private string simpleDisplayName;

        private string transmittableDisplayName;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecipientRow"/> class.
        /// </summary>
        public RecipientRow()
        {
            this.RecipientFlags = new RecipientFlags(0);
        }

        /// <summary>
        /// Gets or sets the recipient flags value.
        /// </summary>
        public RecipientFlags RecipientFlags { get; private set; }

        /// <summary>
        /// Gets or sets the encoding value.
        /// </summary>
        public Encoding Encoding
        {
            get
            {
                if (this.RecipientFlags.IsUnicode)
                {
                    return Encoding.Unicode;
                }
                return Encoding.ASCII;
            }
        }
        /// <summary>
        ///     This value specifies the amount of the Address Prefix is used for this X500 DN.
        /// </summary>
        public byte? AddressPrefixUsed;

        /// <summary>
        /// Stores the display type value used by this type.
        /// </summary>
        public RecipientRowDisplayType? DisplayType;

        /// <summary>
        ///     This value specifies the X500 DN of this recipient.
        /// </summary>
        public string X500Dn;

        /// <summary>
        ///     This value specifies the size of the EntryID field.
        /// </summary>
        public ushort EntryIdSize;

        /// <summary>
        ///     This array specifies the address book EntryID structure.
        /// </summary>
        public AddressBookEntryId EntryID;

        /// <summary>
        ///     This value specifies the size of the SearchKey field.
        /// </summary>
        public ushort SearchKeySize;

        /// <summary>
        ///     This array specifies the search key of the distribution list.
        /// </summary>
        public byte[] SearchKey;

        /// <summary>
        ///     This string specifies the address type of the recipient.
        /// </summary>
        public string AddressType
        {
            get
            {
                return this.addressType;
            }
            set
            {
                this.addressType = value;
                this.RecipientFlags.IsAddressTypeIncluded = !string.IsNullOrEmpty(value);
            }
        }

        /// <summary>
        ///     This string specifies the email address of the recipient.
        /// </summary>
        public string EmailAddress
        {
            get
            {
                return this.emailAddress;
            }
            set
            {
                this.emailAddress = value;
                this.RecipientFlags.IsEmailAddressIncluded = !string.IsNullOrEmpty(value);
            }
        }

        /// <summary>
        ///     This string specifies the display name of the recipient.
        /// </summary>
        public string DisplayName
        {
            get
            {
                return this.displayName;
            }
            set
            {
                this.displayName = value;
                this.RecipientFlags.IsDisplayNameIncluded = !string.IsNullOrEmpty(value);
            }
        }

        /// <summary>
        ///     This string specifies the simple display name of the recipient.
        /// </summary>
        public string SimpleDisplayName
        {
            get
            {
                return this.simpleDisplayName;
            }
            set
            {
                this.simpleDisplayName = value;
                this.RecipientFlags.IsSimpleDisplayNameIncluded = !string.IsNullOrEmpty(value);
            }
        }

        /// <summary>
        ///     This string specifies the transmittable display name of the recipient.
        /// </summary>
        public string TransmittableDisplayName
        {
            get
            {
                return this.transmittableDisplayName;
            }
            set
            {
                this.transmittableDisplayName = value;
                this.RecipientFlags.IsTransmittableDisplayNameIncluded = !string.IsNullOrEmpty(value);
            }
        }

        /// <summary>
        ///     This value specifies the number of columns from the RecipientColumns field that are included in the RecipientProperties
        ///     field.
        /// </summary>
        public ushort RecipientColumnCount;

        

        //public StandardGenericPropertyRow<TypedPropertyValue>[] RecipientProperties;

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.RecipientFlags = new RecipientFlags(reader.ReadUInt16());
            if (this.RecipientFlags.AddressType == RecipientFlagAddressType.X500DN)
            {
                this.AddressPrefixUsed = reader.ReadByte();
                this.DisplayType = (RecipientRowDisplayType)reader.ReadByte();
                this.X500Dn = reader.ReadNullTerminatedASCIIString();
            }

            if (this.RecipientFlags.AddressType == RecipientFlagAddressType.PersonalDistributionList1
                || this.RecipientFlags.AddressType == RecipientFlagAddressType.PersonalDistributionList2)
            {
                this.EntryIdSize = reader.ReadUInt16();
                this.EntryID = new AddressBookEntryId();
                this.EntryID.Read(DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.EntryIdSize));
                this.SearchKeySize = reader.ReadUInt16();
                this.SearchKey = DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.SearchKeySize);
            }

            if (this.RecipientFlags.AddressType == RecipientFlagAddressType.NoType && this.RecipientFlags.IsAddressTypeIncluded)
            {
                this.AddressType = reader.ReadNullTerminatedASCIIString();
            }

            if (this.RecipientFlags.IsEmailAddressIncluded)
            {
                if (this.RecipientFlags.IsUnicode)
                {
                    this.EmailAddress = reader.ReadNullTerminatedString(Encoding.Unicode); 
                }
                else
                {
                    this.EmailAddress = reader.ReadNullTerminatedASCIIString();
                }
            }

            if (this.RecipientFlags.IsDisplayNameIncluded)
            {
                if (this.RecipientFlags.IsUnicode)
                {
                    this.DisplayName = reader.ReadNullTerminatedString(Encoding.Unicode);
                }
                else
                {
                    this.DisplayName = reader.ReadNullTerminatedASCIIString();
                }
            }

            if (this.RecipientFlags.IsSimpleDisplayNameIncluded)
            {
                if (this.RecipientFlags.IsUnicode)
                {
                    this.SimpleDisplayName = reader.ReadNullTerminatedString(Encoding.Unicode);
                }
                else
                {
                    this.SimpleDisplayName = reader.ReadNullTerminatedASCIIString();
                }
            }

            if (this.RecipientFlags.IsTransmittableDisplayNameIncluded)
            {
                if (this.RecipientFlags.IsUnicode)
                {
                    this.TransmittableDisplayName = reader.ReadNullTerminatedString(Encoding.Unicode);
                }
                else
                {
                    this.TransmittableDisplayName = reader.ReadNullTerminatedASCIIString();
                }
            }

            this.RecipientColumnCount = reader.ReadUInt16();
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.RecipientFlags.Value);
            if (this.RecipientFlags.AddressType == RecipientFlagAddressType.X500DN)
            {
                writer.Write(this.AddressPrefixUsed.Value);
                writer.Write((byte)this.DisplayType);
                writer.Write(Encoding.ASCII.GetBytes(this.X500Dn));
                this.WriteNullTermination(writer);
            }

            if (this.RecipientFlags.AddressType == RecipientFlagAddressType.PersonalDistributionList1
                || this.RecipientFlags.AddressType == RecipientFlagAddressType.PersonalDistributionList2)
            {
                writer.Write(this.EntryIdSize);
               
                this.EntryID.Write(writer);
                writer.Write(this.SearchKeySize);
                writer.Write(this.SearchKey);
            }

            if (this.RecipientFlags.AddressType == RecipientFlagAddressType.NoType && this.RecipientFlags.IsAddressTypeIncluded)
            {
                writer.WriteNullTerminatedASCIIString(this.AddressType);
            }

            if (this.RecipientFlags.IsEmailAddressIncluded)
            {
                writer.WriteNullTerminatedString(this.EmailAddress,this.Encoding);
            }

            if (this.RecipientFlags.IsDisplayNameIncluded)
            {
                writer.WriteNullTerminatedString(this.DisplayName, this.Encoding);
            }

            if (this.RecipientFlags.IsSimpleDisplayNameIncluded)
            {
                writer.WriteNullTerminatedString(this.SimpleDisplayName, this.Encoding);
            }

            if (this.RecipientFlags.IsTransmittableDisplayNameIncluded)
            {
                writer.WriteNullTerminatedString(this.TransmittableDisplayName, this.Encoding);
            }

            writer.Write(this.RecipientColumnCount);
        }

        //private string ReadNullTerminatedString()
        //{
            
        //}
        private void WriteNullTermination(BinaryWriter writer)
        {
            if (!this.RecipientFlags.IsUnicode)
            {
                writer.Write((byte)0);
            }
            else
            {
                writer.Write((ushort)0);
            }
        }
    }
}
