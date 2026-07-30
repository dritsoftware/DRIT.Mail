using System.Collections.Generic;
using DRIT.Mail.Pst.LTPLayer.TableContext;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.PhysicalLayout.Header;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    /// <summary>
    /// Represents the PstValidator class.
    /// </summary>
    public class PstValidator
    {
        private List<IValidator> _validators;

        private AbstractPstFile _file;

        private ValidationResults _validationResults;
        /// <summary>
        /// Initializes a new instance of the <see cref="PstValidator"/> class.
        /// </summary>
        public PstValidator(AbstractPstFile file)
        {
            _file = file;
            _validationResults = new ValidationResults();
            _validators = new List<IValidator>();
            _validators.Add(new CommonHeaderValidator(_file.Header, Results));
            _validators.Add(new AllocationValidator(_file, Results));
            _validators.Add(new CrcValidator(_file, Results));
            _validators.Add(new NodeDatabaseValidator(_file.NodeDatabase, Results));
            _validators.Add(new TableTemplatesValidator(_file, Results));
        }

        /// <summary>
        /// The Results method.
        /// </summary>
        public ValidationResults Results
        {
            get { return _validationResults; }
        }

        /// <summary>
        /// The Validate method.
        /// </summary>
        public void Validate()
        {
            foreach (var validator in _validators)
            {
                validator.Validate();
            }
        }
    }
}
