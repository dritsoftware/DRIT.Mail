namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Shared.Encodings;

    internal class AnsiBTEntry : IBtEntry
    {
        public const int AnsiBTEntrySize = 12;

        public AnsiBTEntry()
        {
            this.@ref = new AnsiBlockReference();
        }
        /// <summary>
        /// The key of the page in ref
        /// </summary>
        public long key;

        /// <summary>
        /// A reference to a lower level page
        /// </summary>
        public AnsiBlockReference @ref;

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
            return AnsiBTEntrySize;
        }

        public override string ToString()
        {
            return string.Format("BTKey: {0}, {1}", this.key.ToHexString0x(), this.@ref.ToString());
        }

    }
}
