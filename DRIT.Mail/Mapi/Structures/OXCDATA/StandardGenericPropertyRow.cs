namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using System.Collections.Generic;

    /// <summary>
    /// Represents the StandardGenericPropertyRow&lt;T&gt; class.
    /// </summary>
/// <typeparam name="T">The T type parameter.</typeparam>
    internal class StandardGenericPropertyRow<T>
    {
        /// <summary>
        /// Stores the flag value used by this type.
        /// </summary>
        public byte Flag;

        /// <summary>
        /// Stores the values value used by this type.
        /// </summary>
        public List<T> Values;


    }
}
