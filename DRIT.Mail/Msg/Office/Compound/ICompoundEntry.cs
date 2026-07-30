using System;

namespace DRIT.Mail.Msg.Office.Compound
{
    /// <summary>
    /// Defines the ICompoundEntry interface.
    /// </summary>
    internal interface ICompoundEntry : IDisposable
    {
        /// <summary>
        /// The Name method.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// The ObjectType method.
        /// </summary>
        int ObjectType { get; }
    }
}
