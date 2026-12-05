namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Represents a row in the Attachment Table.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-PST 2.4.6.1.1 Attachment Table Template
    /// </remarks>
    internal class AttachmentTableContextRow : AbstractTableContextRow
    {

        public AttachmentTableContextRow(TableContextReaderWriter tableContext,TableRow tableRow)
            : base(tableContext,tableRow)
        {

        }

        /// <summary>
        ///     Gets or sets file name of Attachment object.
        /// </summary>
        public string AttachFilename
        {
            get
            {
                return this.GetString(Constants.PidTagAttachFilename);
            }

            set
            {
                this.SetString(Constants.PidTagAttachFilename,value);
            }
        }

        /// <summary>
        ///     Gets or sets the attachment method.
        /// </summary>
        public int? AttachMethod
        {
            get
            {
                return this.GetInteger32(Constants.PidTagAttachMethod);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAttachMethod, value);
            }
        }

        /// <summary>
        ///     Gets or sets the size of attachment object.
        /// </summary>
        public int? AttachSize
        {
            get
            {
                return this.GetInteger32(Constants.PidTagAttachSize);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAttachSize, value);
            }
        }

        /// <summary>
        ///   Gets or sets the ltp row id value.
        /// </summary>
        public int? LtpRowId
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagLtpRowId);
            }

            set
            {
                this.SetInteger32(Constants.PidTagLtpRowId, value);
            }
        }

        /// <summary>
        ///   Gets or sets the LTP Row Version..  
        /// </summary>
        public int? LtpRowVer
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagLtpRowVer);
            }

            set
            {
                this.SetInteger32(Constants.PidTagLtpRowVer, value);
            }
        }

        /// <summary>
        ///     Gets or sets the rendering position of the attachment object.
        /// </summary>
        public int? RenderingPosition
        {
            get
            {
                return this.GetInteger32(Constants.PidTagRenderingPosition);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRenderingPosition,value);
            }
        }
    }
}
