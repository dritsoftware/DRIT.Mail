using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Mapi.API
{
    /// <summary>
    /// Provides message flags functionality.
    /// </summary>
    public class MessageFlags
    {
        private MapiMessage _mapiMessage;

        /// <summary>
        /// Initializes a new instance of the <see cref="MessageFlags"/> class.
        /// </summary>
        /// <param name="mapiMessage">The mapi message used by the operation.</param>
        public MessageFlags(MapiMessage mapiMessage)
        {
            this._mapiMessage = mapiMessage;
        }

        /// <summary>
        /// Gets a value indicating whether this object has attachments.
        /// </summary>
        public bool HasAttachments
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfHasAttach) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfHasAttach);
            }
        }

        /// <summary>
        ///     The message is marked as having been read.
        /// </summary>
        public bool IsRead
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfRead) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfRead);
            }
        }

        /// <summary>
        ///     The message has not been modified since it was first saved (if unsent) or it was delivered (if sent).
        /// </summary>
        public bool IsUnmodified
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfUnmodified) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfUnmodified);
            }
        }

        /// <summary>
        ///    The message is marked for sending. 
        /// </summary>
        public bool IsSubmitted
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfSubmitted) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfSubmitted);
            }
        }

        /// <summary>
        ///     The message is still being composed and is treated as a Draft Message object.
        /// </summary>
        public bool IsUnsent
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfUnsent) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfUnsent);
            }
        }



        /// <summary>
        ///     The user receiving the message was also the user who sent the message.
        /// </summary>
        public bool IsFromMe
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfFromMe) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfFromMe);
            }
        }

        /// <summary>
        ///     The message is an FAI message.
        /// </summary>
        /// <remarks>
        ///     mfFAI 0x00000040
        /// </remarks>
        public bool IsAssociated
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfFAI) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfFAI);
            }
        }

        /// <summary>
        ///     The message includes a request for a resend operation with a non-delivery report.
        /// </summary>
        public bool IncludesRequestForResend
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfResend) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfResend);
            }
        }


        /// <summary>
        ///     The user who sent the message has requested notification when a recipient first reads it.
        /// </summary>
        public bool NotifyRead
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfNotifyRead) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfNotifyRead);
            }
        }

        /// <summary>
        ///     The user who sent the message has requested notification when a recipient deletes it before reading or the Message object expires.
        /// </summary>
        public bool NotifyUnread
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfNotifyUnread) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfNotifyUnread);
            }
        }

        /// <summary>
        ///     The message has been read at least once. This flag is set or cleared by the server whenever the mfRead flag is set or cleared. Clients SHOULD ignore this flag.
        /// </summary>
        public bool EverRead
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfEverRead) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfEverRead);
            }
        }

        /// <summary>
        ///     The incoming message arrived over the Internet and originated either outside the organization or from a source the gateway does not consider trusted.
        /// </summary>
        public bool IsFromInternet
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfInternet) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfInternet);
            }
        }

        /// <summary>
        ///     The incoming message arrived over an external link other than X.400 or the Internet. 
        ///     It originated either outside the organization or from a source the gateway does not consider trusted.
        /// </summary>
        public bool IsUntrusted
        {
            get
            {
                return (this._mapiMessage.MessageFlags & (uint)MessageFlagValues.mfUntrusted) != 0;
            }

            internal set
            {
                this.SetMessageFlagsValue(value, MessageFlagValues.mfUntrusted);
            }
        }

        private void SetMessageFlagsValue(bool value, MessageFlagValues flag)
        {
            if (!this._mapiMessage.MessageFlags.HasValue)
            {
                this._mapiMessage.MessageFlags = 0;
            }
            if (value)
            {
                this._mapiMessage.MessageFlags |= (int)flag;
            }
            else
            {
                this._mapiMessage.MessageFlags &= ~(int)flag;
            }
        }
    }
}
