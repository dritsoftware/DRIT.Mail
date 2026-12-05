using System.IO;

namespace DRIT.Mail
{
    using DRIT.Mail.Mapi;

/// <summary>
    /// Represents a mail message loaded from a file or stream, providing access
    /// to its underlying <see cref="MapiMessage"/> representation and the ability
    /// to save it back to disk.
    /// </summary>
    /// <remarks>
    /// Disposing the message releases what it holds (the data of a loaded MSG). A message of a PST belongs to the PST
    /// file, which the caller disposes.
    /// </remarks>
    public interface IMailMessage : System.IDisposable
    {
        /// <summary>
        /// Gets the underlying <see cref="MapiMessage"/> representation of this message.
        /// </summary>
        MapiMessage MapiMessage { get; }

        /// <summary>
        /// Gets the format from which this message was originally loaded.
        /// </summary>
        MailMessageFormat SourceFormat { get; }

        /// <summary>
        /// Saves the message to the specified file in the given format.
        /// </summary>
        /// <param name="fileName">The path of the file to save to.</param>
        /// <param name="format">The target format.</param>
        void Save(string fileName, MailMessageFormat format);

        /// <summary>
        /// Saves the message to the specified stream in the given format.
        /// </summary>
        /// <param name="stream">The stream to write to.</param>
        /// <param name="format">The target format.</param>
        void Save(Stream stream, MailMessageFormat format);
    }
}
