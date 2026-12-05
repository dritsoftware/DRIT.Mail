using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Bytes
{
    /// <summary>
    /// Helps perform certain operations on primative types
    /// that deal with bits
    /// </summary>
    internal sealed class BitHelper
    {
        /// <summary>
        /// The max number of bits in byte
        /// </summary>
        public const int BitSizeByte = 8;
        /// <summary>
        /// The max number of bits in short 
        /// </summary>
        public const int BitSizeShort = 16;
        /// <summary>
        /// The max number of bits in int
        /// </summary>
        public const int BitSizeInt = 32;

        /// <summary>
        /// The max number of bits in long
        /// </summary>
        public const int BitSizeLong = 64;


        /// <summary>
        /// Private constructor
        /// </summary>
        private BitHelper()
        {
        }




        #region Byte Methods

        /// <summary>
        /// Gets the size of the input value in bits
        /// </summary>
        /// <param name="input">The input value</param>
        /// <returns></returns>
        public static int SizeOf(byte input)
        {
            int result = 0;
            if (input == 0)
            {
                result = 0;
            }
            else if (input == 1)
            {
                result = 1;
            }
            else if (input < 0)
            {
                result = BitSizeByte;
            }
            else
            {
                int temp = 0;
                for (int i = BitSizeByte - 1; i > 1; i--)
                {
                    temp = 1 << i - 1;
                    if ((input & temp) == temp)
                    {
                        result = i;
                        break;
                    }
                }
            }
            return result;
        }


        /// <summary>
        /// Gets the bits from a number as a number.
        /// </summary>
        /// <param name="input">The input value.</param>
        /// <param name="startIndex"></param>
        /// <returns></returns>
        public static byte GetBits(byte input, int startIndex)
        {
            return GetBits(input, startIndex, BitSizeByte, false);
        }


        /// <summary>
        /// Gets the bits.
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">Start index of the p.</param>
        /// <param name="shift">if set to <c>true</c> [p shift].</param>
        /// <returns></returns>
        public static byte GetBits(byte input, int startIndex, bool shift)
        {
            return GetBits(input, startIndex, BitSizeByte, shift);
        }


        /// <summary>
        /// Gets the bits.
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">Start index of the p.</param>
        /// <param name="length">Length of the p.</param>
        /// <returns></returns>
        public static byte GetBits(byte input, int startIndex, int length)
        {
            return GetBits(input, startIndex, length, false);
        }


        /// <summary>
        /// Gets a number in the specified range of bits
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">The start index.</param>
        /// <param name="length">The length value.</param>
        /// <param name="shift">Specifies the shift value.</param>
        /// <returns></returns>
        public static byte GetBits(byte input, int startIndex, int length, bool shift)
        {
            int result = 0;
            int size = 0;
            int temp = 0;
            int lPosition = 1;
            if (input < 2 && input > 0)
            {
                return input; //Should be either a 0 or 1
            }
            size = SizeOf(input);


            if (startIndex < 1 || startIndex > BitSizeShort)
            {
                throw new ArgumentException("Start bit is out of range.", "startIndex");
            }
            if (length < 0 || length + startIndex > BitSizeByte + 1)
            {
                throw new ArgumentException("End bit is out of range.", "length");
            }
            for (int i = startIndex; (i < length + startIndex) && (lPosition <= size); i++)
            {
                temp = 1 << i - 1;
                if ((input & temp) == temp)
                {
                    result |= (1 << (lPosition - 1));
                }
                lPosition++;
            }
            if (shift && lPosition < size)
            {
                result <<= size - lPosition;
            }
            return (byte)result;
        }


        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <param name="destination">The p dest.</param>
        /// <param name="source">The source of the data.</param>
        /// <param name="sourceIndex">Index of the p source.</param>
        /// <returns></returns>
        public static byte SetBits(byte destination, byte source, int sourceIndex)
        {
            return SetBits(destination, source, sourceIndex, 0, BitSizeByte);
        }


        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <param name="destination">The p dest.</param>
        /// <param name="source">The source of the data.</param>
        /// <param name="sourceIndex">Index of the p source.</param>
        /// <param name="length">Length of the p.</param>
        /// <returns></returns>
        public static byte SetBits(byte destination, byte source, int sourceIndex, int length)
        {
            return SetBits(destination, source, sourceIndex, 0, length);
        }


        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <returns></returns>
        public static byte SetBits(byte destination, byte source, int sourceIndex,
            int destinationIndex, int length)
        {
            int sourceSize = 0;
            int lTemp1 = 0;
            if (sourceIndex < 1 || sourceIndex > BitSizeByte)
            {
                throw new ArgumentException("Start bit is out of range.", "sourceIndex");
            }
            if (destinationIndex < 0 || destinationIndex > BitSizeByte)
            {
                throw new ArgumentException("End bit is out of range.", "destinationIndex");
            }
            if (length < 0 || length + destinationIndex > BitSizeByte)
            {
                throw new ArgumentException("End bit is out of range.", "length");
            }
            source = GetBits(source, sourceIndex, length);
            sourceSize = SizeOf(source);

            int lPosition = 1;
            for (int i = destinationIndex; (i < sourceSize + destinationIndex); i++)
            {
                lTemp1 = 1 << lPosition - 1;
                if ((source & lTemp1) == lTemp1)
                {
                    destination |= ((byte)(1 << (i - 1)));
                }
                else
                {
                    lTemp1 = 1 << i - 1;
                    if ((destination & lTemp1) == lTemp1)
                    {
                        destination ^= ((byte)(1 << (i - 1)));
                    }
                }
                lPosition++;
            }
            return (byte)destination;
        }


        /// <summary>
        /// Determines whether [is bit set] [the specified p input].
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="position">The position within the data.</param>
        /// <returns>
        /// 	<c>true</c> if [is bit set] [the specified p input]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsBitSet(byte input, int position)
        {
            return GetBits(input, position, 1, false) == 1;
        }

        /// <summary>
        /// Changes the value of the bit at the specified positon
        /// </summary>
        /// <param name="input"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public static byte ChangeBit(byte input, int position)
        {
            if (position > BitSizeByte)
            {
                throw new ArgumentException("Position out of range", "position");
            }
            return input ^= (byte)(1 << (position - 1));
        }

        /// <summary>
        /// Sets the value of a bit
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="position">The position within the data.</param>
        /// <param name="on">if set to <c>true</c> [p on].</param>
        /// <returns></returns>
        public static byte SetBit(byte input, int position, bool @on)
        {
            if (position > BitSizeByte)
            {
                throw new ArgumentException("Position out of range", "position");
            }
            bool lIsSet = IsBitSet(input, position);
            if (@on && !lIsSet || @on && lIsSet)
            {
                input ^= (byte)((1 << (position - 1)));
            }
            return input;
        }

        #endregion Byte Methods



        #region Short Methods

        /// <summary>
        /// Checks to see if number is less than 0.
        /// </summary>
        /// <param name="inputValue"></param>
        /// <returns></returns>
        public static bool IsNegative(short inputValue)
        {
            return (inputValue & 0x8000) == 0x8000;
        }

        /// <summary>
        /// Changes the value from positive to negative and vis versa
        /// </summary>
        /// <param name="inputValue">The value</param>
        /// <returns></returns>
        public short ChangeSign(short inputValue)
        {
            return (short)(inputValue ^ 0x8000);
        }

        /// <summary>
        /// Gets the size of the input value in bits
        /// </summary>
        /// <param name="input">The input value</param>
        /// <returns></returns>
        public static int SizeOf(short input)
        {
            int result = 0;
            if (input == 0)
            {
                result = 0;
            }
            else if (input == 1)
            {
                result = 1;
            }
            else if (input < 0)
            {
                result = BitSizeShort;
            }
            else
            {
                int lTemp = 0;
                for (int i = BitSizeShort - 1; i > 1; i--)
                {
                    lTemp = 1 << i - 1;
                    if ((input & lTemp) == lTemp)
                    {
                        result = i;
                        break;
                    }
                }
            }
            return result;
        }


        /// <summary>
        /// Gets the bits from a number as a number.
        /// </summary>
        /// <param name="input">The input value.</param>
        /// <param name="startIndex">The start index.</param>
        /// <returns></returns>
        public static short GetBits(short input, int startIndex)
        {
            return GetBits(input, startIndex, BitSizeShort, false);
        }


        /// <summary>
        /// Gets the bits.
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">Start index of the p.</param>
        /// <param name="shift">if set to <c>true</c> [p shift].</param>
        /// <returns></returns>
        public static short GetBits(short input, int startIndex, bool shift)
        {
            return GetBits(input, startIndex, BitSizeShort, shift);
        }


        /// <summary>
        /// Gets the bits.
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">Start index of the p.</param>
        /// <param name="length">Length of the p.</param>
        /// <returns></returns>
        public static short GetBits(short input, int startIndex, int length)
        {
            return GetBits(input, startIndex, length, false);
        }


        /// <summary>
        /// Gets a number in the specified range of bits
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">The start index.</param>
        /// <param name="length">The length value.</param>
        /// <param name="shift">Specifies the shift value.</param>
        /// <returns></returns>
        public static short GetBits(short input, int startIndex, int length, bool shift)
        {
            int lRetval = 0, lSize = 0, lTemp = 0;
            int lPosition = 1;
            if (input < 2 && input > 0)
            {
                return input; //Should be either a 0 or 1
            }
            lSize = SizeOf(input);


            if (startIndex < 1 || startIndex > BitSizeShort)
            {
                throw new ArgumentException("Start bit is out of range.", "startIndex");
            }
            if (length < 0 || length + startIndex > BitSizeShort + 1)
            {
                throw new ArgumentException("End bit is out of range.", "length");
            }
            for (int i = startIndex; (i < length + startIndex) && (lPosition <= lSize); i++)
            {
                lTemp = 1 << i - 1;
                if ((input & lTemp) == lTemp)
                {
                    lRetval |= (1 << (lPosition - 1));
                }
                lPosition++;
            }
            if (shift && lPosition < lSize)
            {
                lRetval <<= lSize - lPosition;
            }
            return (short)lRetval;
        }


        /// <summary>
        /// Gets a number in the specified range of bits
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">The start index.</param>
        /// <param name="length">The length value.</param>
        /// <param name="shift">Specifies the shift value.</param>
        /// <returns></returns>
        public static ushort GetBits(ushort input, int startIndex, int length, bool shift)
        {
            int result = 0;
            int size = 0;
            int temp = 0;
            int position = 1;
            if (input < 2 && input > 0)
            {
                return input; //Should be either a 0 or 1
            }
            size = SizeOf(input);


            if (startIndex < 1 || startIndex > BitSizeShort)
            {
                throw new ArgumentException("Start bit is out of range.", "startIndex");
            }

            if (length < 0 || length + startIndex > BitSizeShort + 1)
            {
                throw new ArgumentException("End bit is out of range.", "length");
            }

            for (int i = startIndex; (i < length + startIndex) && (position <= size); i++)
            {
                temp = 1 << i - 1;
                if ((input & temp) == temp)
                {
                    result |= (1 << (position - 1));
                }
                position++;
            }

            if (shift && position < size)
            {
                result <<= size - position;
            }
            return (ushort)result;
        }
        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <param name="destination">The p dest.</param>
        /// <param name="source">The source of the data.</param>
        /// <param name="sourceIndex">Index of the p source.</param>
        /// <returns></returns>
        public static short SetBits(short destination, short source, int sourceIndex)
        {
            return SetBits(destination, source, sourceIndex, 0, BitSizeShort);
        }

        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <param name="destination">The p dest.</param>
        /// <param name="source">The source of the data.</param>
        /// <param name="sourceIndex">Index of the p source.</param>
        /// <param name="length">Length of the p.</param>
        /// <returns></returns>
        public static int SetBits(short destination, short source, int sourceIndex, int length)
        {
            return SetBits(destination, source, sourceIndex, 0, length);
        }


        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <returns></returns>
        public static short SetBits(short destination, short source, int sourceIndex,
            int destinationIndex, int length)
        {
            int sourceSize = 0;
            int temp1 = 0;
            if (sourceIndex < 1 || sourceIndex > BitSizeShort)
            {
                throw new ArgumentException("Start bit is out of range.", "sourceIndex");
            }
            if (destinationIndex < 0 || destinationIndex > BitSizeShort)
            {
                throw new ArgumentException("End bit is out of range.", "destinationIndex");
            }
            if (length < 0 || length + destinationIndex > BitSizeShort)
            {
                throw new ArgumentException("End bit is out of range.", "length");
            }
            source = GetBits(source, sourceIndex, length);
            sourceSize = SizeOf(source);

            int position = 1;
            for (int i = destinationIndex; (i < sourceSize + destinationIndex); i++)
            {
                temp1 = 1 << position - 1;
                if ((source & temp1) == temp1)
                {
                    destination |= ((short)(1 << (i - 1)));
                }
                else
                {
                    temp1 = 1 << i - 1;
                    if ((destination & temp1) == temp1)
                    {
                        destination ^= ((short)(1 << (i - 1)));
                    }
                }
                position++;
            }
            return destination;
        }


        /// <summary>
        /// Determines whether [is bit set] [the specified p input].
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="position">The position within the data.</param>
        /// <returns>
        /// 	<c>true</c> if [is bit set] [the specified p input]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsBitSet(short input, int position)
        {
            return GetBits(input, position, 1, false) == 1;
        }


        /// <summary>
        /// Changes the value of the bit at the specified positon
        /// </summary>
        /// <param name="input"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public static short ChangeBit(short input, int position)
        {
            if (position > BitSizeShort)
            {
                throw new ArgumentException("Position out of range", "position");
            }
            return input ^= (short)(1 << (position - 1));
        }

        /// <summary>
        /// Sets the value of a bit
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="position">The position within the data.</param>
        /// <param name="on">if set to <c>true</c> [p on].</param>
        /// <returns></returns>
        public static short SetBit(short input, int position, bool @on)
        {
            if (position > BitSizeShort)
            {
                throw new ArgumentException("Position out of range", "position");
            }
            bool isSet = IsBitSet(input, position);
            if (@on && !isSet || @on && isSet)
            {
                input ^= (short)(1 << (position - 1));
            }
            return input;
        }

        #endregion Short Methods


        #region Int Methods



        /// <summary>
        /// Checks to see if number is less than 0.
        /// </summary>
        /// <param name="inputValue"></param>
        /// <returns></returns>
        public static bool IsNegative(int inputValue)
        {
            return (inputValue & 0x80000000) == 0x80000000;
        }

        /// <summary>
        /// Changes the value from positive to negative and vis versa
        /// </summary>
        /// <param name="inputValue">The value</param>
        /// <returns></returns>
        public int ChangeSign(int inputValue)
        {
            return (int)(inputValue ^ 0x80000000);
        }

        /// <summary>
        /// Gets the size of the input value in bits
        /// </summary>
        /// <param name="input">The input value</param>
        /// <returns></returns>
        public static int SizeOf(int input)
        {
            int result = 0;
            if (input == 0)
            {
                result = 0;
            }
            else if (input == 1)
            {
                result = 1;
            }
            else if (input < 0)
            {
                result = BitSizeInt;
            }
            else
            {
                int temp = 0;
                for (int i = BitSizeInt - 1; i > 1; i--)
                {
                    temp = 1 << i - 1;
                    if ((input & temp) == temp)
                    {
                        result = i;
                        break;
                    }
                }
            }
            return result;
        }


        /// <summary>
        /// Gets the bits from a number as a number.
        /// </summary>
        /// <param name="input">The input value.</param>
        /// <param name="startIndex">The start position.</param>
        /// <returns></returns>
        public static int GetBits(int input, int startIndex)
        {
            return GetBits(input, startIndex, BitSizeInt, false);
        }


        /// <summary>
        /// Gets the bits.
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">Start index of the p.</param>
        /// <param name="shift">if set to <c>true</c> [p shift].</param>
        /// <returns></returns>
        public static int GetBits(int input, int startIndex, bool shift)
        {
            return GetBits(input, startIndex, BitSizeInt, shift);
        }


        /// <summary>
        /// Gets the bits.
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">Start index of the p.</param>
        /// <param name="length">Length of the p.</param>
        /// <returns></returns>
        public static int GetBits(int input, int startIndex, int length)
        {
            return GetBits(input, startIndex, length, false);
        }


        /// <summary>
        /// Gets a number in the specified range of bits
        /// </summary>

        /// <returns></returns>
        public static int GetBits(int input, int startIndex, int length, bool shift)
        {
            int result = 0;
            int size = 0;
            int temp = 0;
            int position = 1;
            if (input < 2 && input > 0)
            {
                return input; //Should be either a 0 or 1
            }
            size = SizeOf(input);


            if (startIndex < 1 || startIndex > BitSizeInt)
            {
                throw new ArgumentException("Start bit is out of range.", "startIndex");
            }
            if (length < 0 || length + startIndex > BitSizeInt + 1)
            {
                throw new ArgumentException("End bit is out of range.", "length");
            }
            for (int i = startIndex; (i < length + startIndex) && (position <= size); i++)
            {
                temp = 1 << i - 1;
                if ((input & temp) == temp)
                {
                    result |= (1 << (position - 1));
                }
                position++;
            }
            if (shift && position < size)
            {
                result <<= size - position;
            }
            return result;
        }


        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <param name="destination">The p dest.</param>
        /// <param name="source">The source of the data.</param>
        /// <param name="sourceIndex">Index of the p source.</param>
        /// <returns></returns>
        public static int SetBits(int destination, int source, int sourceIndex)
        {
            return SetBits(destination, source, sourceIndex, 0, BitSizeInt);
        }

        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <param name="destination">The p dest.</param>
        /// <param name="source">The source of the data.</param>
        /// <param name="sourceIndex">Index of the p source.</param>
        /// <param name="length">Length of the p.</param>
        /// <returns></returns>
        public static int SetBits(int destination, int source, int sourceIndex, int length)
        {
            return SetBits(destination, source, sourceIndex, 0, length);
        }


        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <returns></returns>
        public static int SetBits(int destination, int source, int sourceIndex,
            int destinationIndex, int length)
        {
            int sourceSize = 0;
            int temp1 = 0;
            if (sourceIndex < 1 || sourceIndex > BitSizeInt)
            {
                throw new ArgumentException("Start bit is out of range.", "sourceIndex");
            }
            if (destinationIndex < 0 || destinationIndex > BitSizeInt)
            {
                throw new ArgumentException("End bit is out of range.", "destinationIndex");
            }
            if (length < 0 || length + destinationIndex > BitSizeInt)
            {
                throw new ArgumentException("End bit is out of range.", "length");
            }
            source = GetBits(source, sourceIndex, length);
            sourceSize = SizeOf(source);

            int lPosition = 1;
            for (int i = destinationIndex; (i < sourceSize + destinationIndex); i++)
            {
                temp1 = 1 << lPosition - 1;
                if ((source & temp1) == temp1)
                {
                    destination |= (1 << (i - 1));
                }
                else
                {
                    temp1 = 1 << i - 1;
                    if ((destination & temp1) == temp1)
                    {
                        destination ^= (1 << (i - 1));
                    }
                }
                lPosition++;
            }
            return destination;
        }


        /// <summary>
        /// Determines whether [is bit set] [the specified p input].
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="position">The position within the data.</param>
        /// <returns>
        /// 	<c>true</c> if [is bit set] [the specified p input]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsBitSet(int input, int position)
        {
            return GetBits(input, position, 1, false) == 1;
        }

        /// <summary>
        /// Changes the value of the bit at the specified positon
        /// </summary>
        /// <param name="input"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public static int ChangeBit(int input, int position)
        {
            if (position > BitSizeInt)
            {
                throw new ArgumentException("Position out of range", "position");
            }
            return input ^= (1 << (position - 1));
        }

        /// <summary>
        /// Sets the value of a bit
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="position">The position within the data.</param>
        /// <param name="on">if set to <c>true</c> [p on].</param>
        /// <returns></returns>
        public static int SetBit(int input, int position, bool @on)
        {
            if (position > BitSizeInt)
            {
                throw new ArgumentException("Position out of range", "position");
            }
            bool lIsSet = IsBitSet(input, position);
            if (@on && !lIsSet || @on && lIsSet)
            {
                input ^= (1 << (position - 1));
            }
            return input;
        }

        #endregion Int Methods

        #region UInt

        ///// <summary>
        ///// Gets a number in the specified range of bits
        ///// </summary>

        ///// <returns></returns>
        //public static uint GetBits(uint input, int startIndex, int length, bool shift)
        //{
        //    uint result = 0;
        //    int size = 0;
        //    int temp = 0;
        //    int position = 1;
        //    if (input < 2 && input > 0)
        //    {
        //        return input; //Should be either a 0 or 1
        //    }
        //    size = SizeOf(input);


        //    if (startIndex < 1 || startIndex > BitSizeInt)
        //    {
        //        throw new ArgumentException("Start bit is out of range.", "startIndex");
        //    }
        //    if (length < 0 || length + startIndex > BitSizeInt + 1)
        //    {
        //        throw new ArgumentException("End bit is out of range.", "length");
        //    }
        //    for (int i = startIndex; (i < length + startIndex) && (position <= size); i++)
        //    {
        //        temp = 1 << i - 1;
        //        if ((input & temp) == temp)
        //        {
        //            result |= (1 << (position - 1));
        //        }
        //        position++;
        //    }
        //    if (shift && position < size)
        //    {
        //        result <<= size - position;
        //    }
        //    return result;
        //}
        #endregion

        #region Long Methods

        /// <summary>
        /// Checks to see if number is less than 0.
        /// </summary>
        /// <param name="inputValue"></param>
        /// <returns></returns>
        public static bool IsNegative(long inputValue)
        {
            return (((ulong)inputValue) & 0x8000000000000000) == 0x8000000000000000;
        }

        /// <summary>
        /// Changes the value from positive to negative and vis versa
        /// </summary>
        /// <param name="inputValue">The value</param>
        /// <returns></returns>
        public long ChangeSign(long inputValue)
        {
            return (long)(((ulong)inputValue) ^ 0x8000000000000000);
        }

        /// <summary>
        /// Gets the size of the input value in bits
        /// </summary>
        /// <param name="input">The input value</param>
        /// <returns></returns>
        public static int SizeOf(long input)
        {
            int result = 0;
            if (input == 0)
            {
                result = 0;
            }
            else if (input == 1)
            {
                result = 1;
            }
            else if (input < 0)
            {
                result = BitSizeLong;
            }
            else
            {
                long temp = 0;
                for (int i = BitSizeLong - 1; i > 1; i--)
                {
                    temp = 1 << i - 1;
                    if ((input & temp) == temp)
                    {
                        result = i;
                        break;
                    }
                }
            }
            return result;
        }


        /// <summary>
        /// Gets the bits from a number as a number.
        /// </summary>
        /// <param name="input">The input value.</param>
        /// <param name="startIndex">The start index.</param>
        /// <returns></returns>
        public static long GetBits(long input, int startIndex)
        {
            return GetBits(input, startIndex, BitSizeLong, false);
        }


        /// <summary>
        /// Gets the bits.
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">Start index of the p.</param>
        /// <param name="shift">if set to <c>true</c> [p shift].</param>
        /// <returns></returns>
        public static long GetBits(long input, int startIndex, bool shift)
        {
            return GetBits(input, startIndex, BitSizeLong, shift);
        }


        /// <summary>
        /// Gets the bits.
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">Start index of the p.</param>
        /// <param name="length">Length of the p.</param>
        /// <returns></returns>
        public static long GetBits(long input, int startIndex, int length)
        {
            return GetBits(input, startIndex, length, false);
        }


        /// <summary>
        /// Gets a number in the specified range of bits
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="startIndex">The start index.</param>
        /// <param name="length">The length value.</param>
        /// <param name="shift">Specifies the shift value.</param>
        /// <returns></returns>
        public static long GetBits(long input, int startIndex, int length, bool shift)
        {
            long result = 0;
            long size = 0;
            long temp = 0;
            long position = 1;
            if (input < 2 && input > 0)
            {
                return input; //Should be either a 0 or 1
            }
            size = SizeOf(input);


            if (startIndex < 1 || startIndex > BitSizeLong)
            {
                throw new ArgumentException("Start bit is out of range.", "startIndex");
            }

            if (length < 0 || length + startIndex > BitSizeLong + 1)
            {
                throw new ArgumentException("End bit is out of range.", "length");
            }

            for (int i = startIndex; (i < length + startIndex) && (position <= size); i++)
            {
                temp = (1 << i) - 1;
                if ((input & temp) == temp)
                {
                    result |= 1U << ((int)(position - 1));
                }
                position++;
            }
            if (shift && position < size)
            {
                result <<= ((int)(size - position));
            }
            return result;
        }


        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <param name="destination">The p dest.</param>
        /// <param name="pSource">The p source.</param>
        /// <param name="sourceIndex">Index of the p source.</param>
        /// <returns></returns>
        public static long SetBits(long destination, long pSource, int sourceIndex)
        {
            return SetBits(destination, pSource, sourceIndex, 0, BitSizeLong);
        }

        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <param name="destination">The p dest.</param>
        /// <param name="pSource">The p source.</param>
        /// <param name="sourceIndex">Index of the p source.</param>
        /// <param name="length">Length of the p.</param>
        /// <returns></returns>
        public static long SetBits(long destination, long pSource, int sourceIndex, int length)
        {
            return SetBits(destination, pSource, sourceIndex, 0, length);
        }


        /// <summary>
        /// Sets the bits.
        /// </summary>
        /// <returns></returns>
        public static long SetBits(long destination, long pSource, int sourceIndex,
            int destinationIndex, int length)
        {
            long sourceSize = 0;
            long temp1 = 0;
            if (sourceIndex < 1 || sourceIndex > BitSizeLong)
            {
                throw new ArgumentException("Start bit is out of range.", "sourceIndex");
            }
            if (destinationIndex < 0 || destinationIndex > BitSizeLong)
            {
                throw new ArgumentException("End bit is out of range.", "destinationIndex");
            }
            if (length < 0 || length + destinationIndex > BitSizeLong)
            {
                throw new ArgumentException("End bit is out of range.", "length");
            }
            pSource = GetBits(pSource, sourceIndex, length);
            sourceSize = SizeOf(pSource);

            int lPosition = 1;
            for (int i = destinationIndex; i < sourceSize + destinationIndex; i++)
            {
                temp1 = (1 << lPosition) - 1;
                if ((pSource & temp1) == temp1)
                {
                    destination |= 1U << (i - 1);
                }
                else
                {
                    temp1 = (1 << i) - 1;
                    if ((destination & temp1) == temp1)
                    {
                        destination ^= 1 << (i - 1);
                    }
                }
                lPosition++;
            }
            return destination;
        }


        /// <summary>
        /// Determines whether [is bit set] [the specified p input].
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="position">The position within the data.</param>
        /// <returns>
        /// 	<c>true</c> if [is bit set] [the specified p input]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsBitSet(long input, int position)
        {
            return GetBits(input, position, 1, false) == 1;
        }

        /// <summary>
        /// Changes the value of the bit at the specified positon
        /// </summary>
        /// <param name="input"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public static long ChangeBit(long input, int position)
        {
            if (position > BitSizeLong)
            {
                throw new ArgumentException("Position out of range", "position");
            }
            return input ^= (1 << (position - 1));
        }

        /// <summary>
        /// Sets the value of a bit
        /// </summary>
        /// <param name="input">Specifies the input value.</param>
        /// <param name="position">The position within the data.</param>
        /// <param name="on">if set to <c>true</c> [p on].</param>
        /// <returns></returns>
        public static long SetBit(long input, int position, bool @on)
        {
            if (position > BitSizeLong)
            {
                throw new ArgumentException("Position out of range", "position");
            }
            bool isSet = IsBitSet(input, position);
            if (@on && !isSet || @on && isSet)
            {
                input ^= (1 << (position - 1));
            }
            return input;
        }




        #endregion Long Methods



        /// <summary>
        /// The return value is the high-order double word of the specified value.
        /// </summary>
        /// <param name="doubleWord"></param>
        /// <returns></returns>
        public static int HiDword(long doubleWord)
        {
            return ((int)(((doubleWord) >> 32) & 0xFFFFFFFF));
        }


        /// <summary>
        /// The return value is the low-order word of the specified value.
        /// </summary>
        /// <param name="doubleWord">The value</param>
        /// <returns></returns>
        public static int LoDword(long doubleWord)
        {
            return ((int)doubleWord);
        }





        /// <summary>
        /// The return value is the high-order word of the specified value.
        /// </summary>
        /// <param name="doubleWord"></param>
        /// <returns></returns>
        public static short HiWord(int doubleWord)
        {
            return ((short)(((doubleWord) >> 16) & 0xFFFF));
        }


        /// <summary>
        /// The return value is the low-order word of the specified value.
        /// </summary>
        /// <param name="pDWord">The value</param>
        /// <returns></returns>
        public static short LoWord(int pDWord)
        {
            return ((short)pDWord);
        }


        /// <summary>
        /// The return value is the high-order byte of the specified value.
        /// </summary>
        /// <param name="word">The value</param>
        /// <returns></returns>
        public static byte HiByte(short word)
        {
            return ((byte)(((short)(word) >> 8) & 0xFF));
        }

        /// <summary>
        /// The return value is the low-order byte of the specified value.
        /// </summary>
        /// <param name="word">The value</param>
        /// <returns></returns>
        public static byte LoByte(short word)
        {
            return ((byte)word);
        }

        /// <summary>
        /// Makes a 64 bit long from two 32 bit integers
        /// </summary>
        /// <param name="valueLow">The low order value.</param>
        /// <param name="valueHigh">The high order value.</param>
        /// <returns></returns>
        public static long MakeLong(int valueLow, int valueHigh)
        {
            if (valueHigh == 0)
            {
                return valueLow;
            }

            long lTemp = SizeOf(valueHigh);
            lTemp = valueHigh << (BitSizeLong - ((int)lTemp + 1));
            return (uint)valueLow | lTemp;
        }

        /// <summary>
        /// Makes a 32 bit integer from two 16 bit shorts
        /// </summary>
        /// <param name="valueLow">The low order value.</param>
        /// <param name="valueHigh">The high order value.</param>
        /// <returns></returns>
        public static int MakeDword(short valueLow, short valueHigh)
        {
            if (valueHigh == 0)
            {
                return (int)valueLow;
            }
            int lTemp = SizeOf(valueHigh);
            lTemp = valueHigh << ((BitSizeInt) - (lTemp + 1));

            return lTemp | (ushort)valueLow;
        }


        /// <summary>
        /// Makes a 16 bit short from two bytes
        /// </summary>
        /// <param name="valueLow">The low order value.</param>
        /// <param name="valueHigh">The high order value.</param>
        /// <returns></returns>
        public static short MakeWord(byte valueLow, byte valueHigh)
        {
            if (valueHigh == 0)
            {
                return (short)valueLow;
            }
            int lTemp = SizeOf(valueHigh);
            lTemp = valueHigh << ((BitSizeShort) - (lTemp + 1));
            return (short)(valueLow | lTemp);
        }
    }
}
