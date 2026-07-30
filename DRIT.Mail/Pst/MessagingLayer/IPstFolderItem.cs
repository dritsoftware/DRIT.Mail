using DRIT.Mail.Pst.NDBLayer;

namespace DRIT.Mail.Pst.MessagingLayer
{
    /// <summary>
///     Defines a folder item that can be deleted from its parent folder.
/// </summary>
internal interface IPstFolderItem
    {
        /// <summary>
        ///     Deletes this item from its parent folder.
        /// </summary>
        void Delete();
    }
}
