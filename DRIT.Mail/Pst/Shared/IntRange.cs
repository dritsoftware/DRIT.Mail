using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared
{
    /// <summary>
    /// Provides int range functionality.
    /// </summary>
    internal class IntRange : Range<int>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IntRange"/> class.
        /// </summary>
        /// <param name="minimum">Specifies the minimum value.</param>
        /// <param name="maximum">Specifies the maximum value.</param>
        public IntRange(int minimum, int maximum) : base(minimum, maximum)
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntRange"/> class.
        /// </summary>
        /// <param name="range">Specifies the range value.</param>
        public IntRange(IntRange range) : base(range)
        {

        }

        /// <summary>
        /// Gets or sets the count value.
        /// </summary>
        public int Count
        {
            get
            {
                return this.Maximum - this.Minimum + 1;
            }
        }

        /// <summary>
        /// Processes the overlaps data.
        /// </summary>
        /// <param name="range">Specifies the range value.</param>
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
        /// Gets the items.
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
