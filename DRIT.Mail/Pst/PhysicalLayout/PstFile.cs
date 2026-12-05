using System;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.IO;
    using DRIT.Mail.Pst.Validation;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    /// <summary>
    /// Provides pst file functionality.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Thread safety: an instance, and everything that is read from it (folders, messages, attachments and the
    ///         streams of their data), must only be used by one thread at a time. Nothing is locked, and the file
    ///         stream is shared by all reads: use one <see cref="PstFile" /> for each thread, or lock around every
    ///         use of one.
    ///     </para>
    ///     <para>
    ///         Instances that work on different streams do not share anything that is changed, so they can be used
    ///         on different threads at the same time. Two instances must not work on the same stream or the same
    ///         file path for writing. For reading, open the file again with <see cref="OpenRead" /> in each
    ///         thread: it allows other readers.
    ///     </para>
    /// </remarks>
    public class PstFile : AbstractPstFile
    {
        private string _fileFullName;

        /// <summary>
        /// Initializes a new instance of the <see cref="PstFile"/> class.
        /// </summary>
        public PstFile():this(new MemoryStream())
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PstFile"/> class.
        /// </summary>
        /// <param name="createArguments">The create arguments used by the operation.</param>
        public PstFile(PstCreateArguments createArguments)
            : this(new MemoryStream(),createArguments)
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PstFile"/> class.
        /// </summary>
        /// <param name="fileFullName">The file full name used by the operation.</param>
        public PstFile(string fileFullName)
            : this(CreateFileStream(fileFullName))
        {
            _fileFullName = fileFullName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PstFile"/> class.
        /// </summary>
        /// <param name="fileFullName">The file full name used by the operation.</param>
        /// <param name="createArguments">The create arguments used by the operation.</param>
        public PstFile(string fileFullName, PstCreateArguments createArguments)
            : this(CreateFileStream(fileFullName), createArguments)
        {
            _fileFullName = fileFullName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PstFile"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public PstFile(Stream stream)
            : this(stream, CreatePstFactory(stream))
        {
            
        }

        //internal PstFile(Stream stream, )
        //{
            
        //}

        /// <summary>
        /// Initializes a new instance of the <see cref="PstFile"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="createArguments">The create arguments used by the operation.</param>
        public PstFile(Stream stream, PstCreateArguments createArguments)
            : this(stream, CreatePstFactory(createArguments),createArguments)
        {

        }

        internal PstFile(Stream stream, IPstFactory pstFactory)
            : base(stream, pstFactory)
        {
        }

        internal PstFile(Stream stream, IPstFactory pstFactory, PstCreateArguments createArguments)
            : base(stream, pstFactory, createArguments)
        {
        }

        /// <summary>
        /// Processes the clone from data.
        /// </summary>
        /// <param name="fileFullName">The file full name used by the operation.</param>
        /// <param name="cloneFromFileName">The clone from file name used by the operation.</param>
        /// <param name="cloneOptions">The options controlling the operation.</param>
        public static PstFile CloneFrom(string fileFullName, string cloneFromFileName, PstCloneOptions cloneOptions)
        {
            // Open the source first, read-only: a missing source must not leave a new empty destination behind, and
            // the source is only read, so it needs no write access and has to be closed again.
            using (var source = OpenRead(cloneFromFileName))
            {
                var result = CreateBlankFor(CreateFileStream(fileFullName), source, cloneOptions);
                try
                {
                    result.From(source, cloneOptions);
                }
                catch
                {
                    result.Dispose();
                    throw;
                }

                return result;
            }
        }

        /// <summary>
        /// Processes the clone from data.
        /// </summary>
        /// <param name="fileFullName">The file full name used by the operation.</param>
        /// <param name="cloneFromFile">The clone from file used by the operation.</param>
        public static PstFile CloneFrom(string fileFullName, AbstractPstFile cloneFromFile)
        {
            return CloneFrom(fileFullName, cloneFromFile, new PstCloneOptions());
        }

        /// <summary>
        /// Processes the clone from data.
        /// </summary>
        /// <param name="fileFullName">The file full name used by the operation.</param>
        /// <param name="cloneFromFile">The clone from file used by the operation.</param>
        /// <param name="cloneOptions">The options controlling the operation.</param>
        public static PstFile CloneFrom(string fileFullName, AbstractPstFile cloneFromFile, PstCloneOptions cloneOptions)
        {
            var result = CreateBlankFor(CreateFileStream(fileFullName), cloneFromFile, cloneOptions);
            try
            {
                result.From(cloneFromFile, cloneOptions);
            }
            catch
            {
                result.Dispose();
                throw;
            }

            return result;
        }

        /// <summary>
        ///     Opens an existing PST file for reading only.
        /// </summary>
        /// <param name="fileFullName">The path of the PST file.</param>
        /// <returns>A <see cref="PstFile"/> that owns the file stream and closes it when disposed.</returns>
        /// <remarks>
        ///     The file is opened with read access only and allows other readers and writers, so a read-only file or one
        ///     that another program has open for reading can be read. Unlike the <see cref="PstFile(string)"/>
        ///     constructor it never creates a file: a missing path throws <see cref="FileNotFoundException"/>, and an
        ///     empty file throws <see cref="InvalidDataException"/>. Changing a file opened this way throws
        ///     <see cref="InvalidOperationException"/>.
        /// </remarks>
        public static PstFile OpenRead(string fileFullName)
        {
            if (fileFullName == null)
            {
                throw new ArgumentNullException(nameof(fileFullName));
            }

            var stream = new FileStream(fileFullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            try
            {
                if (stream.Length == 0)
                {
                    throw new InvalidDataException("The file is empty, so it is not a PST file: " + fileFullName);
                }

                var file = new PstFile(stream);
                file._fileFullName = fileFullName;
                return file;
            }
            catch
            {
                stream.Dispose();
                throw;
            }
        }

        /// <summary>
        ///     Creates the destination of a clone: a blank file of the format of the source when the file is cloned node by
        ///     node (the blocks are copied, so the formats have to be the same), otherwise a default one.
        /// </summary>
        private static PstFile CreateBlankFor(Stream stream, AbstractPstFile source, PstCloneOptions options)
        {
            if (options != null && options.CloneNodesWithExactBlockData)
            {
                return CreateBlank(stream, new PstCreateArguments(ClientSignatureType.Pst, source.Header.NdbVersion ?? NdbVersion.Unicode));
            }

            return CreateBlank(stream);
        }

        internal static PstFile CreateBlank()
        {
            return new PstFile(new PstCreateArguments() { Empty = true });
        }

        internal static PstFile CreateBlank(Stream stream)
        {
            return new PstFile(stream,new PstCreateArguments(){Empty = true});
        }

        internal static PstFile CreateBlank(Stream stream, PstCreateArguments createArguments)
        {
            createArguments.Empty = true;
            return new PstFile(stream, createArguments);
        }

         
        /// <summary>
        /// Gets or sets the file name value.
        /// </summary>
        public string FileName
        {
            get
            {
                return Path.GetFileName(FileFullName);
            }
        }

        /// <summary>
        /// Gets or sets the file full name value.
        /// </summary>
        public string FileFullName
        {
            get { return _fileFullName; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileFullName"></param>
        /// <returns></returns>
        private static Stream CreateFileStream(string fileFullName)
        {
            if (File.Exists(fileFullName))
            {
                return new FileStream(fileFullName, FileMode.Open);
            }
            return new FileStream(fileFullName,FileMode.Create);
        }

        private static IPstFactory CreatePstFactory(PstCreateArguments createArguments)
        {
            if (createArguments.NdbVersion == NdbVersion.Ansi)
            {
                return new AnsiPstFactory();
            }
            if (createArguments.NdbVersion == NdbVersion.Unicode)
            {
                return new UnicodePstFactory();
            }
            if (createArguments.NdbVersion == NdbVersion.Unicode4k)
            {
                return new Unicode4kPstFactory();
            }
            throw new ArgumentException(
                string.Format("Unsupported NdbVersion '{0}'. Supported values are Ansi (0x0F), Unicode (0x17), and Unicode4k (0x24).",
                    createArguments.NdbVersion),
                "createArguments");
        }

        private static IPstFactory CreatePstFactory(Stream stream)
        {
            if (stream.Length == 0)
            {
                return new UnicodePstFactory();
            }
            stream.Position = 0;

            var commonHeader = new CommonHeader();
            var reader = new BinaryReader(stream);
            try
            {
                commonHeader.Read(reader);
            }
            catch (EndOfStreamException ex)
            {
                throw new PstFormatException("The file is too short to contain a PST header.", ex);
            }

            // The magic is checked first: a file that does not start with "!BDN" (a zeroed or damaged header, or another
            // kind of file) is not a PST, and its version field says nothing.
            if (commonHeader.dwMagic != 0x4E444221)
            {
                throw new PstFormatException(
                    string.Format(
                        "The file is not a PST file: it does not start with the signature '!BDN' (it starts with 0x{0:X8}).",
                        commonHeader.dwMagic));
            }

            if (!commonHeader.NdbVersion.HasValue)
            {
                throw new PstFormatException("The PST file header does not contain a valid NdbVersion. The file may be corrupt or is not a PST file.");
            }
            reader.BaseStream.Position = 0;
            NdbVersion ndbVersion = commonHeader.NdbVersion.Value;
            if (ndbVersion == NdbVersion.Ansi)
            {
                return new AnsiPstFactory();
            }
            if (ndbVersion == NdbVersion.Unicode)
            {
                return new UnicodePstFactory();
            }
            if (ndbVersion == NdbVersion.Unicode4k)
            {
                return new Unicode4kPstFactory();
            }
            throw new PstFormatException(
                string.Format("The PST file has an unrecognized NdbVersion value of '{0}' (0x{1:X2}). Supported values are Ansi (0x0F), Unicode (0x17), and Unicode4k (0x24).",
                    ndbVersion, (int)ndbVersion));
        }
    }
}
