using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared
{
    /// <summary>
    /// Represents the IntRange class.
    /// </summary>
    internal class IntRange : Range<int>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IntRange"/> class.
        /// </summary>
        public IntRange(int minimum, int maximum) : base(minimum, maximum)
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntRange"/> class.
        /// </summary>
        public IntRange(IntRange range) : base(range)
        {

        }

        /// <summary>
        /// The Count method.
        /// </summary>
        public int Count
        {
            get
            {
                return this.Maximum - this.Minimum + 1;
            }
        }

        /// <summary>
        /// The Overlaps method.
        /// </summary>
        public bool Overlaps(IntRange range)
        {
            if (this.Minimum >= range.Minimum && this.Minimum <= range.Maximum)
            {
                return true;
            }

            if (range.Minimum >= this.Minimum && range.Minimum <= this.Maximum)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerable<int> GetItems()
        {
            for (int i = this.Minimum; i <= this.Maximum; i++)
            {
                yield return i;
            }
        }
    }
}
