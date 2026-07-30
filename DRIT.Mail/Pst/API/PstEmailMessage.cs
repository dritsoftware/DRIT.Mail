using System;

namespace DRIT.Mail.Pst.API
{
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.MessagingLayer;

    /// <summary>
    ///     Represents a PST file-specific email message.
    ///     Extends <see cref="EmailMessage"/> with PST-level property context persistence.
    /// </summary>
    public class PstEmailMessage : EmailMessage
    {
        private PstMapiEmailMessage _pstMapiEmailMessage;

        /// <summary>
        ///     Wraps the given low-level PST email message node.
        /// </summary>
        /// <param name="pstMapiEmailMessage">The underlying PST MAPI email message.</param>
        public PstEmailMessage(PstMapiEmailMessage pstMapiEmailMessage)
            : base(pstMapiEmailMessage)
        {
            this._pstMapiEmailMessage = pstMapiEmailMessage;
        }

        internal PstMapiEmailMessage PstMapiEmailMessage
        {
            get
            {
                return this._pstMapiEmailMessage;
            }
        }

        /// <summary>
        ///     Saves MAPI property changes and writes the underlying property context
        ///     to the PST stream.
        /// </summary>
        public override void Save()
        {
            base.Save();

            this.PstMapiEmailMessage.PropertyContextMapiPropertyReaderWriter.PropertyContext.Write();
        }
    }
}
