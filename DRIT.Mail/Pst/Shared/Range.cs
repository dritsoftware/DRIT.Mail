using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared
{
    /// <summary>
    /// Represents the Range&lt;T&gt; class.
    /// </summary>
    /// <typeparam name="T">The T type parameter.</typeparam>
    internal class Range<T> where T : struct, IComparable<T>
    {
        /// <summary>
        /// Processes the range data.
        /// </summary>
        public Range()
        {

        }

        /// <summary>
        /// Processes the range data.
        /// </summary>
        /// <param name="singleValue">The single value used by the operation.</param>
        public Range(T singleValue)
        {
            this.Minimum = singleValue;
            this.Maximum = singleValue;
        }

        /// <summary>
        /// Processes the range data.
        /// </summary>
        /// <param name="minimum">Specifies the minimum value.</param>
        /// <param name="maximum">Specifies the maximum value.</param>
        public Range(T minimum, T maximum)
        {
            this.Minimum = minimum;
            this.Maximum = maximum;
        }

        /// <summary>
        /// Processes the range data.
        /// </summary>
        /// <param name="range">Specifies the range value.</param>
        public Range(Range<T> range)
        {
            this.Minimum = range.Minimum;
            this.Maximum = range.Maximum;
        }

        /// <summary>
        /// Minimum value of the range
        /// </summary>
        public T Minimum { get; set; }

        /// <summary>
        /// Maximum value of the range
        /// </summary>
        public T Maximum { get; set; }


        /// <summary>
        /// Presents the Range in readable format
        /// </summary>
        /// <returns>String representation of the Range</returns>
        public override string ToString() { return String.Format("[{0} - {1}]", this.Minimum, this.Maximum); }

        /// <summary>
        /// Determines if the range is valid
        /// </summary>
        /// <returns>True if range is valid, else false</returns>
        public Boolean IsValid() { return this.Minimum.CompareTo(this.Maximum) <= 0; }

        /// <summary>
        /// Determines if the provided value is inside the range
        /// </summary>
        /// <param name="value">The value to test</param>
        /// <returns>True if the value is inside Range, else false</returns>
        public Boolean ContainsValue(T value)
        {
            return (this.Minimum.CompareTo(value) <= 0) && (value.CompareTo(this.Maximum) <= 0);
        }

        /// <summary>
        /// Determines if this Range is inside the bounds of another range
        /// </summary>
        /// <param name="Range">The parent range to test on</param>
        /// <returns>True if range is inclusive, else false</returns>
        public Boolean IsInsideRange(Range<T> Range)
        {
            return this.IsValid() && Range.IsValid() && Range.ContainsValue(this.Minimum) && Range.ContainsValue(this.Maximum);
        }

        /// <summary>
        /// Determines if another range is inside the bounds of this range
        /// </summary>
        /// <param name="Range">The child range to test</param>
        /// <returns>True if range is inside, else false</returns>
        public Boolean ContainsRange(Range<T> Range)
        {
            return this.IsValid() && Range.IsValid() && this.ContainsValue(Range.Minimum) && this.ContainsValue(Range.Maximum);
        }
    }
}
