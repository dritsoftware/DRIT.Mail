using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Extensions
{
    /// <summary>
    /// Provides convert extensions functionality.
    /// </summary>
    internal static class ConvertExtensions
    {
        /// <summary>
        /// Processes the to string as default data.
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        public static string ToStringAsDefault(this UInt32 input)
        {
            return ToStringAsDefault(BitConverter.GetBytes(input));
        }

        /// <summary>
        /// Processes the to string as default data.
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        public static string ToStringAsDefault(this byte[] input)
        {
            var enc = Encoding.Default;
            string str = enc.GetString(input);
            return str;
        }
        /// <summary>
        /// Processes the to string as unicode data.
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        public static string ToStringAsUnicode(this byte[] input)
        {
            var enc = new UnicodeEncoding();
            string str = enc.GetString(input);
            return str;
        }
    }
}
