using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Folders
{
    internal interface IFolderHierarchyTable
    {
        FolderHierarchyTableContextRow AddCreateHierarchyTableRow(uint dwRowID);

        IEnumerable<FolderHierarchyTableContextRow> GetSubFolders();
    }
}
