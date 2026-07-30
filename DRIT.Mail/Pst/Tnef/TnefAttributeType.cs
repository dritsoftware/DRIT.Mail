namespace DRIT.Mail.Pst.Tnef
{
    // TNEF attributes
    internal enum TnefAttributeType : ushort
    {
        Owner = 0x0000,

        SentFor = 0x0001,

        Delegate = 0x0002,

        DateStart = 0x0006,

        DateEnd = 0x0007,

        AIDOwner = 0x0008,

        Requestres = 0x0009,

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     2.1.3.3.3 attFrom Attribute
        /// </remarks>
        From = 0x8000,

        Subject = 0x8004,

        DateSent = 0x8005,

        DateRecd = 0x8006,

        MessageStatus = 0x8007,

        MessageClass = 0x8008,

        MessageId = 0x8009,

        ParentId = 0x800a,

        ConversationId = 0x800b,

        Body = 0x800c,

        Priority = 0x800d,

        AttachData = 0x800f,

        AttachTitle = 0x8010,

        AttachMetafile = 0x8011,

        AttachCreateDate = 0x8012,

        AttachModifyDate = 0x8013,

        DateModified = 0x8020,

        AttachTransportFilename = 0x9001,

        /// <summary>
        ///     The attAttachRendData attribute is an attachment-level attribute that contains a structure of
        ///     information that can be used for rendering the attachment in the body.
        /// </summary>
        AttachRendData = 0x9002,

        MapiProps = 0x9003,

        RecipTable = 0x9004,

        Attachment = 0x9005,

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     2.1.3.3.1 attTnefVersion Attribute
        /// </remarks>
        TnefVersion = 0x9006,

        /// <summary>
        ///     The attOemCodepage attribute contains the code page used by the TNEF Writer for all attribute
        ///     string values, and for any ANSI strings in the encapsulated message properties. For more
        ///     information about code page handling, see section 2.1.3.5.1.
        /// </summary>
        /// <remarks>
        ///     2.1.3.3.2 attOemCodepage Attribute
        /// </remarks>
        OemCodepage = 0x9007,

        OriginalMessageClass = 0x9008
    }
}
