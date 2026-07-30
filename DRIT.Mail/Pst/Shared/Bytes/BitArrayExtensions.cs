using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Bytes
{
    /// <summary>
    /// Represents the BitArrayExtensions class.
    /// </summary>
    internal static class BitArrayExtensions
    {
        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public static byte[] GetByteArray(this BitArray bits)
        {
            byte[] ret = new byte[bits.Length / 8];
            bits.CopyTo(ret, 0);
            return ret;
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public static int GetInt32(this BitArray bitArray)
        {
            if (bitArray.Length > 32)
            {
                throw new ArgumentException("Argument length shall be at most 32 bits.");
            }

            int[] array = new int[1];
            bitArray.CopyTo(array, 0);
            return array[0];
        }

        /// <summary>
        /// The Reverse method.
        /// </summary>
        public static BitArray Reverse(this BitArray bitArray, int blockSize)
        {
            if (bitArray.Length % blockSize != 0)
            {
                throw new ArgumentException("Bit array length should be devide by blockSize.");
            }

            for (var i = 0; i < bitArray.Length / (blockSize * 2); i++)
            {
                for (var j = 0; j < blockSize; j++)
                {
                    var g1 = i * blockSize + j;
                    var g2 = (bitArray.Length / blockSize - 1 - i) * blockSize + j;
                    var temp = bitArray[g1];
                    bitArray[g1] = bitArray[g2];
                    bitArray[g2] = temp;
                }
            }

            return bitArray;
        }

        /// <summary>
        /// The ShiftArithmeticallyRight method.
        /// </summary>
        public static BitArray ShiftArithmeticallyRight(this BitArray bitArray, int count)
        {
            if (bitArray == null)
            {
                throw new ArgumentNullException("bitArray");
            }

            if (count < 0)
            {
                throw new ArgumentOutOfRangeException("count");
            }

            for (var i = 0; i < bitArray.Length - count; i++)
            {
                bitArray[i] = bitArray[i + count];
            }

            for (var i = bitArray.Length - count; i < bitArray.Length; i++)
            {
                bitArray[i] = false;
            }

            return bitArray;
        }

        /// <summary>
        /// The ShiftArithmeticallyLeft method.
        /// </summary>
        public static BitArray ShiftArithmeticallyLeft(this BitArray bitArray, int count)
        {
            if (bitArray == null)
            {
                throw new ArgumentNullException("bitArray");
            }

            if (count < 0)
            {
                throw new ArgumentOutOfRangeException("count");
            }

            for (var i = bitArray.Length - 1; i >= count; i--)
            {
                bitArray[i] = bitArray[i - count];
            }

            for (var i = count - 1; i >= 0; i--)
            {
                bitArray[i] = false;
            }

            return bitArray;
        }
    }
}
