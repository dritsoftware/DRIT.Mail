using System.IO;

namespace DRIT.Mail.Msg.Office.Compound
{
    /// <summary>
    /// Defines the ICompoundFileFactory interface.
    /// </summary>
    internal interface ICompoundFileFactory
    {
        /// <summary>
        /// Creates a new instance.
        /// </summary>
        ICompoundFile Create(Stream stream);

        /// <summary>
        /// Creates a new instance.
        /// </summary>
        ICompoundFile Create(string fileName);

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        ICompoundFile Load(string fileName);

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        ICompoundFile Load(Stream stream);
    }
}
