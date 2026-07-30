using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Folders
{
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Validation;

    /// <summary>
    /// Represents the AbstractFolderHierarchy class.
    /// </summary>
    public class AbstractFolderHierarchy
    {
        /// <summary>
        /// The _file method.
        /// </summary>
        protected AbstractPstFile _file;

        
        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractFolderHierarchy"/> class.
        /// </summary>
        public AbstractFolderHierarchy(AbstractPstFile file)
        {
            this._file = file;
            //this._nodeDatabase = file.NodeDatabase;
        }

        /// <summary>
        /// The ValidationResults method.
        /// </summary>
        protected ValidationResults ValidationResults
        {
            get
            {
                return this._file.ValidationResults;
            }
        }
    }
}
