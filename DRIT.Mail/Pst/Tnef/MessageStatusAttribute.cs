using System;

namespace DRIT.Mail.Pst.Tnef
{
    internal class MessageStatusAttribute : IntegerAttribute
    {

        internal MessageStatusAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {
            
        }

        [Flags]
        internal enum Flags
        {
            fmsModified = 0x01,
            fmsLocal = 0x02,
            fmsSubmitted = 0x04,
            fmsRead = 0x20,
            fmsHasAttach = 0x80
        }
    }
}
