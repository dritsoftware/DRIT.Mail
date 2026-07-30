using System;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.IO;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    /// <summary>
    /// Represents the PstFile class.
    /// </summary>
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
        public PstFile(PstCreateArguments createArguments)
            : this(new MemoryStream(),createArguments)
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PstFile"/> class.
        /// </summary>
        public PstFile(string fileFullName)
            : this(CreateFileStream(fileFullName))
        {
            _fileFullName = fileFullName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PstFile"/> class.
        /// </summary>
        public PstFile(string fileFullName, PstCreateArguments createArguments)
            : this(CreateFileStream(fileFullName), createArguments)
        {
            _fileFullName = fileFullName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PstFile"/> class.
        /// </summary>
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
        /// The CloneFrom method.
        /// </summary>
        public static PstFile CloneFrom(string fileFullName, string cloneFromFileName, PstCloneOptions cloneOptions)
        {
            var result = CreateBlank(CreateFileStream(fileFullName));
            result.From(new PstFile(cloneFromFileName),cloneOptions);
            return result;
        }

        /// <summary>
        /// The CloneFrom method.
        /// </summary>
        public static PstFile CloneFrom(string fileFullName, AbstractPstFile cloneFromFile)
        {
            return CloneFrom(fileFullName, cloneFromFile, new PstCloneOptions());
        }

        /// <summary>
        /// The CloneFrom method.
        /// </summary>
        public static PstFile CloneFrom(string fileFullName, AbstractPstFile cloneFromFile, PstCloneOptions cloneOptions)
        {
            var result = CreateBlank(CreateFileStream(fileFullName));
            result.From(cloneFromFile, cloneOptions);
            return result;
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
        /// The FileName method.
        /// </summary>
        public string FileName
        {
            get
            {
                return Path.GetFileName(FileFullName);
            }
        }

        /// <summary>
        /// The FileFullName method.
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
            commonHeader.Read(reader);

            if (!commonHeader.NdbVersion.HasValue)
            {
                throw new InvalidDataException("The PST file header does not contain a valid NdbVersion. The file may be corrupt or is not a PST file.");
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
            throw new InvalidDataException(
                string.Format("The PST file has an unrecognized NdbVersion value of '{0}' (0x{1:X2}). Supported values are Ansi (0x0F), Unicode (0x17), and Unicode4k (0x24).",
                    ndbVersion, (int)ndbVersion));
        }
    }
}
