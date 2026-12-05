namespace DRIT.Mail.Mapi.API.Messages
{
    using System;

    /// <summary>
    /// Defines the available side effects values.
    /// </summary>
    [Flags]
    public enum SideEffects
    {
        /// <summary>
        ///     The client opens the Message object when deleting.
        /// </summary>
        OpenToDelete,

        /// <summary>
        ///     No UI is associated with the Message object.
        /// </summary>
        NoFrame,

        /// <summary>
        ///     The client moves the Message object to the Inbox folder when 
        ///     moving or copying to a Folder object with the 
        ///     ContainerClass property set to "IPF.Note".
        /// </summary>
        CoerceToInbox = 0x00000010,

        /// <summary>
        ///     The client opens the Message object when copying to another folder.
        /// </summary>
        OpenToCopy = 0x00000020,

        /// <summary>
        ///     The client opens the Message object when moving to another folder.
        /// </summary>
        OpenToMove = 0x00000040,

        /// <summary>
        ///     The client opens the Message object when displaying context sensitive commands, such as a context menu, to the end user.
        /// </summary>
        OpenForCtxMenu = 0x00000100,

        /// <summary>
        ///     The client cannot undo a delete operation; this flag MUST NOT be set unless the seOpenToDelete flag is set.
        /// </summary>
        CannotUndoDelete = 0x00000400,

        /// <summary>
        ///     The client cannot undo a copy operation; this flag MUST NOT be set unless the seOpenToCopy flag is set.
        /// </summary>
        CannotUndoCopy = 0x00000800,

        /// <summary>
        ///     The client cannot undo a move operation; this flag MUST NOT be set unless the seOpenToMove flag is set.
        /// </summary>
        CannotUndoMove = 0x00001000,

        /// <summary>
        ///     The Message object contains end-user script.
        /// </summary>
        HasScript = 0x00002000,

        /// <summary>
        ///     The client opens the Message object to permanently delete it.
        /// </summary>
        OpenToPermDelete = 0x00004000
    }
}
