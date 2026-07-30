using System;
using System.Collections.Generic;

namespace DRIT.Mail.Pst.Shared.IO
{
    /// <summary>
    /// Represents the HexTextDisplayByteArrayReader class.
    /// </summary>
    internal class HexTextDisplayByteArrayReader
    {
        private readonly List<string> _lines;
        private int _position;

        /// <summary>
        /// Initializes a new instance of the <see cref="HexTextDisplayByteArrayReader"/> class.
        /// </summary>
        public HexTextDisplayByteArrayReader(List<string> lines)
        {
            _lines = lines;
        }

        /// <summary>
        /// Gets or sets the PositionInfoLength.
        /// </summary>
        public int PositionInfoLength { get; set; }

        /// <summary>
        /// The ReadBytes method.
        /// </summary>
        public byte[] ReadBytes()
        {
            var bytes = new List<byte>();
            foreach (var line in _lines)
            {
                var processedLine = line;
                if (PositionInfoLength > 0 && processedLine.Length > PositionInfoLength)
                {
                    processedLine = processedLine.Substring(PositionInfoLength);
                }
                processedLine = processedLine.Replace('-', ' ');
                var parts = processedLine.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in parts)
                {
                    if (part.Length == 2 && byte.TryParse(part, System.Globalization.NumberStyles.HexNumber, null, out byte b))
                    {
                        bytes.Add(b);
                    }
                }
            }
            return bytes.ToArray();
        }
    }
}
