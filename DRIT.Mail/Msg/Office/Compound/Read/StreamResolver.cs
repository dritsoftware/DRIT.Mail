using System;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Resolves stream data from a parsed compound file model.
    /// Handles the regular sector vs. mini stream path based on stream size.
    /// </summary>
    internal sealed class StreamResolver
    {
        private readonly CompoundFileModel _model;

        internal StreamResolver(CompoundFileModel model)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
        }

        /// <summary>
        /// Reads all data for the stream described by the given directory entry.
        /// </summary>
        internal byte[] ReadStream(DirectoryEntryModel entry)
        {
            // TODO: B07 - Implement stream resolution
            throw new NotImplementedException("StreamResolver.ReadStream is not yet implemented.");
        }

        /// <summary>
        /// Reads a range of data from the stream described by the given directory entry.
        /// </summary>
        internal byte[] ReadStreamRange(DirectoryEntryModel entry, long offset, int count)
        {
            // TODO: B07 - Implement ranged stream resolution
            throw new NotImplementedException("StreamResolver.ReadStreamRange is not yet implemented.");
        }
    }
}