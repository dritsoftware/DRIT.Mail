using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DRIT.Mail.Msg
{
    /// <summary>
    /// Defines the available recipient type values.
    /// </summary>
    internal enum RecipientType
    {
        /// <summary>
        /// Stores the to value used by this type.
        /// </summary>
        To,

        /// <summary>
        /// Stores the cc value used by this type.
        /// </summary>
        CC,

        /// <summary>
        /// The Unknown method.
        /// </summary>
        Unknown
    }
}
