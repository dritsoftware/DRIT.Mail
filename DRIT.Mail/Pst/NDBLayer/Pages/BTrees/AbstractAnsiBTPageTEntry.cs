namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System.Collections.Generic;

    /// <summary>
    /// <para>The fundamental page structure which forms the basis of the two BTrees</para>
    /// <para>
    /// Generally speaking, the generic form of a BTree page contains a fixed
    /// array of entries, followed by metadata about those entries and the
    /// page. The IEntry type (and IEntry size, and thus the max number of
    /// entries) varies between NBT and BBT pages.
    /// </para>
    /// <para>[MS-PST] 2.2.2.7.7.1</para>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TEntry"></typeparam>
    internal abstract class AbstractAnsiBTPageTEntry<TEntry> : AbstractAnsiBTPage
        where TEntry : class, IEntry
    {
        public static int ExtraSpace =
            Page<AnsiPageTrailer>.PageDataSize - (new AnsiPageTrailer().Size() * sizeof(byte));

        /// <summary>
        /// Maximum number of entries on a page
        /// </summary>
        //public static int MaximumEntries =
        //    ExtraSpace / default(TEntry).GetSize();

        public AbstractAnsiBTPageTEntry()
            : base()
        {
            this._ignore = new byte[ExtraSpace];
            this.Entries = new SortedDictionary<long, TEntry>();
        }

        public AbstractAnsiBTPageTEntry(AnsiPageTrailer pageTrailer)
            : base(pageTrailer)
        {
            this._ignore = new byte[ExtraSpace];
            this.Entries = new SortedDictionary<long, TEntry>();
        }

        public SortedDictionary<long,TEntry> Entries { get; set; }


    }
}
