using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Extensions
{
    /// <summary>
    /// Represents the ConvertExtensions class.
    /// </summary>
    internal static class ConvertExtensions
    {
        /// <summary>
        /// The ToStringAsDefault method.
        /// </summary>
        public static string ToStringAsDefault(this UInt32 input)
        {
            return ToStringAsDefault(BitConverter.GetBytes(input));
        }

        /// <summary>
        /// The ToStringAsDefault method.
        /// </summary>
        public static string ToStringAsDefault(this byte[] input)
        {
            var enc = Encoding.Default;
            string str = enc.GetString(input);
            return str;
        }
        /// <summary>
        /// The ToStringAsUnicode method.
        /// </summary>
        public static string ToStringAsUnicode(this byte[] input)
        {
            var enc = new UnicodeEncoding();
            string str = enc.GetString(input);
            return str;
        }
    }
}
