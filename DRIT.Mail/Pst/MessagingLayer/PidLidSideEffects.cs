namespace DRIT.Mail.Pst.MessagingLayer
{
    using System;

    /// <summary>
    ///     The PidLidSideEffects property ([MS-OXPROPS] section 2.299) controls how a Message object is handled by the client in relation to certain user interface actions by the user, such as deleting a message.
    ///     This property is set to a bitwise OR of zero or more of the following flags.
    /// </summary>
    [Flags]
    internal enum PidLidSideEffects
    {
        /// <summary>
        ///     The client opens the Message object when deleting.
        /// </summary>
        seOpenToDelete = 0x00000001,

        /// <summary>
        ///     No UI is associated with the Message object.
        /// </summary>
        seNoFrame = 0x00000008,

        /// <summary>
        ///     The client moves the Message object to the Inbox folder when moving or copying to a Folder object with the PidTagContainerClass property ([MS-OXOCAL] section 2.2.11.1) set to "IPF.Note". 
        ///     For more details about the PidTagContainerClass property, see [MS-OXOSFLD] section 2.2.8.
        /// </summary>
        seCoerceToInbox = 0x00000010,

        /// <summary>
        ///     The client opens the Message object when copying to another folder.
        /// </summary>
        seOpenToCopy = 0x00000020,

        /// <summary>
        ///     The client opens the Message object when moving to another folder.
        /// </summary>
        seOpenToMove = 0x00000040,

        /// <summary>
        ///     The client opens the Message object when displaying context-sensitive commands, such as a context menu, to the end user.
        /// </summary>
        seOpenForCtxMenu = 0x00000100,

        /// <summary>
        ///     The client cannot undo a delete operation; this flag MUST NOT be set unless the seOpenToDelete flag is set.
        /// </summary>
        seCannotUndoDelete = 0x00000400,

        /// <summary>
        ///     The client cannot undo a copy operation; this flag MUST NOT be set unless the seOpenToCopy flag is set.
        /// </summary>
        seCannotUndoCopy = 0x00000800,

        /// <summary>
        ///     The client cannot undo a move operation; this flag MUST NOT be set unless the seOpenToMove flag is set.
        /// </summary>
        seCannotUndoMove = 0x00001000,

        /// <summary>
        ///     The Message object contains end-user script.
        /// </summary>
        seHasScript = 0x00002000,

        /// <summary>
        ///     The client opens the Message object to permanently delete it.
        /// </summary>
        seOpenToPermDelete = 0x00004000
    }
}
