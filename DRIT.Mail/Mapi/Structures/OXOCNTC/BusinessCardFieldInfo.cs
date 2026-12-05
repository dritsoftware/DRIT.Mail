namespace DRIT.Mail.Mapi.Structures.OXOCNTC
{
    using System.IO;

    /// <summary>
    ///     The FieldInfo structure contains details about a text field on the business card.
    /// </summary>
    /// <remarks>
    ///     MS-OXOCNTC 2.2.1.7.1.1 FieldInfo Structure
    /// </remarks>
    internal struct BusinessCardFieldInfo
    {
        /// <summary>
        ///     A 16-bit value that specifies the property to be used for the text 
        ///     field. The value of the TextPropertyID field MUST be either 0x0000, representing an empty 
        ///     text field, or the property ID of one of the properties specified in section 2.2.1.7.1.1.1.
        /// </summary>
        public ushort TextPropertyID;

        /// <summary>
        ///     An 8-bit value that specifies the alignment and formatting for the text 
        ///     field. The following diagram shows the bits and their meanings. If none of the bits are set, the 
        ///     text field is displayed as a single line, left-aligned. The Right align and Center align bits MUST 
        ///     be mutually exclusive.
        /// </summary>
        public byte TextFormat;

        /// <summary>
        ///    An 8-bit value that specifies the alignment of a user-provided label that 
        ///    is associated with the text field. The following diagram shows the bits and their meanings. If 
        ///    none of the bits are set, the text field has no label. The Label to the right and Label to the left 
        ///    bits MUST be mutually exclusive.  
        /// </summary>
        public byte LabelFormat;

        /// <summary>
        ///     An integer that specifies the font size, in points, of the text field. The font 
        ///     size MUST be between 3 and 32. The font size MUST zero if the text field is displayed as an 
        ///     empty line.
        /// </summary>
        public byte FontSize;

        /// <summary>
        ///     This field MUST be set to zero when sent and MUST be ignored when received.
        /// </summary>
        public byte Reserved;

        /// <summary>
        ///     An integer that specifies the byte offset into the ExtraInfo field of the 
        ///     PidLidBusinessCardDisplayDefinition property (section 2.2.1.7.1). The offset points to the 
        ///     start of the label string in the ExtraInfo field. The offset MUST be less than the value of the 
        ///     ExtraInfoSize field, which specifies the total size of the ExtraInfo field. If the text field does 
        ///     not have a label, the value of the LabelOffset field MUST be 0xFFFE.
        /// </summary>
        public ushort LabelOffset;

        /// <summary>
        ///     An integer that specifies the color of the text field. The value of the 
        ///     ValueFontColor field has the format 0x00BBGGRR, where the high byte is 0x00, the next 
        ///     highest byte identifies the blue intensity, the next highest byte identifies the green intensity, 
        ///     and the lowest byte identifies the red intensity.
        /// </summary>
        public uint ValueFontColor;

        /// <summary>
        ///     An integer that specifies the color of the label. The value of the 
        ///     LabelFontColor field has the format 0x00BBGGRR, where the high byte is 0x00, the next 
        ///     highest byte identifies the blue intensity, the next highest byte identifies the green intensity, 
        ///     and the lowest byte identifies the red intensity.
        /// </summary>
        public uint LabelFontColor; 

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.TextPropertyID = reader.ReadUInt16();
            this.TextFormat = reader.ReadByte();
            this.LabelFormat = reader.ReadByte();
            this.FontSize = reader.ReadByte();
            this.Reserved = reader.ReadByte();
            this.LabelOffset = reader.ReadUInt16();
            this.ValueFontColor = reader.ReadUInt32();
            this.LabelFontColor = reader.ReadUInt32();
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.TextPropertyID);
            writer.Write(this.TextFormat);
            writer.Write(this.LabelFormat);
            writer.Write(this.FontSize);
            writer.Write(this.Reserved);
            writer.Write(this.LabelOffset);
            writer.Write(this.ValueFontColor);
            writer.Write(this.LabelFontColor);
        }
    }
}
