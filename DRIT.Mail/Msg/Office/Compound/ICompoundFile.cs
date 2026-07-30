using System;

namespace DRIT.Mail.Msg.Office.Compound
{
    /// <summary>
    /// Defines the ICompoundFile interface.
    /// </summary>
    internal interface ICompoundFile : IDisposable
    {
        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        ICompoundStorage GetRootStorage();

        /// <summary>
        /// Saves the data to the specified destination.
        /// </summary>
        void Save();
    }
}
