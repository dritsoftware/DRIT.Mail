using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DRIT.Mail.Msg
{
    /// <summary>
    /// Defines the RecipientType enumeration.
    /// </summary>
    internal enum RecipientType
    {
        /// <summary>
        /// The To method.
        /// </summary>
        To,

        /// <summary>
        /// The CC method.
        /// </summary>
        CC,

        /// <summary>
        /// The Unknown method.
        /// </summary>
        Unknown
    }
}
