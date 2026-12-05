namespace DRIT.Mail.Mapi
{
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Represents an attachment object.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXCMSG 2.2.2 Attachment Object Properties
    /// </remarks>
    public class MapiAttachment : AbstractMapiItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiAttachment"/> class.
        /// </summary>
        public MapiAttachment()
            : this(new StubMapiPropertyReaderWriter())
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiAttachment"/> class.
        /// </summary>
        /// <param name="readerWriter">The reader writer used by the operation.</param>
        internal MapiAttachment(AbstractMapiPropertyReaderWriter readerWriter)
            : base(readerWriter)
        {
        }

        /// <summary>
        ///     Gets or sets the size in bytes of the attachment object.
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.5 PidTagAttachSize Property
        /// </remarks>
        public int? AttachSize
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAttachSize);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAttachSize, value);
            }
        }

        /// <summary>
        ///     Gets or sets a number that identifies the Attachment object within its Message object.
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.6 PidTagAttachNumber Property
        /// </remarks>
        public int? AttachNumber
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAttachNumber);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAttachNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the contents of the file to be attached..
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.7 PidTagAttachDataBinary Property
        /// </remarks>
        public byte[] AttachDataBinary
        {
            get
            {
                return this.GetBinary(Constants.PidTagAttachDataBinary);
            }

            set
            {
                this.SetBinary(Constants.PidTagAttachDataBinary, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that represents the way the contents of an attachment are accessed.
        /// </summary>
        /// <remarks>
        ///     This property is set to one of the following values.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Flag name</term>
        ///             <term>Value</term>
        ///             <term>Description</term>
        ///         </listheader>
        ///         <item>
        ///             <term>afNone</term>
        ///             <term>0x00000000</term>
        ///             <term>The attachment has just been created.</term>
        ///         </item>
        ///         <item>
        ///             <term>afByValue</term>
        ///             <term>0x00000001</term>
        ///             <term>The AttachDataBinary property contains the attachment data.</term>
        ///         </item>
        ///         <item>
        ///             <term>afByReference</term>
        ///             <term>0x00000002</term>
        ///             <term>The AttachLongPathname property contains a fully qualified path identifying the attachment To recipients with access to a common file server.</term>
        ///         </item>
        ///         <item>
        ///             <term>afByReferenceOnly</term>
        ///             <term>0x00000004</term>
        ///             <term>
        ///                 The AttachLongPathname property contains a fully qualified path identifying the attachment.
        ///             </term>
        ///         </item>
        ///         <item>
        ///             <term>afEmbeddedMessage</term>
        ///             <term>0x00000005</term>
        ///             <term>
        ///                 The attachment is an embedded message.
        ///             </term>
        ///         </item>
        ///         <item>
        ///             <term>afStorage</term>
        ///             <term>0x00000006</term>
        ///             <term>The AttachDataObject property contains data in an application-specific format.</term>
        ///         </item>         
        ///     </list>
        ///     MS-OXCMSG 2.2.2.9 PidTagAttachMethod Property
        /// </remarks>
        public int? AttachMethod
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAttachMethod);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAttachMethod, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the full file name and extension of the Attachment object.
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.10 PidTagAttachLongFilename Property
        /// </remarks>
        public string AttachLongFilename
        {
            get
            {
                return this.GetString(Constants.PidTagAttachLongFilename);
            }

            set
            {
                this.SetString(Constants.PidTagAttachLongFilename, value);
            }
        }

        /// <summary>
        ///     Gets or sets the 8.3 name of the value of the AttachLongFilename property.
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.11 PidTagAttachFilename Property
        /// </remarks>
        public string AttachFilename
        {
            get
            {
                return this.GetString(Constants.PidTagAttachFilename);
            }

            set
            {
                this.SetString(Constants.PidTagAttachFilename, value);
            }
        }

        /// <summary>
        ///     Gets or sets a file name extension that indicates the document type of an attachment.
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.12 PidTagAttachExtension Property
        /// </remarks>
        public string AttachExtension
        {
            get
            {
                return this.GetString(Constants.PidTagAttachExtension);
            }

            set
            {
                this.SetString(Constants.PidTagAttachExtension, value);
            }
        }

        /// <summary>
        ///     Gets or sets the fully qualified path and file name with extension.
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.13 PidTagAttachLongPathname Property
        /// </remarks>
        public string AttachLongPathname
        {
            get
            {
                return this.GetString(Constants.PidTagAttachLongPathname);
            }

            set
            {
                this.SetString(Constants.PidTagAttachLongPathname, value);
            }
        }

        /// <summary>
        ///     Gets or sets the 8.3 name of the value of the AttachLongPathname property.
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.14 PidTagAttachPathname Property
        /// </remarks>
        public string AttachPathname
        {
            get
            {
                return this.GetString(Constants.PidTagAttachPathname);
            }

            set
            {
                this.SetString(Constants.PidTagAttachPathname, value);
            }
        }

        /// <summary>
        ///     Gets or sets the identifier information for the application that supplied the Attachment object's data.
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.15 PidTagAttachTag Property
        /// </remarks>
        public byte[] AttachTag
        {
            get
            {
                return this.GetBinary(Constants.PidTagAttachTag);
            }

            set
            {
                this.SetBinary(Constants.PidTagAttachTag, value);
            }
        }

        /// <summary>
        ///     Gets or sets an offset, in rendered characters, to use when rendering an attachment within the main message text.
        /// </summary>
        /// <remarks>
        ///     2.2.2.16 PidTagRenderingPosition Property
        /// </remarks>
        public int? RenderingPosition
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRenderingPosition);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRenderingPosition, value);
            }
        }

        /// <summary>
        ///     Gets or sets a Windows Metafile Format (WMF) metafile as specified in [MS-WMF] for the Attachment object.
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.17 PidTagAttachRendering Property
        /// </remarks>
        public byte[] AttachRendering
        {
            get
            {
                return this.GetBinary(Constants.PidTagAttachRendering);
            }

            set
            {
                this.SetBinary(Constants.PidTagAttachRendering, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates which body formats might reference this attachment when rendering data.
        /// </summary>
        /// <remarks>
        ///      <list type="table">
        ///         <listheader>
        ///             <term>Flag name</term>
        ///             <term>Value</term>
        ///             <term>Description</term>
        ///         </listheader>
        ///         <item>
        ///             <term>attInvisibleInHtml</term>
        ///             <term>0x00000001</term>
        ///             <term>The Attachment object is not available to be rendered in HTML.</term>
        ///         </item>
        ///         <item>
        ///             <term>attInvisibleInRtf</term>
        ///             <term>0x00000002</term>
        ///             <term>The Attachment object is not available to be rendered in RTF.</term>
        ///         </item>
        ///         <item>
        ///             <term>attRenderedInBody</term>
        ///             <term>0x00000004</term>
        ///             <term>The Attachment object is referenced and rendered within the HTML body of the associated Message object. More details are specified in the BodyHtml property.</term>
        ///         </item>
        ///     </list>
        ///     MS-OXCMSG 2.2.2.18 PidTagAttachFlags Property
        /// </remarks>
        public int? AttachFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAttachFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAttachFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the name of an attachment file, modified so that it can be correlated with TNEF messages, as specified in [MSOXTNEF].
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.19 PidTagAttachTransportName Property
        /// </remarks>
        public string AttachTransportName
        {
            get
            {
                return this.GetString(Constants.PidTagAttachTransportName);
            }

            set
            {
                this.SetString(Constants.PidTagAttachTransportName, value);
            }
        }

        /// <summary>
        ///     Gets or sets  encoding information about the Attachment object.
        /// </summary>
        /// <remarks>
        ///     If the attachment is in MacBinary format, this property is
        ///     set to "{0x2A,86,48,86,F7,14,03,0B,01}"; otherwise, it is unset. This property is used to indicate
        ///     that the attachment content, which is the value of the PidTagAttachDataBinary property (section
        ///     2.2.2.7), MUST be encoded in the MacBinary format, as specified in [MS-OXCMAIL]. 
        ///     <para>
        ///         MS-OXCMSG 2.2.2.20 PidTagAttachEncoding Property
        ///     </para>
        /// </remarks>
        public byte[] AttachEncoding
        {
            get
            {
                return this.GetBinary(Constants.PidTagAttachEncoding);
            }

            set
            {
                this.SetBinary(Constants.PidTagAttachEncoding, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that MUST be set to an empty string if the AttachEncoding property is unset..
        /// </summary>
        /// <remarks>
        ///     If the attachment is in MacBinary format, this property is
        ///     set to "{0x2A,86,48,86,F7,14,03,0B,01}"; otherwise, it is unset. This property is used to indicate
        ///     that the attachment content, which is the value of the PidTagAttachDataBinary property (section
        ///     2.2.2.7), MUST be encoded in the MacBinary format, as specified in [MS-OXCMAIL]. 
        ///     <para>
        ///         MS-OXCMSG 2.2.2.21 PidTagAttachAdditionalInformation Property
        ///     </para>
        /// </remarks>
        public byte[] AttachAdditionalInformation
        {
            get
            {
                return this.GetBinary(Constants.PidTagAttachAdditionalInformation);
            }

            set
            {
                this.SetBinary(Constants.PidTagAttachAdditionalInformation, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is the type of Message object to which this attachment is linked.
        /// </summary>
        /// <remarks>
        ///     This property MUST be set to 0x00000000 unless overridden by other protocols that extend the Message and Attachment Object Protocol as noted in section 1.4.
        ///     2.2.2.22 PidTagAttachmentLinkId Property
        /// </remarks>
        public int? AttachmentLinkId
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAttachmentLinkId);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAttachmentLinkId, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates special handling for this Attachment object.
        /// </summary>
        /// <remarks>
        ///     This property MUST be set to 0x00000000 unless overridden by other protocols that extend the Message and Attachment Object Protocol as noted in section 1.4.
        ///     <para>
        ///         2.2.2.23 PidTagAttachmentFlags Property
        ///     </para>
        /// </remarks>
        public int? AttachmentFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAttachmentFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAttachmentFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the attachment object is hidden from the end user.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         2.2.2.24 PidTagAttachmentHidden Property
        ///     </para>
        /// </remarks>
        public bool? AttachmentHidden
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagAttachmentHidden);
            }

            set
            {
                this.SetBoolean(Constants.PidTagAttachmentHidden, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the character set of messages for messages with a text body. 
        /// </summary>
        /// <remarks>
        ///     MS-OXCMSG 2.2.2.19 PidTagAttachTransportName Property
        /// </remarks>
        public string TextAttachmentCharset
        {
            get
            {
                return this.GetString(Constants.PidTagTextAttachmentCharset);
            }

            set
            {
                this.SetString(Constants.PidTagTextAttachmentCharset, value);
            }
        }

        #region 2.2.2.26 MIME Properties

        /// <summary>
        ///     Gets or sets a content-type MIME header
        /// </summary>
        /// <remarks>
        ///     MS-OXPROPS 2.593 PidTagAttachMimeTag
        /// </remarks>
        public string AttachMimeTag
        {
            get
            {
                return this.GetString(Constants.PidTagAttachMimeTag);
            }

            set
            {
                this.SetString(Constants.PidTagAttachMimeTag, value);
            }
        }

        /// <summary>
        ///     Gets or sets  a content identifier unique to the Message object that matches a corresponding "cid:" URI schema reference in the HTML body of the Message object.
        /// </summary>
        /// <remarks>
        ///     MS-OXPROPS 2.578 PidTagAttachContentId
        /// </remarks>
        public string AttachContentId
        {
            get
            {
                return this.GetString(Constants.PidTagAttachContentId);
            }

            set
            {
                this.SetString(Constants.PidTagAttachContentId, value);
            }
        }

        /// <summary>
        ///     Gets or sets a relative or full URI that matches a corresponding reference in the HTML body of a Message object.
        /// </summary>
        /// <remarks>
        ///     MS-OXPROPS 2.579 PidTagAttachContentLocation
        /// </remarks>
        public string AttachContentLocation
        {
            get
            {
                return this.GetString(Constants.PidTagAttachContentLocation);
            }

            set
            {
                this.SetString(Constants.PidTagAttachContentLocation, value);
            }
        }

        /// <summary>
        ///     Gets or sets the base of a relative URI.
        /// </summary>
        /// <remarks>
        ///     MS-OXPROPS 2.577 PidTagAttachContentBase
        /// </remarks>
        public string AttachContentBase
        {
            get
            {
                return this.GetString(Constants.PidTagAttachContentBase);
            }

            set
            {
                this.SetString(Constants.PidTagAttachContentBase, value);
            }
        }

        /// <summary>
        ///     Gets or sets the class name of an object that can display the contents of the message.
        /// </summary>
        /// <remarks>
        ///     MS-OXPROPS 2.596 PidTagAttachPayloadClass
        /// </remarks>
        public string AttachPayloadClass
        {
            get
            {
                return this.GetString(Constants.PidTagAttachPayloadClass);
            }

            set
            {
                this.SetString(Constants.PidTagAttachPayloadClass, value);
            }
        }

        /// <summary>
        ///     Gets or sets the GUID of the software component that can display the contents of the message.
        /// </summary>
        /// <remarks>
        ///     MS-OXPROPS 2.597 PidTagAttachPayloadProviderGuidString
        /// </remarks>
        public string AttachPayloadProviderGuidString
        {
            get
            {
                return this.GetString(Constants.PidTagAttachPayloadProviderGuidString);
            }

            set
            {
                this.SetString(Constants.PidTagAttachPayloadProviderGuidString, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Content-Type of the Mac attachment.
        /// </summary>
        /// <remarks>
        ///     MS-OXPROPS 2.368 PidNameAttachmentMacContentType
        /// </remarks>
        public string AttachmentMacContentType
        {
            get
            {
                return this.GetString(Constants.PidNameAttachmentMacContentType);
            }

            set
            {
                this.SetString(Constants.PidNameAttachmentMacContentType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the headers and resource fork data associated with the Mac attachment.
        /// </summary>
        /// <remarks>
        ///     MS-OXPROPS 2.369 PidNameAttachmentMacInfo
        /// </remarks>
        public string AttachmentMacInfo
        {
            get
            {
                return this.GetString(Constants.PidNameAttachmentMacInfo);
            }

            set
            {
                this.SetString(Constants.PidNameAttachmentMacInfo, value);
            }
        }
        #endregion

        /// <summary>
        /// Gets or sets the attachment contact photo value.
        /// </summary>
        public bool? AttachmentContactPhoto
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagAttachmentContactPhoto);
            }

            set
            {
                this.SetBoolean(Constants.PidTagAttachmentContactPhoto, value);
            }
        }

        /// <summary>
        ///     Gets the embedded message when <see cref="AttachMethod"/> is afEmbeddedMessage (5).
        ///     Null for regular file attachments.
        /// </summary>
        public MapiMessage EmbeddedMessage { get; set; }

        /// <summary>
        ///     Gets a value indicating whether this attachment is an embedded message.
        /// </summary>
        public bool IsEmbeddedMessage
        {
            get
            {
                return this.AttachMethod.HasValue && this.AttachMethod.Value == 5;
            }
        }
    }
}
