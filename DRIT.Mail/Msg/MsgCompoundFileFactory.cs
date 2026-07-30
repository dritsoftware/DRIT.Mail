using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DRIT.Mail.Msg.Office.Compound;
using DRIT.Mail.Msg.Office.Compound.Interop;

namespace DRIT.Mail.Msg
{
    internal class MsgCompoundFileFactory
    {
        public static ICompoundFileFactory CreateCompoundFileFactory()
        {
            return new CompoundFileFactoryAdapter();
        }
    }
}
