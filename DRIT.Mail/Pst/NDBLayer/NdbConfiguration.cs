namespace DRIT.Mail.Pst.NDBLayer
{
    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    internal class NdbConfiguration
    {
        public const int AnsiUnicodeBlockSizeIncrement = 64;

        public const int AnsiUnicodeMaximumBlockSize = 8192;

        public const int Unicode4kBlockSizeIncrement = 512;

        public const int Unicode4kMaximumBlockSize = 65536;

        public int BlockTrailerSize { get; set; }

        public int PageSize { get; set; }

        public int BTPageCLevelOffset { get; set; }

        public int BTPageDataSize { get; set; }

        public byte BTEntrySize { get; set; }

        public int BTPageEntriesEndOffset { get; set; }

        public int BTPagePageTrailerOffset { get; set; }

        public byte NbtEntrySize { get; set; }

        public byte BbtEntrySize { get; set; }

        public int MaximumBlockSize { get; set; }

        public int MaximumNumberOfBtEntries
        {
            get
            {
                return this.BTPageDataSize / this.BTEntrySize;
            }
        }

        public int MaximumNumberOfNbtEntries
        {
            get
            {
                return this.BTPageDataSize / this.NbtEntrySize;
            }
        }

        public int MaximumNumberOfBbtEntries
        {
            get
            {
                return this.BTPageDataSize / this.BbtEntrySize;
            }
        }

        public int MaximumNumberOfXBlockEntries { get; set; }

        public static NdbConfiguration CreateAnsiNdbConfiguration()
        {
            var ndbConfiguration = new NdbConfiguration();
            ndbConfiguration.BlockTrailerSize = AnsiBlockTrailer.AnsiBlockTrailerSize;
            ndbConfiguration.MaximumBlockSize = AnsiUnicodeMaximumBlockSize;
            ndbConfiguration.PageSize = 512;
            ndbConfiguration.BTPageCLevelOffset = 3;
            ndbConfiguration.BTPageDataSize = AbstractAnsiBTPage.DataSize;
            ndbConfiguration.BTEntrySize = AnsiBTEntry.AnsiBTEntrySize;
            ndbConfiguration.BTPageEntriesEndOffset = AbstractAnsiBTPage.EntriesEndOffset;
            ndbConfiguration.BTPagePageTrailerOffset = AbstractAnsiBTPage.PageTrailerOffset;
            ndbConfiguration.NbtEntrySize = AnsiNbtEntry.AnsiNbtEntrySize;
            ndbConfiguration.BbtEntrySize = AnsiBBTEntry.AnsiBBTEntrySize;
            ndbConfiguration.MaximumNumberOfXBlockEntries = AnsiXBlock.AnsiXBlockMaximumEntries;
            return ndbConfiguration;
        }

        public static NdbConfiguration CreateUnicodeNdbConfiguration()
        {
            var ndbConfiguration = new NdbConfiguration();
            ndbConfiguration.BlockTrailerSize = UnicodeBlockTrailer.UnicodeBlockTrailerSize;
            ndbConfiguration.MaximumBlockSize = AnsiUnicodeMaximumBlockSize;
            ndbConfiguration.PageSize = 512;
            ndbConfiguration.BTPageCLevelOffset = 3;
            ndbConfiguration.BTPageDataSize = AbstractUnicodeBTPage.DataSize;
            ndbConfiguration.BTEntrySize = UnicodeBTEntry.UnicodeBTEntrySize;
            ndbConfiguration.BTPageEntriesEndOffset = AbstractUnicodeBTPage.EntriesEndOffset;
            ndbConfiguration.BTPagePageTrailerOffset = AbstractUnicodeBTPage.PageTrailerOffset;
            ndbConfiguration.NbtEntrySize = UnicodeNbtEntry.UnicodeNbtEntrySize;
            ndbConfiguration.BbtEntrySize = UnicodeBBTEntry.UnicodeBBTEntrySize;
            ndbConfiguration.MaximumNumberOfXBlockEntries = UnicodeXBlock.UnicodeXBlockMaximumEntries;
            return ndbConfiguration;
        }

        public static NdbConfiguration CreateUnicode4kNdbConfiguration()
        {
            var ndbConfiguration = new NdbConfiguration();
            ndbConfiguration.BlockTrailerSize = Unicode4kBlockTrailer.Unicode4kBlockTrailerSize;
            ndbConfiguration.MaximumBlockSize = Unicode4kMaximumBlockSize;
            ndbConfiguration.PageSize = 4096;
            ndbConfiguration.BTPageCLevelOffset = 5;
            ndbConfiguration.BTPageDataSize = AbstractUnicode4kBTPage.DataSize;
            ndbConfiguration.BTEntrySize = UnicodeBTEntry.UnicodeBTEntrySize;
            ndbConfiguration.BTPageEntriesEndOffset = AbstractUnicode4kBTPage.EntriesEndOffset;
            ndbConfiguration.BTPagePageTrailerOffset = AbstractUnicode4kBTPage.PageTrailerOffset;
            ndbConfiguration.NbtEntrySize = UnicodeNbtEntry.UnicodeNbtEntrySize;
            ndbConfiguration.BbtEntrySize = Unicode4kBBTEntry.Unicode4kBBTEntrySize;
            
            ndbConfiguration.MaximumNumberOfXBlockEntries = Unicode4kXBlock.Unicode4kXBlockMaximumEntries;
            return ndbConfiguration;
        }
    }
}
