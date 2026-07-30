using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Folders
{
    /// <summary>
    /// Represents the FolderHierarchyCreationArguments class.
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
        public FolderHierarchyCreationArguments(bool createMinimalFolderHierarhcy):this()
        {
            this.CreateMinimalFolderHierarhcy = createMinimalFolderHierarhcy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FolderHierarchyCreationArguments"/> class.
        /// </summary>
        public FolderHierarchyCreationArguments(string topFolderName)
        {
            this.TopFolderName = topFolderName;
        }

        /// <summary>
        /// The CreateOutlookDataFileArguments method.
        /// </summary>
        public static FolderHierarchyCreationArguments CreateOutlookDataFileArguments()
        {
            return new FolderHierarchyCreationArguments("Top of Outlook data file");
        }

        /// <summary>
        /// Gets or sets the CreateMinimalFolderHierarhcy.
        /// </summary>
        public bool CreateMinimalFolderHierarhcy { get; set; }

        /// <summary>
        /// Gets or sets the TopFolderName.
        /// </summary>
        public string TopFolderName { get; set; }

    }
}
