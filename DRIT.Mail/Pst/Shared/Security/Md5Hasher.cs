using System;
using System.Security.Cryptography;

namespace DRIT.Mail.Pst.Shared.Security
{
    /// <summary>
    /// Represents the Md5Hasher class.
    /// </summary>
    internal class Md5Hasher
    {
        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public static string GetMd5HexHash(string value)
        {
            byte[] data = System.Text.Encoding.Unicode.GetBytes(value);

            return GetMd5HexHash(data);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public static string GetMd5HexHash(byte[] value)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] hash = md5.ComputeHash(value);

            string hexHash = BitConverter.ToString(hash).ToLower().Replace("-", "");

            return hexHash;
        }
    }
}
