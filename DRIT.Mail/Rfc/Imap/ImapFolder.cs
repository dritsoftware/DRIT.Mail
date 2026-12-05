namespace DRIT.Mail.Rfc.Imap
{
    /// <summary>
    ///     Information about a single IMAP mailbox/folder as returned by LIST
    ///     or LSUB (RFC 9051 §6.3.8–§6.3.9). Immutable.
    /// </summary>
    public sealed class ImapFolder
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapFolder"/> class.
        /// </summary>
        /// <param name="name">The decoded mailbox name.</param>
        /// <param name="delimiter">The hierarchy separator character.</param>
        /// <param name="flags">The folder flags from the LIST response.</param>
        public ImapFolder(string name, string delimiter, ImapFolderFlags flags)
        {
            this.Name = name ?? string.Empty;
            this.Delimiter = delimiter ?? string.Empty;
            this.Flags = flags;
        }

        /// <summary>
        ///     Gets the decoded mailbox name (modified UTF-7 decoded).
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets the hierarchy separator character (usually <c>.</c> or
        ///     <c>/</c>), or empty if not advertised.
        /// </summary>
        public string Delimiter { get; }

        /// <summary>
        ///     Gets the folder flags (\Marked, \Noselect, \HasChildren, etc.).
        /// </summary>
        public ImapFolderFlags Flags { get; }
    }
}
