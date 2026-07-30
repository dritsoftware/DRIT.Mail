using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Mapi.NamePropertyLookup
{
    /// <summary>
    /// Represents the NameIdGuidPropIdxEqualityComparer class.
    /// </summary>
    internal class NameIdGuidPropIdxEqualityComparer : IEqualityComparer<NAMEID>
    {
        /// <summary>
        /// The Equals method.
        /// </summary>
        public bool Equals(NAMEID x, NAMEID y)
        {
            if (x.N != y.N)
            {
                return false;
            }

            if (x.wGuid != y.wGuid)
            {
                return false;
            }

            if (x.wPropIdx != y.wPropIdx)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public int GetHashCode(NAMEID obj)
        {
            if (obj == null)
            {
                return 0;
            }
            unchecked
            {
                int hash = 17;
                hash = (hash * 23) + obj.N.GetHashCode();
                hash = (hash * 23) + obj.wGuid.GetHashCode();
                hash = (hash * 23) + obj.wPropIdx.GetHashCode();

                return hash;
            }
        }
    }
}
