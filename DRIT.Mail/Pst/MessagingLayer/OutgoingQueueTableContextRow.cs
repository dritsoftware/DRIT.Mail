using System;

namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;

    internal class OutgoingQueueTableContextRow : AbstractTableContextRow
    {

        public OutgoingQueueTableContextRow(TableContextReaderWriter tableContext, TableRow tableRow)
            : base(tableContext, tableRow)
        {

        }

        public DateTime? ClientSubmitTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagClientSubmitTime);
            }

            set
            {
                this.SetTime(Constants.PidTagClientSubmitTime, value);
            }
        }

        public DateTime? DeferredDeliveryTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagDeferredDeliveryTime);
            }

            set
            {
                this.SetTime(Constants.PidTagDeferredDeliveryTime, value);
            }
        }

        public string NextSendAcct
        {
            get
            {
                return this.GetString(Constants.PidTagNextSendAcct);
            }

            set
            {
                this.SetString(Constants.PidTagNextSendAcct, value);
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

        public int? LtpParentNid
        {
            get
            {
                return this.GetInteger32((ushort)PstPropertyTag.PidTagLtpParentNid);
            }

            set
            {
                this.SetInteger32((ushort)PstPropertyTag.PidTagLtpParentNid, value);
            }
        }

        public int? MessageFlags
        {
            get
            {
                return this.GetInteger32(Constants.PidTagMessageFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagMessageFlags, value);
            }
        }

        public int? SpoolerStatus
        {
            get
            {
                return this.GetInteger32(Constants.PidTagSpoolerStatus);
            }

            set
            {
                this.SetInteger32(Constants.PidTagSpoolerStatus, value);
            }
        }

        public int? SubmitFlags
        {
            get
            {
                return this.GetInteger32(Constants.PidTagSubmitFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagSubmitFlags, value);
            }
        }
    }
}
