namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    /// <summary>
///     Represents a PST-backed MAPI contact.
/// </summary>
public class PstMapiContact : MapiContact
    {
        private PropertyContextMapiPropertyReaderWriter propertyContextMapiPropertyReaderWriter;

        internal PstMapiContact(PropertyContextMapiPropertyReaderWriter propertyContextMapiPropertyReaderWriter)
            : base(propertyContextMapiPropertyReaderWriter)
        {
            this.propertyContextMapiPropertyReaderWriter = propertyContextMapiPropertyReaderWriter;
        }

        internal PropertyContextMapiPropertyReaderWriter PropertyContextMapiPropertyReaderWriter
        {
            get
            {
                return this.propertyContextMapiPropertyReaderWriter;
            }
        }

        /// <summary>
        ///     Gets a PstMapiContact for the specified existing node.
        /// </summary>
        /// <param name="file"></param>
        /// <param name="node"></param>
        /// <returns></returns>
        internal static PstMapiContact Get(AbstractPstFile file, Node node)
        {
            var contact = new PstMapiContact(new PropertyContextMapiPropertyReaderWriter(file, node));
            return contact;
        }

        /// <summary>
        ///     Writes the contact's property context to the PST.
        /// </summary>
        public void Write()
        {
            this.propertyContextMapiPropertyReaderWriter.PropertyContext.Write();
        }

    }
}
