namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System.Collections.Generic;

    internal interface IIntermediateBTPage : IBTPage
    {
        void AddEntries(IBtEntry[] entries);

       SortedDictionary<long, IBtEntry> BtEntries { get; }
    }
}
