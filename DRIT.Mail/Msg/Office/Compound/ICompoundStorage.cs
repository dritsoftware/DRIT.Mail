using System.Collections.Generic;

namespace DRIT.Mail.Msg.Office.Compound
{
    /// <summary>
    /// Defines operations for icompound storage.
    /// </summary>
    internal interface ICompoundStorage : ICompoundEntry
    {
        /// <summary>
        /// Creates the storage.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        ICompoundStorage CreateStorage(string name);

        /// <summary>
        /// Processes the ensure storage data.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        ICompoundStorage EnsureStorage(string name);

        /// <summary>
        /// Creates the stream.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        ICompoundStream CreateStream(string name);

        /// <summary>
        /// Processes the ensure stream data.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        ICompoundStream EnsureStream(string name);

        /// <summary>
        /// Processes the contains storage data.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        bool ContainsStorage(string name);

        /// <summary>
        /// Processes the contains stream data.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        bool ContainsStream(string name);

        /// <summary>
        /// Gets the storage names.
        /// </summary>
        IEnumerable<string> GetStorageNames();

        /// <summary>
        /// Gets the stream names.
        /// </summary>
        IEnumerable<string> GetStreamNames();

        /// <summary>
        /// Gets the storage.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        ICompoundStorage GetStorage(string name);

        /// <summary>
        /// Gets the stream.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        ICompoundStream GetStream(string name);

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        void RemoveStorage(string name);

        /// <summary>
        ///     Gives an entry of this storage (a storage or a stream) another name; the entry keeps what is in it.
        /// </summary>
        /// <param name="name">The name that the entry has.</param>
        /// <param name="newName">The name that it gets; no other entry of the storage has it.</param>
        void RenameChild(string name, string newName);
    }
}
