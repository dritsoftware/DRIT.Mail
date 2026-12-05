using System.IO;

namespace DRIT.Mail.Msg.Office.Compound
{
    /// <summary>
    /// Defines operations for icompound file factory.
    /// </summary>
    internal interface ICompoundFileFactory
    {
        /// <summary>
        /// Creates a new instance.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        ICompoundFile Create(Stream stream);

        /// <summary>
        /// Creates a new instance.
        /// </summary>
        /// <param name="fileName">The file or path to process.</param>
        ICompoundFile Create(string fileName);

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        /// <param name="fileName">The file or path to process.</param>
        ICompoundFile Load(string fileName);

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        ICompoundFile Load(Stream stream);
    }
}
