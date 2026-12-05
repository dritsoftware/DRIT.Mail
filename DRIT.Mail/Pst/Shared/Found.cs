using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared
{
    /// <summary>
    ///     A lightweight result wrapper indicating whether a lookup succeeded and,
    ///     if so, carrying the found value. Implemented as a struct so that it is
    ///     returned on the stack without heap allocation in hot NDB lookup paths.
    /// </summary>
    /// <typeparam name="T">The T type parameter.</typeparam>
    public readonly struct Found<T>
    {
        /// <summary>
        /// Processes the found data.
        /// </summary>
        /// <param name="found">Specifies the found value.</param>
        public Found(bool found)
        {
            this.IsFound = found;
            this.Value = default;
        }

        /// <summary>
        /// Processes the found data.
        /// </summary>
        /// <param name="found">Specifies the found value.</param>
        /// <param name="value">The value to process.</param>
        public Found(bool found, T value)
        {
            this.IsFound = found;
            this.Value = value;
        }

        /// <summary>
        /// Gets a value indicating whether this object is found.
        /// </summary>
        public bool IsFound { get; }

        /// <summary>
        /// Gets or sets the value value.
        /// </summary>
        public T Value { get; }
    }
}
