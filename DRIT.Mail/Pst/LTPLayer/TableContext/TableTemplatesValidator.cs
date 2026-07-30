using System.Linq;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.Folders;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.Validation;
using DRIT.Mail.Pst.PhysicalLayout;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    /// <summary>
    /// Represents the TableTemplatesValidator class.
    /// </summary>
    internal class TableTemplatesValidator : IValidator
    {
        private AbstractPstFile _file;

        private ValidationResults _validationResults;

        /// <summary>
        /// Initializes a new instance of the <see cref="TableTemplatesValidator"/> class.
        /// </summary>
        public TableTemplatesValidator(AbstractPstFile file):this(file,new ValidationResults())
        {
           
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TableTemplatesValidator"/> class.
        /// </summary>
        public TableTemplatesValidator(AbstractPstFile file, ValidationResults validationResults)
        {
            _file = file;
            _validationResults = validationResults;
        }

        /// <summary>
        /// The IsValid method.
        /// </summary>
        public bool IsValid()
        {
            return _validationResults.Items.Count == 0;
        }

        /// <summary>
        /// The Validate method.
        /// </summary>
        public void Validate()
        {
            ValidateHierarchyTableTemplate();
            ValidateContentsTableTemplate();
        }

        /// <summary>
        /// The Results method.
        /// </summary>
        public ValidationResults Results
        {
            get { return _validationResults; }
        }

        private void ValidateHierarchyTableTemplate()
        {
            var foundNode = _file.NodeDatabase.GetNode(SpecialInternalNid.NID_HIERARCHY_TABLE_TEMPLATE);
            var tableContext = new TableContextReaderWriter(_file.NodeDatabase, foundNode.Value);
            tableContext.Read(_file.GetDataBlockStream());

            var expectedPropertyDefinitions  =
                tableContext.GetColumnPropertyDefinitions().ToArray();

            //for (int i = 0; i < expectedPropertyDefinitions.Length; i++)
            //{
            //    var expectedPropertyDefinition = expectedPropertyDefinitions[i];
            //    if(tableContext.TCINFO.rgTCOLDESC[])
            //}

            
        }

        private void ValidateContentsTableTemplate()
        {
            var tableContext = new TableContextReaderWriter(
                _file.NodeDatabase,
                _file.NodeDatabase.GetNode(SpecialInternalNid.NID_CONTENTS_TABLE_TEMPLATE).Value);
            tableContext.Read(_file.GetDataBlockStream());

            var intersect =
                tableContext.GetColumnPropertyDefinitions()
                    .Intersect(FolderContentsTable.GetTemplateProperties(),new PropertyDefinitionIdTypeEqualityComparer());

            bool valid = intersect.Count() == FolderContentsTable.GetTemplateProperties().Count();
        }
    }
}
