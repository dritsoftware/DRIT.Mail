using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Validation
{
    /// <summary>
    /// Defines the IValidator interface.
    /// </summary>
    internal interface IValidator
    {
        /// <summary>
        /// The IsValid method.
        /// </summary>
        bool IsValid();

        /// <summary>
        /// The Validate method.
        /// </summary>
        void Validate();

        /// <summary>
        /// The Results method.
        /// </summary>
        ValidationResults Results { get; }
    }
}
