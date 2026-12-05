using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.PhysicalLayout;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.Folders
{
    /// <summary>
    /// Provides orphan item validator functionality.
    /// </summary>
    internal class OrphanItemValidator
    {
        private AbstractPstFile _file;

        private FolderHierarchy _folderHierarchy;

        private AbstractNodeDatabase _nodeDatabase;

        private ValidationResults _validationResults;
        /// <summary>
        /// Initializes a new instance of the <see cref="OrphanItemValidator"/> class.
        /// </summary>
        /// <param name="file">The file or path to process.</param>
        public OrphanItemValidator(AbstractPstFile file)
        {
            this._file = file;
            this._folderHierarchy = file.Folders;
            this._nodeDatabase = file.NodeDatabase;
            this._validationResults = new ValidationResults();
        }

        /// <summary>
        /// Processes the validate data.
        /// </summary>
        public void Validate()
        {
            var foldersByNodeId = new Dictionary<uint, CompositeFolder>();

            foreach (var compositeFolder in this._folderHierarchy.GetAllFoldersFlatDepthFirst())
            {
                foldersByNodeId.Add(compositeFolder.CompositeFolderNbtEntry.FolderNodeEntry.Nid.Value, compositeFolder);
            }

            foreach (var entry in this._nodeDatabase.Nodes.Values)
            {
                if (entry.Nid.NidType == NidType.NID_TYPE_NORMAL_FOLDER ||
                    entry.Nid.NidType == NidType.NID_TYPE_SEARCH_FOLDER)
                {
                    if (!foldersByNodeId.ContainsKey(entry.Nid.Value))
                    {
                        this._validationResults.AddError("Folders", "OrphanFolderValidator",
                        string.Format("Orphan folder: {0} is not contained in any hierarchy table.", entry.Nid));
                    }
                }
            }
            
        }
    }
}
