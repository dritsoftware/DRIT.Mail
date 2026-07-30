namespace DRIT.Mail.Pst.API
{
    using System.Collections.Generic;

    /// <summary>
    ///     Validates the structural and required-property integrity of a <see cref="MessageStore"/>.
    /// </summary>
    internal class MessageStoreValidator
    {
        private MessageStore _messageStore;

        /// <summary>
        ///     Initialises a new instance of <see cref="MessageStoreValidator"/> for the given message store.
        /// </summary>
        /// <param name="messageStore">The <see cref="MessageStore"/> to validate.</param>
        public MessageStoreValidator(MessageStore messageStore)
        {
            this._messageStore = messageStore;
        }

        /// <summary>
        ///     Enumerates the structural errors found in the message store.
        /// </summary>
        /// <returns>
        ///     A sequence of human-readable error strings; empty if the store passes all checks.
        /// </returns>
        public IEnumerable<string> GetValidationErrors()
        {
            var result = new List<string>();
            if (this._messageStore.PstMessageStore.IpmSubTreeEntryId == null)
            {
                result.Add("PR_IPM_SUBTREE_ENTRYID");
            }
            return result;
        }
    }
}
