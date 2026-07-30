namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using System.Collections.Generic;

    /// <summary>
    /// Represents the StandardGenericPropertyRow<T> class.
    /// </summary>
    internal class StandardGenericPropertyRow<T>
    {
        /// <summary>
        /// The Flag method.
        /// </summary>
        public byte Flag;

        /// <summary>
        /// The Values method.
        /// </summary>
        public List<T> Values;


    }
}
