using System.Collections.Generic;

namespace DRIT.Mail.Msg.Office.Compound
{
    /// <summary>
    /// Defines the ICompoundStorage interface.
    /// </summary>
    internal interface ICompoundStorage : ICompoundEntry
    {
        /// <summary>
        /// The CreateStorage method.
        /// </summary>
        ICompoundStorage CreateStorage(string name);

        /// <summary>
        /// The EnsureStorage method.
        /// </summary>
        ICompoundStorage EnsureStorage(string name);

        /// <summary>
        /// The CreateStream method.
        /// </summary>
        ICompoundStream CreateStream(string name);

        /// <summary>
        /// The EnsureStream method.
        /// </summary>
        ICompoundStream EnsureStream(string name);

        /// <summary>
        /// The ContainsStorage method.
        /// </summary>
        bool ContainsStorage(string name);

        /// <summary>
        /// The ContainsStream method.
        /// </summary>
        bool ContainsStream(string name);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        IEnumerable<string> GetStorageNames();

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        IEnumerable<string> GetStreamNames();

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        ICompoundStorage GetStorage(string name);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        ICompoundStream GetStream(string name);

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        void RemoveStorage(string name);
    }
}
