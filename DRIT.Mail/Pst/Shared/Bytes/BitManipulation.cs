using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Bytes
{
    internal static class BitManipulation
    {

        public static bool GetBit(byte value, int offset)
        {
            if (offset < 0 || offset > 7) throw new ArgumentOutOfRangeException(nameof(offset), "offset must be between 0 and 7");
            return (value & (1 << offset)) != 0;
        }

        public static bool GetBit(ushort value, int offset)
        {
            if (offset < 0 || offset > 15) throw new ArgumentOutOfRangeException(nameof(offset), "offset must be between 0 and 15");
            return (value & (1 << offset)) != 0;
        }

        public static bool GetBit(short value, int offset)
        {
            if (offset < 0 || offset > 15) throw new ArgumentOutOfRangeException(nameof(offset), "offset must be between 0 and 15");
            return (value & (1 << offset)) != 0;
        }

        public static bool GetBit(int value, int offset)
        {
            if (offset < 0 || offset > 31) throw new ArgumentOutOfRangeException(nameof(offset), "offset must be between 0 and 31");
            return (value & (1 << offset)) != 0;
        }

        public static bool GetBit(uint value, int offset)
        {
            if (offset < 0 || offset > 31) throw new ArgumentOutOfRangeException(nameof(offset), "offset must be between 0 and 31");
            return (value & (1 << offset)) != 0;
        }

        public static byte SetBit(byte value, int offset, bool bit)
        {
            byte mask = (byte)(1 << offset);
            if (bit)
            {
                value |= mask;
            }
            else
            {
                value &= (byte)(~mask);
            }

            return value;
        }

        public static int SetBit(int value, int offset, bool bit)
        {
            int mask = 1 << offset;
            if (bit)
            {
                value |= mask;
            }
            else
            {
                value &= ~mask;
            }

            return value;
        }

        public static long SetBit(long value, int offset, bool bit)
        {
            long mask = 1 << offset;
            if (bit)
            {
                value |= mask;
            }
            else
            {
                value &= ~mask;
            }

            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="offset"></param>
        /// <param name="bit"></param>
        /// <returns></returns>
        /// <remarks>
        ///     The bitwise negation promotes the result to a int, despite the cast. We overcome this by bitwise and-ing the result of the bitwise negation to the lower 16 bits, like this: ~0x0001 & 0xFFFF.
        /// </remarks>
        public static ushort SetBit(ushort value, int offset, bool bit)
        {
            ushort mask = Convert.ToUInt16(1 << offset);
            if (bit)
            {
                value |= mask;
            }
            else
            {
                value &= Convert.ToUInt16(~mask & 0xFFFF);
            }

            return value;
        }

        public static uint SetBit(uint value, int offset, bool bit)
        {
            uint mask = Convert.ToUInt32(1 << offset);
            if (bit)
            {
                value |= mask;
            }
            else
            {
                value &= ~mask;
            }

            return value;
        }

        public static ulong SetBit(ulong value, int offset, bool bit)
        {
            ulong mask = Convert.ToUInt64(1 << offset);
            if (bit)
            {
                value |= mask;
            }
            else
            {
                value &= ~mask;
            }

            return value;
        }

        public static int GetBits(byte value, int offset, int length)
        {
            return (value >> offset) & ((1 << length) - 1);
        }

        public static short GetBits(short value, int offset, int length)
        {
            return unchecked((short)(((short)(value >> offset)) & ((short)(1 << length) - 1)));
        }

        public static int GetBits(int value, int offset, int length)
        {
            return (value >> offset) & ((1 << length) - 1);
        }

        public static long GetBits(long value, int offset, int length)
        {
            return (value >> offset) & ((1 << length) - 1);
        }

        public static ushort GetBits(ushort value, int offset, int length)
        {
            return Convert.ToUInt16((value >> offset) & Convert.ToUInt16((1 << length) - 1));
        }

        public static uint GetBits(uint value, int offset, int length)
        {
            return (value >> offset) & Convert.ToUInt32((1 << length) - 1);
        }

        public static ulong GetBits(ulong value, int offset, int length)
        {
            return (value >> offset) & Convert.ToUInt64((1 << length) - 1);
        }

        public static byte SetBits(byte value, byte partialValue, int offset, int length)
        {
            int bitMask = (1 << length) - 1;
            return (byte)((value & ~(bitMask << offset)) | ((partialValue & bitMask) << offset));
        }

        public static int SetBits(int value, int partialValue, int offset, int length)
        {
            int bitMask = (1 << length) - 1;
            return (value & ~(bitMask << offset)) | ((partialValue & bitMask) << offset);
        }

        public static long SetBits(long value, long partialValue, int offset, int length)
        {
            long bitMask = (1L << length) - 1L;
            return (value & ~(bitMask << offset)) | ((partialValue & bitMask) << offset);
        }

        public static ushort SetBits(ushort value, ushort partialValue, int offset, int length)
        {
            int bitMask = (1 << length) - 1;
            return Convert.ToUInt16((value & ~(bitMask << offset)) | ((partialValue & bitMask) << offset));
        }

        public static uint SetBits(uint value, uint partialValue, int offset, int length)
        {
            uint bitMask = (1U << length) - 1U;
            return (value & ~(bitMask << offset)) | ((partialValue & bitMask) << offset);
        }

        public static ulong SetBits(ulong value, ulong partialValue, int offset, int length)
        {
            ulong bitMask = (1UL << length) - 1UL;
            return (value & ~(bitMask << offset)) | ((partialValue & bitMask) << offset);
        }

        public static uint RotateLeft(this uint value, int count)
        {
            return (value << count) | (value >> (32 - count));
        }

        public static uint RotateRight(this uint value, int count)
        {
            return (value >> count) | (value << (32 - count));
        }

        public static byte ReverseBits(byte b)
        {
            int rev = (b >> 4) | ((b & 0xf) << 4);
            rev = ((rev & 0xcc) >> 2) | ((rev & 0x33) << 2);
            rev = ((rev & 0xaa) >> 1) | ((rev & 0x55) << 1);
            return (byte)rev;
        }



        public static int Reverse(int value)
        {
            return ((value >> 24) & 0xFF) | ((value >> 8) & 0xFF00) |
                   ((value & 0xFF00) << 8) | ((value & 0xFF) << 24);
        }


        public static uint Reverse(uint value)
        {
            return (value & 0x000000FFU) << 24 | (value & 0x0000FF00U) << 8 |
                   (value & 0x00FF0000U) >> 8 | (value & 0xFF000000U) >> 24;
        }
    }
}
