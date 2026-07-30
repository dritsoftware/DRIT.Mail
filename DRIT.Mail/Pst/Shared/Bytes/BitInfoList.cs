using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Bytes
{
    internal class BitInfoList : List<BitInfo>
    {
        public BitInfoList(byte[] bytes)
        {
            int i = 0;
            foreach (var b in bytes)
            {
                this.Add(new BitInfo(b, i));
                i += 8;
            }
        }
        //public static BitInfoList FromUInt32()
        //{

        //}
        public override string ToString()
        {
            var builder = new StringBuilder();

            int i = 0;
            foreach (var item in this)
            {
                if (i > 0)
                {
                    builder.Append(' ');
                }

                builder.Append(item);
                i++;
            }
            return builder.ToString();
        }
    }
}
