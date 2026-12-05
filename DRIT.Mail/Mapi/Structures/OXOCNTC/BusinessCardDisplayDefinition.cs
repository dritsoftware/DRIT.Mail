namespace DRIT.Mail.Mapi.Structures.OXOCNTC
{
    using DRIT.Mail.Pst.Shared.IO;
    using System.IO;

    /// <summary>
    /// Represents business card display definition data.
    /// </summary>
    internal struct BusinessCardDisplayDefinition
    {
        /// <summary>
        ///     An 8-bit value that specifies the major version number. This field MUST be set to 0x03 or greater.
        /// </summary>
        public byte MajorVersion;

        /// <summary>
        ///     An 8-bit value that specifies the minor version number. This field SHOULD be set to 0x00.
        /// </summary>
        public byte MinorVersion;

        /// <summary>
        ///     An 8-bit value that specifies the layout of the business card.
        /// </summary>
        public byte TemplateID;

        /// <summary>
        ///     An integer that specifies the number of FieldInfo structures, as 
        ///     specified in section 2.2.1.7.1.1, contained in the FieldInfoN field.
        /// </summary>
        public byte CountOfFields;

        /// <summary>
        ///     An integer that specifies the size, in bytes, of each FieldInfo structure 
        ///     that is contained in the FieldInfoN field. This field MUST be set to 16.
        /// </summary>
        public byte FieldInfoSize;

        /// <summary>
        ///     An integer that specifies the size, in bytes, of the ExtraInfo field.
        /// </summary>
        public byte ExtraInfoSize;

        /// <summary>
        ///     An 8-bit value that specifies the alignment of the image within the 
        ///     image area. If the value of the TemplateID field is 0x04, indicating a text-only card, this field 
        ///     is ignored.
        /// </summary>
        public byte ImageAlignment;

        /// <summary>
        ///     An 8-bit value that specifies the source of the image that is used for 
        ///     the business card. The business card can display up to one image on the card. That image can 
        ///     be obtained from either the contact photo, as specified in section 2.2.1.8.1, or the card 
        ///     picture, as specified in section 2.2.1.7.2. If the value of the ImageSource field is 0x00, the 
        ///     contact photo SHOULD be used; otherwise, the card picture SHOULD be used.
        /// </summary>
        public byte ImageSource;

        /// <summary>
        ///     A 32-bit value that specifies the background color of the business 
        ///     card. This field has the format 0x00BBGGRR, where the high byte is 0x00 and the three lower 
        ///     bytes, represented by BBGGRR, specify blue, green, and red intensities, respectively.
        /// </summary>
        public uint BackgroundColor;

        /// <summary>
        ///     An integer that specifies the percent of space that the image will occupy 
        ///     on the business card. The value of this field SHOULD be between 4 and 50. The value of this 
        ///     field is ignored for text-only cards (TemplateID field is set to 0x04) and background image 
        ///     cards (TemplateID field is set to 0x05).
        /// </summary>
        public byte ImageArea;

        /// <summary>
        ///     This field MUST be set to zero when sent and MUST be ignored when received.
        /// </summary>
        public uint Reserved;

        /// <summary>
        ///     An array of zero or more FieldInfo structures (section 2.2.1.7.1.1), 
        ///     each of which contains details about the text field of a business card. Each text field is 
        ///     associated with a user-customized label that is listed in the ExtraInfo field. The number of 
        ///     FieldInfo structures contained in this field is specified by the CountOfFields field.
        /// </summary>
        public BusinessCardFieldInfo[] FieldInfo;

        /// <summary>
        ///    An array of null-terminated Unicode strings, each of which specifies a 
        ///    business card label that has been provided by the user. Each business card label SHOULD be 
        ///    limited to 16 Unicode characters, including the terminating null character. Each business card 
        ///    label is associated with a text field of the business card and is referenced by the LabelOffset
        ///    field of one of the FieldInfo structures contained in the FieldInfoN field. The total size, in 
        ///    bytes, of the ExtraInfo field is specified by the ExtraInfoSize field.
        /// </summary>
        public string[] ExtraInfo;

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.MajorVersion = reader.ReadByte();
            this.MinorVersion = reader.ReadByte();
            this.TemplateID = reader.ReadByte();
            this.CountOfFields = reader.ReadByte();
            this.FieldInfoSize = reader.ReadByte();
            this.ExtraInfoSize = reader.ReadByte();
            this.ImageAlignment = reader.ReadByte();
            this.ImageSource = reader.ReadByte();
            this.BackgroundColor = reader.ReadUInt32();
            this.ImageArea = reader.ReadByte();
            this.Reserved = reader.ReadUInt32();
            this.FieldInfo = new BusinessCardFieldInfo[this.CountOfFields];
            for (int i = 0; i < this.CountOfFields; i++)
            {
                this.FieldInfo[i] = new BusinessCardFieldInfo();
                this.FieldInfo[i].Read(reader);
            }

            this.ExtraInfo = reader.ReadNullTerminatedUnicodeStrings(this.ExtraInfoSize);
        }


    }
}
