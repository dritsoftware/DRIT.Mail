using System;

namespace DRIT.Mail.Pst.API
{
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.MessagingLayer;

    /// <summary>
    ///     Represents a PST file-specific contact.
    ///     Extends <see cref="Contact"/> with PST-level property context persistence.
    /// </summary>
    public class PstContact : Contact
    {
        private PstMapiContact _pstMapiContact;

        /// <summary>
        ///     Initialises a new instance of <see cref="PstContact"/> backed by the given MAPI contact node.
        /// </summary>
        /// <param name="pstMapiContact">The underlying PST MAPI contact node.</param>
        public PstContact(PstMapiContact pstMapiContact)
            : base(pstMapiContact)
        {
            this._pstMapiContact = pstMapiContact;
        }

        /// <summary>
        ///     Creates a new <see cref="PstContact"/> with default property values applied.
        /// </summary>
        /// <param name="mapiContact">The underlying PST MAPI contact node.</param>
        /// <returns>A new <see cref="PstContact"/> instance with default values set.</returns>
        public static PstContact CreateNew(PstMapiContact mapiContact)
        {
            var contact = new PstContact(mapiContact);
            contact.SetDefaultValues();
            return contact;
        }

        internal PstMapiContact PstMapiContact
        {
            get
            {
                return this._pstMapiContact;
            }
        }

        /// <summary>
        ///     Persists all property changes to the underlying PST property context.
        /// </summary>
        public override void Save()
        {
            base.Save();

            this.PstMapiContact.PropertyContextMapiPropertyReaderWriter.PropertyContext.Write();
        }
    }
}
