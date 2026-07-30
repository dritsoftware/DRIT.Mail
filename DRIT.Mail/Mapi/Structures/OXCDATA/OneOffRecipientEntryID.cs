namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using System.Text;
    using System;
    using System.IO;
    using DRIT.Mail.Pst.Shared.Bytes;
    using DRIT.Mail.Pst.Shared.IO;

    /// <summary>
    ///     A One-Off EntryID structure specifies a set of data representing recipients (1) that do not exist in the directory. 
    ///     All information about a one-off recipient (1) is contained in the EntryID.
    /// </summary>
    internal class OneOffRecipientEntryId
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OneOffRecipientEntryId"/> class.
        /// </summary>
        public OneOffRecipientEntryId()
        {
            this.Flags = 0x00000000;
            this.ProviderUID = new Guid(new byte[]{0x81,0x2B,0x1F,0xA4,0xBE,0xA3,0x10,0x19,0x9D,0x6E,0x00,0xDD,0x01,0x0F,0x54,0x02});
            this.Version = 0;
            this.Flags2 = 0;
            this.Format = FormatValues.TextOnly;
        }
        /// <summary>
        ///     This value is set to 0x00000000. Bits in this field indicate under what circumstances a short-term EntryID is valid. 
        ///     However, in any EntryID stored in a property value, these 4 bytes are zero, indicating a long-term EntryID.
        /// </summary>
        public uint Flags;

        /// <summary>
        ///     The identifier of the provider that created the EntryID. 
        ///     This value is used to route EntryIDs to the correct provider and MUST be set to %x81.2B.1F.A4.BE.A3.10.19.9D.6E.00.DD.01.0F.54.02.
        /// </summary>
        public Guid ProviderUID;

        /// <summary>
        ///     This value is set to 0x0000.
        /// </summary>
        public ushort Version;

        //Pad (1 bit): (mask 0x8000) Reserved. This value is set to '0'.
        //MAE (2 bits): (mask 0x0C00) The encoding used for Macintosh-specific data attachments, as specified in [MS-OXCMAIL] section 2.1.3.4.3. The values for this field are specified in the following table.
        //Format (4 bits): (enumeration, mask 0x1E00) The message format desired for this recipient (1), as specified in the following table.
        //M (1 bit): (mask 0x0100) A flag that indicates how messages are to be sent. If b'0', indicates messages are to be sent to the recipient (1) in Transport Neutral Encapsulation Format (TNEF) format; if b'1', messages are sent to the recipient (1) in pure MIME format.
        //U (1 bit): (mask 0x0080) A flag that indicates the format of the string fields that follow. If b'1', the string fields following are in Unicode (UTF-16 form) with 2-byte terminating null characters; if b'0', the string fields following are multibyte character set (MBCS) characters terminated by a single 0 byte.
        //R (2 bits): (mask 0x0060) Reserved. This value is set to b'00'.
        //L (1 bit): (mask 0x0010) A flag that indicates whether the server can look up an address in the address book. If b'1', server cannot look up this user's email address in the address book. If b'0', server can look up this user's email address in the address book.
        //Pad (4 bits): (mask 0x000F) Reserved. This value is set to b'0000'.
        /// <summary>
        /// The Flags2 method.
        /// </summary>
        public int Flags2;

        /// <summary>
        /// The MacintoshSpecificEncoding method.
        /// </summary>
        public MacintoshSpecificEncodingValues MacintoshSpecificEncoding
        {
            get
            {
                var result = BitManipulation.GetBits(this.Flags2, 1, 2);
                return (MacintoshSpecificEncodingValues)result;
            }
            set
            {
                this.Flags2 = BitManipulation.SetBits(this.Flags2, (int)value, 1, 2);
            }
        }

        /// <summary>
        /// The Format method.
        /// </summary>
        public FormatValues Format
        {
            get
            {
                var result = BitManipulation.GetBits(this.Flags2, 3, 4);
                return (FormatValues)result;
            }
            set
            {
                this.Flags2 = BitManipulation.SetBits(this.Flags2, (int)value, 3, 4);
            }
        }

        /// <summary>
        ///     Gets or sets whether the messages should be sent as MIME.
        /// </summary>
        /// <value>True, messages are sent to the recipient in pure MIME format.</value>
        /// <value>False, messages are to be sent to the recipient in Transport Neutral Encapsulation Format (TNEF) format.</value>
        public bool IsMime
        {
            get
            {
                return BitManipulation.GetBit(this.Flags2, 7);
            }
            set
            {
                this.Flags2 = BitManipulation.SetBit(this.Flags2, 7, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the format of the string fields that follow is Unicode.
        /// </summary>
        /// <value>True, the string fields following are in Unicode (UTF-16 form) with 2-byte terminating null characters</value>
        /// <value>False, the string fields following are multibyte character set (MBCS) characters terminated by a single 0 byte</value>
        public bool IsUnicode
        {
            get
            {
                return BitManipulation.GetBit(this.Flags2, 8);
            }

            set
            {
                this.Flags2 = BitManipulation.SetBit(this.Flags2, 8, value);
            }
        }

        /// <summary>
        /// The Encoding method.
        /// </summary>
        public Encoding Encoding
        {
            get
            {
                if (this.IsUnicode)
                {
                    return Encoding.Unicode;
                }
                return Encoding.ASCII;
            }
        }

        /// <summary>
        ///     Gets or sets whether the server can look up an address in the address book.
        /// </summary>
        public bool ShouldLookupInAddressBook
        {
            get
            {
                return BitManipulation.GetBit(this.Flags2, 10);
            }

            set
            {
                this.Flags2 = BitManipulation.SetBit(this.Flags2, 10, value);
            }
        }

        /// <summary>
        ///     The recipient's display name (in the recipient table, the PidTagDisplayName property ([MS-OXCFOLD] section 2.2.2.2.2.5)) as a null-terminated string. 
        ///     If the U field is b'1', the terminating null character is 2 bytes long; otherwise, 1 byte.
        /// </summary>
        public string DisplayName;

        /// <summary>
        ///     The recipient's email address type (in the recipient table, the PidTagAddressType property ([MS-OXOABK] section 2.2.3.13)) as a null-terminated string. 
        ///     If the U field is b'1', the terminating null character is 2 bytes long; otherwise, 1 byte.
        /// </summary>
        public string AddressType;

        /// <summary>
        ///     The recipient's email address (in the recipient table, the PidTagEmailAddress property ([MS-OXOABK] section 2.2.3.14)) as a null-terminated string. 
        ///     If the U field is b'1', the terminating null character is 2 bytes long; otherwise, 1 byte.
        /// </summary>
        public string EmailAddress;

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                var reader = new BinaryReader(stream);
                this.Read(reader);
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(BinaryReader reader)
        {
            this.Flags = reader.ReadUInt32();
            this.ProviderUID = new Guid(reader.ReadBytes(16));
            this.Version = reader.ReadUInt16();
            this.Flags2 = reader.ReadUInt16();

            if (!this.IsUnicode)
            {
                this.DisplayName = reader.ReadNullTerminatedASCIIString();
                this.AddressType = reader.ReadNullTerminatedASCIIString();
                this.EmailAddress = reader.ReadNullTerminatedASCIIString();
            }
            else
            {
                this.DisplayName = reader.ReadFirstNullTerminatedUnicodeString();
                this.AddressType = reader.ReadFirstNullTerminatedUnicodeString();
                this.EmailAddress = reader.ReadFirstNullTerminatedUnicodeString();
            }
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Flags);
            writer.Write(this.ProviderUID.ToByteArray());
            writer.Write(this.Version);
            writer.Write(Convert.ToUInt16(this.Flags2));

            writer.WriteNullTerminatedString(this.DisplayName,this.Encoding);
            writer.WriteNullTerminatedString(this.AddressType,this.Encoding);
            writer.WriteNullTerminatedString(this.EmailAddress,this.Encoding);
            
        }
        /// <summary>
        /// Defines the OneOffRecipientEntryId enumeration.
        /// </summary>
        internal enum MacintoshSpecificEncodingValues
        {
            /// <summary>
            ///     BinHex encoded.
            /// </summary>
            BinHex = 0,

            /// <summary>
            ///     UUENCODED. Not valid if the message is in Multipurpose
            ///     Internet Mail Extensions (MIME) format, in which case
            ///     the flag will be ignored and BinHex used instead.
            /// </summary>
            UUENCODE = 2,

            /// <summary>
            ///     Apple Single encoded. Allowed only when the message format is MIME.
            /// </summary>
            AppleSingle = 1,

            /// <summary>
            ///     Apple Double encoded. Allowed only when the message format is MIME.
            /// </summary>
            AppleDouble = 3
        }

        /// <summary>
        /// Defines the OneOffRecipientEntryId enumeration.
        /// </summary>
        internal enum FormatValues
        {
            /// <summary>
            ///     Send a plain text message body.
            /// </summary>
            /// <remarks>
            ///     b'0011'
            /// </remarks>
            TextOnly = 12,

            /// <summary>
            ///     Send an HTML message body.
            /// </summary>
            /// <remarks>
            ///     b'0111'
            /// </remarks>
            HtmlOnly = 14,

            /// <summary>
            ///     Send a multipart/alternative body with both plain text and HTML.
            /// </summary>
            /// <remarks>
            ///     b'1011'
            /// </remarks>
            TextAndHtml = 15
        }
    }
}
