using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.UnitTest
{
    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    ///     Move to unit test?
    /// </remarks>
    public class HexTextDisplayByteArrayReader
    {
        public struct HexTextLine
        {
            public long Position;

            public byte[] Value;

            public string Text;
        }

        private readonly IEnumerable<string> _textLines;

        public HexTextDisplayByteArrayReader(IEnumerable<string> textLines)
        {
            _textLines = textLines;
            ContainsPositionInfo = true;
            PositionInfoLength = 16;
        }

        public bool ContainsPositionInfo { get; set; }

        public int PositionInfoLength { get; set; }

        public bool ContainsTextDisplay { get; set; }

        public int TextDisplayLength { get; set; }

        public byte[] ReadBytes()
        {
            var lines = Read().ToList();
            int length = (lines.Count - 1) * lines[0].Value.Length;
            length += lines[lines.Count - 1].Value.Length;

            var result = new byte[length];

            int dstOffset = 0;
            foreach (var hexTextLine in lines)
            {
                Buffer.BlockCopy(hexTextLine.Value, 0, result, dstOffset, hexTextLine.Value.Length);
                dstOffset += hexTextLine.Value.Length;
            }

            return result;
        }

        public IEnumerable<HexTextLine> Read()
        {
            foreach (var textLine in _textLines)
            {
                var hexTextLine = new HexTextLine();

                if (ContainsPositionInfo)
                {
                    string positionPart = textLine.Substring(0, PositionInfoLength);
                    hexTextLine.Position = long.Parse(
                        positionPart, NumberStyles.AllowHexSpecifier);
                }

                string hexValues = textLine.Substring(PositionInfoLength, 49);
                hexTextLine.Value = new byte[16];
                string[] hexValuesSplit = hexValues.Trim().Split(' ', '-');
                for (int index = 0; index < hexValuesSplit.Length; index++)
                {
                    hexTextLine.Value[index] = byte.Parse(hexValuesSplit[index], NumberStyles.HexNumber);
                }
                hexTextLine.Text = textLine.Substring(textLine.Length - 18).Trim('*');
                yield return hexTextLine;
            }
        }
    }
}
