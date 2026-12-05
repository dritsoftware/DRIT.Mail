using System;
using System.Collections.Generic;

namespace DRIT.Mail.Msg
{
    using System.Collections;

    using DRIT.Mail.Mapi;

    /// <summary>
    ///     The embedded messages of a MSG message: the messages that are the attachments of the method "embedded message".
    /// </summary>
    /// <remarks>
    ///     This is a view of <see cref="MsgAttachmentList"/>, not a second list: an embedded message that is added is an
    ///     attachment, one that is removed is gone from the attachments. The messages that are added are copied (the list has
    ///     the copy, not the message that was passed).
    /// </remarks>
    public class MsgEmbeddedMessageList : IList<MsgMapiMessage>
    {
        private readonly MsgAttachmentList _attachments;

        internal MsgEmbeddedMessageList(MsgAttachmentList attachments)
        {
            this._attachments = attachments;
        }

        private static MapiAttachment AttachmentOf(MsgMapiMessage message)
        {
            return new MapiAttachment { AttachMethod = MsgConstants.ATTACH_EMBEDDED_MSG, EmbeddedMessage = message };
        }

        /// <summary>The positions in the attachments of the attachments that are embedded messages.</summary>
        private List<int> Positions()
        {
            var positions = new List<int>();
            for (int i = 0; i < this._attachments.Count; i++)
            {
                if (this._attachments[i].EmbeddedMessage is MsgMapiMessage)
                {
                    positions.Add(i);
                }
            }

            return positions;
        }

        private MsgMapiMessage MessageAt(int position)
        {
            return (MsgMapiMessage)this._attachments[position].EmbeddedMessage;
        }

        /// <summary>
        /// Gets the enumerator.
        /// </summary>
        public IEnumerator<MsgMapiMessage> GetEnumerator()
        {
            var messages = new List<MsgMapiMessage>();
            foreach (int position in this.Positions())
            {
                messages.Add(this.MessageAt(position));
            }

            return messages.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        /// <summary>
        /// Adds a copy of the message as an attachment.
        /// </summary>
        /// <param name="item">The message.</param>
        public void Add(MsgMapiMessage item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            this._attachments.Add(AttachmentOf(item));
        }

        /// <summary>
        /// Removes the attachments that are embedded messages.
        /// </summary>
        public void Clear()
        {
            var positions = this.Positions();
            for (int i = positions.Count - 1; i >= 0; i--)
            {
                this._attachments.RemoveAt(positions[i]);
            }
        }

        /// <summary>
        /// Processes the contains data.
        /// </summary>
        /// <param name="item">The item to process.</param>
        public bool Contains(MsgMapiMessage item)
        {
            return this.IndexOf(item) >= 0;
        }

        /// <summary>
        /// Copies the messages to an array.
        /// </summary>
        /// <param name="array">The array.</param>
        /// <param name="arrayIndex">The index in the array that the first message goes to.</param>
        public void CopyTo(MsgMapiMessage[] array, int arrayIndex)
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof(array));
            }

            if (arrayIndex < 0 || arrayIndex > array.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(arrayIndex));
            }

            var positions = this.Positions();
            if (array.Length - arrayIndex < positions.Count)
            {
                throw new ArgumentException("The array is too small for the messages.", nameof(array));
            }

            for (int i = 0; i < positions.Count; i++)
            {
                array[arrayIndex + i] = this.MessageAt(positions[i]);
            }
        }

        /// <summary>
        /// Removes the attachment that has the message.
        /// </summary>
        /// <param name="item">The message.</param>
        /// <returns><see langword="false"/> when the list does not have the message.</returns>
        public bool Remove(MsgMapiMessage item)
        {
            int index = this.IndexOf(item);
            if (index < 0)
            {
                return false;
            }

            this.RemoveAt(index);
            return true;
        }

        /// <summary>
        /// Gets the number of embedded messages.
        /// </summary>
        public int Count
        {
            get
            {
                return this.Positions().Count;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this object is read only.
        /// </summary>
        public bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        /// <summary>
        /// Gets the index of a message.
        /// </summary>
        /// <param name="item">The message.</param>
        public int IndexOf(MsgMapiMessage item)
        {
            var positions = this.Positions();
            for (int i = 0; i < positions.Count; i++)
            {
                if (ReferenceEquals(this.MessageAt(positions[i]), item))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Inserts a copy of a message as an attachment before the embedded message at the index.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="item">The message.</param>
        public void Insert(int index, MsgMapiMessage item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            var positions = this.Positions();
            if (index < 0 || index > positions.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            if (index == positions.Count)
            {
                this._attachments.Add(AttachmentOf(item));
            }
            else
            {
                this._attachments.Insert(positions[index], AttachmentOf(item));
            }
        }

        /// <summary>
        /// Removes the attachment of the embedded message at an index.
        /// </summary>
        /// <param name="index">The index.</param>
        public void RemoveAt(int index)
        {
            var positions = this.Positions();
            if (index < 0 || index >= positions.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            this._attachments.RemoveAt(positions[index]);
        }

        /// <summary>
        /// Gets an embedded message; setting replaces its attachment with a copy of the message.
        /// </summary>
        public MsgMapiMessage this[int index]
        {
            get
            {
                var positions = this.Positions();
                if (index < 0 || index >= positions.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }

                return this.MessageAt(positions[index]);
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                var positions = this.Positions();
                if (index < 0 || index >= positions.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }

                this._attachments[positions[index]] = AttachmentOf(value);
            }
        }
    }
}
