using System;
using System.IO;
using DRIT.Mail.Msg.Office.Compound.Model;
using DRIT.Mail.Msg.Office.Compound.Read;

namespace DRIT.Mail.Msg.Office.Compound.Interop
{
    /// <summary>
    /// Static factory for opening compound files.
    /// </summary>
    internal static class CompoundFileFactory
    {
        /// <summary>
        /// Opens a compound file for read-only access.
        /// </summary>
        /// <param name="fileName">The file or path to process.</param>
        internal static ICompoundFile OpenRead(string fileName)
        {
            if (fileName == null)
                throw new ArgumentNullException(nameof(fileName));

            var stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
            return OpenRead(stream);
        }

        /// <summary>
        /// Opens a compound file from a stream for read-only access.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        internal static ICompoundFile OpenRead(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            var reader = new CompoundFileReader(stream);
            var model = reader.Read();
            return new CompoundFileAdapter(model, stream);
        }
    }
}
