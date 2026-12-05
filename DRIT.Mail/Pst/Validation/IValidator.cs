using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Validation
{
    /// <summary>
    /// Defines operations for ivalidator.
    /// </summary>
    internal interface IValidator
    {
        /// <summary>
        /// Processes the is valid data.
        /// </summary>
        bool IsValid();

        /// <summary>
        /// Processes the validate data.
        /// </summary>
        void Validate();

        /// <summary>
        /// Gets or sets the results value.
        /// </summary>
        ValidationResults Results { get; }
    }
}
