namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;

    internal class ReceiveFoldersTableContextRow : AbstractTableContextRow
    {

        public ReceiveFoldersTableContextRow(TableContextReaderWriter tableContext, TableRow tableRow)
            : base(tableContext, tableRow)
        {

        }

        public string MessageClass
        {
            get
            {
                return this.GetString(Constants.PidTagMessageClass);
            }

            set
            {
                this.SetString(Constants.PidTagMessageClass, value);
            }
        }

        
        public int? ProfileTransportFlags
        {
            get
            {
                return this.GetInteger32(MapiPropertyNames.PR_PROFILE_TRANSPORT_FLAGS);
            }

            set
            {
                this.SetInteger32(MapiPropertyNames.PR_PROFILE_TRANSPORT_FLAGS, value);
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
    }
}
