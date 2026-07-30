using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Msg.UnitTest
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MsgAttachmentListTests
    {
        [TestMethod]
        public void BuildAttachmentEntryName_1()
        {
            Assert.AreEqual("__attach_version1.0_#00000001", MsgAttachmentList.BuildAttachmentEntryName(1));
        }
    }
}
