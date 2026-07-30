namespace DRIT.Mail.Pst.MessagingLayer
{
    using System.Collections.Generic;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    /// <summary>
///     Represents a PST-backed MAPI appointment (calendar item).
/// </summary>
public class PstMapiAppointment : MapiAppointment
    {
        private PropertyContextMapiPropertyReaderWriter propertyContextMapiPropertyReaderWriter;

        private PstNodeAttachmentList _pstNodeAttachmentList;

        private PstRecipientList _pstRecipientList;

        internal PstMapiAppointment(PropertyContextMapiPropertyReaderWriter propertyContextMapiPropertyReaderWriter)
            : base(propertyContextMapiPropertyReaderWriter)
        {
            this.propertyContextMapiPropertyReaderWriter = propertyContextMapiPropertyReaderWriter;
            this._pstNodeAttachmentList = new PstNodeAttachmentList(this.propertyContextMapiPropertyReaderWriter);
            this._pstRecipientList = new PstRecipientList(this.propertyContextMapiPropertyReaderWriter);
        }

        internal PropertyContextMapiPropertyReaderWriter PropertyContextMapiPropertyReaderWriter
        {
            get
            {
                return this.propertyContextMapiPropertyReaderWriter;
            }
        }

        internal static PstMapiAppointment Get(AbstractPstFile file, Node node)
        {
            var contact = new PstMapiAppointment(new PropertyContextMapiPropertyReaderWriter(file, node));
            return contact;
        }

        /// <summary>
        ///     Writes the appointment's property context to the PST.
        /// </summary>
        public void Write()
        {
            this.PropertyContextMapiPropertyReaderWriter.PropertyContext.Write();
        }

        /// <summary>
        ///     Gets the attachment list for this appointment.
        /// </summary>
        public override IList<MapiAttachment> Attachments
        {
            get
            {
                return this._pstNodeAttachmentList;
            }
        }

        /// <summary>
        ///     Gets the recipient list for this appointment.
        /// </summary>
        public override IList<IMapiRecipient> Recipients
        {
            get
            {
                return this._pstRecipientList;
            }
        }
    }
}
