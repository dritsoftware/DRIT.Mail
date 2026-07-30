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
    public readonly struct Found<T>
    {
        /// <summary>
        /// The Found method.
        /// </summary>
        public Found(bool found)
        {
            this.IsFound = found;
            this.Value = default;
        }

        /// <summary>
        /// The Found method.
        /// </summary>
        public Found(bool found, T value)
        {
            this.IsFound = found;
            this.Value = value;
        }

        /// <summary>
        /// Gets or sets the IsFound.
        /// </summary>
        public bool IsFound { get; }

        /// <summary>
        /// Gets or sets the Value.
        /// </summary>
        public T Value { get; }
    }
}
