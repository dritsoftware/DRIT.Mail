namespace DRIT.Mail.Mapi.Structures.OXOMSG
{
    using System.IO;
    using System.Text;

    using DRIT.Mail.Mapi.Structures.OXCDATA;
    using DRIT.Mail.Mapi.Structures.OXCDATA;

    /// <summary>
    ///     Contains the data that is used to correlate the report and the original message. 
    ///     The property can be absent if the sender does not request a reply or response to the original e-mail message. 
    /// </summary>
    /// <remarks>
    ///     2.2.2.22 PidTagReportTag Property
    /// </remarks>
    internal class ReportTag
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReportTag"/> class.
        /// </summary>
        public ReportTag()
        {
            this.Cookie = "PCDFEB09";
        }

        /// <summary>
        ///     A null-terminated string of nine characters used for validation; set to "PCDFEB09".
        /// </summary>
        public string Cookie;

        /// <summary>
        ///     This field specifies the version. If the SearchFolderEntryId field is present, this field MUST be set to 0x00020001; 
        ///     otherwise, this field MUST be set to 0x00010001.
        /// </summary>
        public uint Version;

        /// <summary>
        ///     Size of the StoreEntryId field.
        /// </summary>
        public int StoreEntryIdSize;

        /// <summary>
        ///     This field specifies the entry ID of the mailbox that
        ///     contains the original message. If the value of the StoreEntryIdSize field is 0x00000000, this
        ///     field is omitted. If the value is not zero, this field is filled with the number of bytes specified by
        ///     the StoreEntryIdSize field.
        /// </summary>
        public StoreObjectEntryID StoreEntryId;

        /// <summary>
        ///     Size of the FolderEntryId field.
        /// </summary>
        public int FolderEntryIdSize;

        /// <summary>
        ///     This field specifies the entry ID of the folder that contains the
        ///     original message. If the value of the FolderEntryIdSize field is 0x00000000, this field is
        ///     omitted. If the value is not zero, the field is filled with the number of bytes specified by the
        ///     FolderEntryIdSize field.
        /// </summary>
        public FolderEntryID FolderEntryId;

        /// <summary>
        ///     Size of the MessageEntryId field.
        /// </summary>
        public int MessageEntryIdSize;

        /// <summary>
        ///     This field specifies the entry ID of the original message. If the
        ///     value of the MessageEntryIdSize field is 0x00000000, this field is omitted. If the value is
        ///     not zero, the field is filled with the number of bytes specified by the MessageEntryIdSize
        ///     field.
        /// </summary>
        public MessageEntryID MessageEntryId;

        /// <summary>
        ///     Size of the SearchFolderEntryId field.
        /// </summary>
        public int SearchFolderEntryIdSize;

        /// <summary>
        ///     This field specifies the entry ID of an alternate folder that
        ///     contains the original message. If the value of the SearchFolderEntryIdSize field is
        ///     0x00000000, this field is omitted. If the value is not zero, the field is filled with the number of
        ///     bytes specified by the SearchFolderEntryIdSize field.
        /// </summary>
        public FolderEntryID SearchFolderEntryId;

        /// <summary>
        ///     Size of the MessageSearchKey field.
        /// </summary>
        public int MessageSearchKeySize;

        /// <summary>
        ///     This field specifies the search key of the original message. 
        /// </summary>
        public byte[] MessageSearchKey;

        /// <summary>
        ///     Number of characters in the ANSI Text field.
        /// </summary>
        public int ANSITextSize;

        /// <summary>
        ///     The subject of the original message. 
        /// </summary>
        public string ANSIText;

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.Cookie = Encoding.ASCII.GetString(reader.ReadBytes(9)).TrimEnd('\0');
            this.Version = reader.ReadUInt32();
            this.StoreEntryIdSize = reader.ReadInt32();
            if (this.StoreEntryIdSize > 0)
            {
                this.StoreEntryId = new StoreObjectEntryID(DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.StoreEntryIdSize));
            }

            this.FolderEntryIdSize = reader.ReadInt32();
            if (this.FolderEntryIdSize > 0)
            {
                this.FolderEntryId = new FolderEntryID(DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.FolderEntryIdSize));
            }

            this.MessageEntryIdSize = reader.ReadInt32();
            if (this.MessageEntryIdSize > 0)
            {
                this.MessageEntryId = new MessageEntryID(DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.MessageEntryIdSize));
            }

            this.SearchFolderEntryIdSize = reader.ReadInt32();
            if (this.SearchFolderEntryIdSize > 0)
            {
                this.SearchFolderEntryId = new FolderEntryID(DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.SearchFolderEntryIdSize));
            }

            this.MessageSearchKeySize = reader.ReadInt32();
            if (this.MessageSearchKeySize > 0)
            {
                this.MessageSearchKey = DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.MessageSearchKeySize);
            }

            this.ANSITextSize = reader.ReadInt32();
            if (this.ANSITextSize > 0)
            {
                this.ANSIText = Encoding.ASCII.GetString(DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.ANSITextSize));
            }
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(Encoding.ASCII.GetBytes(this.Cookie + '\0'));
        }
    }
}
