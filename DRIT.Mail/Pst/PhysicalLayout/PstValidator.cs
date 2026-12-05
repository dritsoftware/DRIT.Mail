using System.Collections.Generic;
using DRIT.Mail.Pst.LTPLayer.TableContext;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.PhysicalLayout.Header;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    /// <summary>
    /// Provides pst validator functionality.
    /// </summary>
    public class PstValidator
    {
        private List<IValidator> _validators;

        private AbstractPstFile _file;

        private ValidationResults _validationResults;
        /// <summary>
        /// Initializes a new instance of the <see cref="PstValidator"/> class.
        /// </summary>
        /// <param name="file">The file or path to process.</param>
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
        /// Gets or sets the results value.
        /// </summary>
        /// <summary>
        ///     Creates a validator that runs the given validators; used to verify that one validator failing does not
        ///     stop the others.
        /// </summary>
        internal PstValidator(AbstractPstFile file, IEnumerable<IValidator> validators)
        {
            _file = file;
            _validationResults = new ValidationResults();
            _validators = new List<IValidator>(validators);
        }

        public ValidationResults Results
        {
            get { return _validationResults; }
        }

        /// <summary>
        /// Processes the validate data.
        /// </summary>
        public void Validate()
        {
            foreach (var validator in _validators)
            {
                try
                {
                    validator.Validate();
                }
                catch (System.Exception ex)
                {
                    // One validator failing must not hide the findings of the others, and validating a file that
                    // opened must never throw: record what could not be checked.
                    _validationResults.AddError("PhysicalLayout", "PstValidator",
                        string.Format("{0} could not complete: {1}", validator.GetType().Name, ex.Message), ex);
                }
            }
        }
    }
}
