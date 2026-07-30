using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Bytes
{
    internal class BitInfo
    {
        public byte Value { get; set; }

        public long Position { get; set; }

        public BitInfo(byte value)
        {
            this.Value = value;
        }

        public BitInfo(byte value, long position)
        {
            this.Value = value;
            this.Position = position;
        }

        public override string ToString()
        {
            // Print bits from most significant to least significant (bit 7 to bit 0)
            string result = string.Format(
                "{0}{1}{2}{3}{4}{5}{6}{7}",
                this.GetBitAsString(7),
                this.GetBitAsString(6),
                this.GetBitAsString(5),
                this.GetBitAsString(4),
                this.GetBitAsString(3),
                this.GetBitAsString(2),
                this.GetBitAsString(1),
                this.GetBitAsString(0));
            return result;
        }

        public string GetBitAsString(int index)
        {
            if (this[index])
            {
                return "1";
            }
            else
            {
                return "0";
            }
        }

        public bool this[int index]
        {
            get
            {
                return (this.Value & (1 << index)) != 0;
            }
            set
            {
                if (value)
                {
                    this.Value |= (byte)(1 << index); //set bit index 1
                }
                else
                {
                    this.Value &= (byte)(~(1 << index)); //set bit index 0
                }
            }
        }
    }
}
