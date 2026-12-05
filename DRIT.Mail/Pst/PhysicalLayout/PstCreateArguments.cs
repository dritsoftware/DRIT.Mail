namespace DRIT.Mail.Pst.PhysicalLayout
{
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    /// <summary>
    ///     Holds the options used when creating a new PST file.
    /// </summary>
    public class PstCreateArguments
    {
        /// <summary>
        ///     Initialises a new instance of <see cref="PstCreateArguments"/> with default settings:
        ///     <see cref="ClientSignatureType.Pst"/> and <see cref="NdbVersion.Unicode"/>.
        /// </summary>
        public PstCreateArguments():this(ClientSignatureType.Pst, NdbVersion.Unicode)
        {

        }

        /// <summary>
        ///     Initialises a new instance of <see cref="PstCreateArguments"/> with explicit format settings.
        /// </summary>
        /// <param name="clientSignatureType">The client signature type written into the PST header.</param>
        /// <param name="ndbVersion">The NDB layer version (ANSI, Unicode, or Unicode 4K) of the new file.</param>
        public PstCreateArguments(ClientSignatureType clientSignatureType, NdbVersion ndbVersion)
        {
            ClientSignatureType = clientSignatureType;
            NdbVersion = ndbVersion;
        }

        /// <summary>
        ///     Gets or sets the client signature type written into the PST file header.
        /// </summary>
        public ClientSignatureType ClientSignatureType { get; set; }

        /// <summary>
        ///     Gets or sets whether to create a completely empty PST.      
        /// </summary>
        internal bool Empty { get; set; }

        /// <summary>Gets or sets the NdbVersion value.</summary>
        public NdbVersion NdbVersion { get; set; }

        /// <summary>
        ///     Gets or sets how the data blocks of the new file are encoded. When it is not set the encoding is the one
        ///     Outlook uses for the format: <see cref="PstEncryption.Permutative"/> for ANSI and Unicode files and
        ///     <see cref="PstEncryption.None"/> for Unicode 4K files.
        /// </summary>
        public PstEncryption? Encryption { get; set; }
    }
}
