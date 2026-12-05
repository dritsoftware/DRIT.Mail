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
    /// Provides abstract folder hierarchy functionality.
    /// </summary>
    public class AbstractFolderHierarchy
    {
        /// <summary>
        /// Stores the file value used by this type.
        /// </summary>
        protected AbstractPstFile _file;

        
        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractFolderHierarchy"/> class.
        /// </summary>
        /// <param name="file">The file or path to process.</param>
        public AbstractFolderHierarchy(AbstractPstFile file)
        {
            this._file = file;
            //this._nodeDatabase = file.NodeDatabase;
        }

        /// <summary>
        /// Gets or sets the validation results value.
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
