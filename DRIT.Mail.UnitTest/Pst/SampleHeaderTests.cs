using System.Reflection;

namespace DRIT.Mail.Pst.UnitTest
{
    using System;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using System.IO;
    using System.Linq;
    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Pst.Shared.Reflection;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    /// <summary>
    ///     MS-PST 3.2 Sample Header Page 151
    /// </summary>
    [TestClass]
    public class SampleHeaderTests
    {
        [TestMethod]
        public void Test()
        {
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Pst.UnitTest.TestFiles.SampleHeader.txt", Assembly.GetExecutingAssembly()).ToList();
            var bytes = new HexTextDisplayByteArrayReader(testFileLines).ReadBytes();

            var unicodeHeader = new UnicodeHeader();
            unicodeHeader.StopAtdwCRCFull = true;
            using (var stream = new MemoryStream(bytes))
            {
                unicodeHeader.Read(new BinaryReader(stream));
                
            }

            AssertSample(unicodeHeader);
        }

        internal static void AssertSample(UnicodeHeader unicodeHeader)
        {
            var headerValidator = new CommonHeaderValidator(unicodeHeader);

            Assert.IsTrue(headerValidator.IsValid());

            Assert.AreEqual((UInt64)4294967300, unicodeHeader.bidUnused.Value);
            Assert.AreEqual((UInt64)596, unicodeHeader.bidNextP.Value);
            Assert.AreEqual((UInt32)69, unicodeHeader.dwUnique);

            Assert.AreEqual(32, unicodeHeader.rgnid.Length);
            Assert.AreEqual(NidType.NID_TYPE_HID, NodeID.GetNidType(unicodeHeader.rgnid[0]));
            Assert.AreEqual(NidType.NID_TYPE_NORMAL_MESSAGE, NodeID.GetNidType(unicodeHeader.rgnid[2]));
            Assert.AreEqual(NidType.NID_TYPE_NORMAL_FOLDER, NodeID.GetNidType(unicodeHeader.rgnid[4]));

            Assert.AreEqual((ulong)0, unicodeHeader.root_info.cOrphans);
            Assert.AreEqual(10429440, unicodeHeader.root_info.ibFileEof);
            Assert.AreEqual(10175488, unicodeHeader.root_info.ibAMapLast);
            Assert.AreEqual(1241664, unicodeHeader.root_info.cbAMapFree);
            Assert.AreEqual(0, unicodeHeader.root_info.cbPMapFree);

            Assert.AreEqual(587, unicodeHeader.root_info.brefNBT.BlockIdValue);
            Assert.AreEqual(9458176, unicodeHeader.root_info.brefNBT.Position);
            Assert.AreEqual(595, unicodeHeader.root_info.brefBBT.BlockIdValue);
            Assert.AreEqual(9439744, unicodeHeader.root_info.brefBBT.Position);

            Assert.AreEqual(2, unicodeHeader.root_info.fAMapValid);

            Assert.AreEqual(128, unicodeHeader.rgbFM.Length);
            Assert.AreEqual(128, unicodeHeader.rgbFP.Length);

            Assert.AreEqual(128, unicodeHeader.bSentinel);
            Assert.AreEqual(1, unicodeHeader.bCryptMethod);
            Assert.AreEqual((ulong)5172, unicodeHeader.bidNextB.Value);
            Assert.AreEqual((ulong)533890006, unicodeHeader.dwCRCFull);
        }
    }
}
