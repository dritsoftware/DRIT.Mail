using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    internal interface IBtEntry : IEntry
    {
        long Key { get; set; }

        IBlockReference BlockReference { get; }
    }
}
