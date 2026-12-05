using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Folders
{
    /// <summary>
    /// Provides folder hierarchy creation arguments functionality.
    /// </summary>
    internal class FolderHierarchyCreationArguments
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FolderHierarchyCreationArguments"/> class.
        /// </summary>
        public FolderHierarchyCreationArguments()
            : this("Top of Personal Folders")
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FolderHierarchyCreationArguments"/> class.
        /// </summary>
        /// <param name="createMinimalFolderHierarhcy">The create minimal folder hierarhcy used by the operation.</param>
        public FolderHierarchyCreationArguments(bool createMinimalFolderHierarhcy):this()
        {
            this.CreateMinimalFolderHierarhcy = createMinimalFolderHierarhcy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FolderHierarchyCreationArguments"/> class.
        /// </summary>
        /// <param name="topFolderName">The top folder name used by the operation.</param>
        public FolderHierarchyCreationArguments(string topFolderName)
        {
            this.TopFolderName = topFolderName;
        }

        /// <summary>
        /// Creates the outlook data file arguments.
        /// </summary>
        public static FolderHierarchyCreationArguments CreateOutlookDataFileArguments()
        {
            return new FolderHierarchyCreationArguments("Top of Outlook data file");
        }

        /// <summary>
        /// Gets or sets the create minimal folder hierarhcy value.
        /// </summary>
        public bool CreateMinimalFolderHierarhcy { get; set; }

        /// <summary>
        /// Gets or sets the top folder name value.
        /// </summary>
        public string TopFolderName { get; set; }

    }
}
