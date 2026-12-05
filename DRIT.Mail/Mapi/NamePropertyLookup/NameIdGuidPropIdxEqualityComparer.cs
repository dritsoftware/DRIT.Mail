using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Mapi.NamePropertyLookup
{
    /// <summary>
    /// Provides name id guid prop idx equality comparer functionality.
    /// </summary>
    internal class NameIdGuidPropIdxEqualityComparer : IEqualityComparer<NAMEID>
    {
        /// <summary>
        /// Processes the equals data.
        /// </summary>
        /// <param name="x">Specifies the x value.</param>
        /// <param name="y">Specifies the y value.</param>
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
        /// Gets the hash code.
        /// </summary>
        /// <param name="obj">Specifies the obj value.</param>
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
