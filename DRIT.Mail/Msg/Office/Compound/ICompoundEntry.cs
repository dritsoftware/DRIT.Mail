using System;

namespace DRIT.Mail.Msg.Office.Compound
{
    /// <summary>
    /// Defines operations for icompound entry.
    /// </summary>
    internal interface ICompoundEntry : IDisposable
    {
        /// <summary>
        /// Gets or sets the name value.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets or sets the object type value.
        /// </summary>
        int ObjectType { get; }
    }
}
