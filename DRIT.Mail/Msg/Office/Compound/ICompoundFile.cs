using System;

namespace DRIT.Mail.Msg.Office.Compound
{
    /// <summary>
    /// Defines operations for icompound file.
    /// </summary>
    internal interface ICompoundFile : IDisposable
    {
        /// <summary>
        /// Gets the root storage.
        /// </summary>
        ICompoundStorage GetRootStorage();

        /// <summary>
        /// Saves the data to the specified destination.
        /// </summary>
        void Save();
    }
}
