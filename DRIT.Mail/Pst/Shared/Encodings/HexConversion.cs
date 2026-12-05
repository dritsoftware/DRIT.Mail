using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Encodings
{
    /// <summary>
    /// Provides hex conversion functionality.
    /// </summary>
    internal static class HexConversion
    {
        
        /// <summary>
        /// Processes the to hex string with string builder data.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static string ToHexStringWithStringBuilder(this byte[] value)
        {
            var builder = new StringBuilder(value.Length * 2);
            foreach (byte b in value)
            {
                builder.AppendFormat("{0:X} ", b);
            }
            return builder.ToString();
        }

        /// <summary>
        /// Processes the to hex string0x data.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static string ToHexString0x(this UInt32 value)
        {
            return String.Format("0x{0:X}", value);
        }

        /// <summary>
        /// Processes the to hex string0x data.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static string ToHexString0x(this long value)
        {
            return String.Format("0x{0:X}", value);
        }

        /// <summary>
        /// Processes the to hex string0x data.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static string ToHexString0x(this ulong value)
        {
            return String.Format("0x{0:X}", value);
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="hex"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Eliminating SubString results in a 4x speedup.
        /// </remarks>
        public static byte[] HexStringToByteArray(string hex)
        {
            int numberChars = hex.Length / 2;
            byte[] bytes = new byte[numberChars];
            StringReader sr = new StringReader(hex);
            for (int i = 0; i < numberChars; i++)
            {
                bytes[i] = Convert.ToByte(new string(new char[2] { (char)sr.Read(), (char)sr.Read() }), 16);
            }
            sr.Dispose();
            return bytes;
        }

        /// <summary>
        /// Converts string to hex string.
        /// </summary>
        /// <param name="data">String to convert.</param>
        /// <returns></returns>
        public static string ToHexString(string data)
        {
            return Encoding.Default.GetString(ToHex(Encoding.Default.GetBytes(data)));
        }

        /// <summary>
        /// Convert byte to hex data.
        /// </summary>
        /// <param name="byteValue">Byte to convert.</param>
        /// <returns></returns>
        public static byte[] ToHexBytes(byte byteValue)
        {
            return ToHex(new byte[] { byteValue });
        }

        /// <summary>
        /// Converts data to hex data.
        /// </summary>
        /// <param name="data">Data to convert.</param>
        /// <returns></returns>
        public static byte[] ToHex(this byte[] data)
        {
            char[] hexChars = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };

            MemoryStream retVal = new MemoryStream(data.Length * 2);
            foreach (byte b in data)
            {
                byte[] hexByte = new byte[2];

                // left 4 bit of byte
                hexByte[0] = (byte)hexChars[(b & 0xF0) >> 4];

                // right 4 bit of byte
                hexByte[1] = (byte)hexChars[b & 0x0F];

                retVal.Write(hexByte, 0, 2);
            }

            return retVal.ToArray();
        }

        /// <summary>
        /// Converts hex byte data to normal byte data. Hex data must be in two bytes pairs, for example: 0F,FF,A3,... .
        /// </summary>
        /// <param name="hexData">Hex data.</param>
        /// <returns></returns>
        public static byte[] FromHex(byte[] hexData)
        {
            if (hexData.Length < 2 || (hexData.Length / (double)2 != Math.Floor(hexData.Length / (double)2)))
            {
                throw new Exception("Illegal hex data, hex data must be in two bytes pairs, for example: 0F,FF,A3,... .");
            }

            MemoryStream retVal = new MemoryStream(hexData.Length / 2);
            // Loop hex value pairs
            for (int i = 0; i < hexData.Length; i += 2)
            {
                byte[] hexPairInDecimal = new byte[2];
                // We need to convert hex char to decimal number, for example F = 15
                for (int h = 0; h < 2; h++)
                {
                    if (((char)hexData[i + h]) == '0')
                    {
                        hexPairInDecimal[h] = 0;
                    }
                    else if (((char)hexData[i + h]) == '1')
                    {
                        hexPairInDecimal[h] = 1;
                    }
                    else if (((char)hexData[i + h]) == '2')
                    {
                        hexPairInDecimal[h] = 2;
                    }
                    else if (((char)hexData[i + h]) == '3')
                    {
                        hexPairInDecimal[h] = 3;
                    }
                    else if (((char)hexData[i + h]) == '4')
                    {
                        hexPairInDecimal[h] = 4;
                    }
                    else if (((char)hexData[i + h]) == '5')
                    {
                        hexPairInDecimal[h] = 5;
                    }
                    else if (((char)hexData[i + h]) == '6')
                    {
                        hexPairInDecimal[h] = 6;
                    }
                    else if (((char)hexData[i + h]) == '7')
                    {
                        hexPairInDecimal[h] = 7;
                    }
                    else if (((char)hexData[i + h]) == '8')
                    {
                        hexPairInDecimal[h] = 8;
                    }
                    else if (((char)hexData[i + h]) == '9')
                    {
                        hexPairInDecimal[h] = 9;
                    }
                    else if (((char)hexData[i + h]) == 'A' || ((char)hexData[i + h]) == 'a')
                    {
                        hexPairInDecimal[h] = 10;
                    }
                    else if (((char)hexData[i + h]) == 'B' || ((char)hexData[i + h]) == 'b')
                    {
                        hexPairInDecimal[h] = 11;
                    }
                    else if (((char)hexData[i + h]) == 'C' || ((char)hexData[i + h]) == 'c')
                    {
                        hexPairInDecimal[h] = 12;
                    }
                    else if (((char)hexData[i + h]) == 'D' || ((char)hexData[i + h]) == 'd')
                    {
                        hexPairInDecimal[h] = 13;
                    }
                    else if (((char)hexData[i + h]) == 'E' || ((char)hexData[i + h]) == 'e')
                    {
                        hexPairInDecimal[h] = 14;
                    }
                    else if (((char)hexData[i + h]) == 'F' || ((char)hexData[i + h]) == 'f')
                    {
                        hexPairInDecimal[h] = 15;
                    }
                }

                // Join hex 4 bit(left hex cahr) + 4bit(right hex char) in bytes 8 it
                retVal.WriteByte((byte)((hexPairInDecimal[0] << 4) | hexPairInDecimal[1]));
            }

            return retVal.ToArray();
        }

        /// <summary>
        /// Converts specified data to HEX string.
        /// </summary>
        /// <param name="data">Data to convert.</param>
        /// <returns>Returns hex string.</returns>
        /// <exception cref="ArgumentNullException">Is raised when <b>data</b> is null reference.</exception>
        public static string ToHexString(this byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            return BitConverter.ToString(data).ToLower().Replace("-", "");
        }

        /// <summary>
        /// Processes the to hex string0x data.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static string ToHexString0x(this byte[] value)
        {
            return string.Format("0x{0}", ToHexString(value));
        }
        /// <summary>
        /// Converts specified string to HEX string.
        /// </summary>
        /// <param name="text">String to convert.</param>
        /// <returns>Returns hex string.</returns>
        /// <exception cref="ArgumentNullException">Is raised when <b>text</b> is null reference.</exception>
        public static string ToHex(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException("text");
            }

            return BitConverter.ToString(Encoding.Default.GetBytes(text)).ToLower().Replace("-", "");
        }

        
    }
}
