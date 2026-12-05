using System;
using System.Text;

namespace DRIT.Mail.Mapi.NamePropertyLookup
{
    /// <summary>
    ///     The hash that a named property with a string name has in the entry stream of the name map of an MSG file
    ///     (MS-OXMSG 2.2.3.1.2): the CRC-32 of the name as UTF-16 (little-endian, no terminator), with the polynomial
    ///     0xEDB88320 and **without** the inversions of the start value and of the result that the usual CRC-32 has.
    /// </summary>
    internal class NamedPropertyCrc32HashCalculator
    {
        private static readonly uint[] Table = BuildTable();

        private static uint[] BuildTable()
        {
            var table = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint c = n;
                for (int k = 0; k < 8; k++)
                    c = (c & 1) != 0 ? (c >> 1) ^ 0xEDB88320u : c >> 1;
                table[n] = c;
            }

            return table;
        }

        /// <summary>
        ///     Calculates the hash of a property name.
        /// </summary>
        /// <param name="propertyName">The name; it is used as it is (the case counts).</param>
        public uint CalculateCrc32Hash(string propertyName)
        {
            if (propertyName == null)
                throw new ArgumentNullException(nameof(propertyName));

            uint crc = 0;
            foreach (byte b in Encoding.Unicode.GetBytes(propertyName))
                crc = Table[(crc ^ b) & 0xFF] ^ (crc >> 8);
            return crc;
        }
    }
}
