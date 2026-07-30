namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Shared.Encodings;

    internal class UnicodeBTEntry : IBtEntry
    {

        public UnicodeBTEntry()
        {
            this.@ref = new UnicodeBlockReference();
        }
        public const int UnicodeBTEntrySize = 24;

        /// <summary>
        /// The key of the page in ref
        /// </summary>
        public long key;

        /// <summary>
        /// A reference to a lower level page
        /// </summary>
        public UnicodeBlockReference @ref;

        public long Key
        {
            get
            {
                return this.key;
            }
            set
            {
                this.key = value;
            }
        }

        public IBlockReference BlockReference
        {
            get
            {
                return this.@ref;
            }
        }
        public int GetEntrySize()
        {
            return  UnicodeBTEntrySize;
        }

        public override string ToString()
        {
            return string.Format("BTKey: {0}, {1}", this.key.ToHexString0x(),this.@ref.ToString());
        }
    }
}
