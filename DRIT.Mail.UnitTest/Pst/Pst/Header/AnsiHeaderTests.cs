namespace DRIT.Mail.Pst.UnitTest.Pst.Header
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AnsiHeaderTests
    {
        internal static AnsiHeader CreateSample()
        {
            var header = new AnsiHeader();
            UnicodeHeaderTests.BuildSampleCommonHeader(header);
     
            header.bidNextP.Value = 0x0000000000000254;
            header.dwUnique = 0x00000045;

            header.rgnid[0] = 0x00000400;
            header.rgnid[1] = 0x00000400;
            header.rgnid[2] = 0x00000404;
            header.rgnid[3] = 0x00004000;
            header.rgnid[4] = 0x00010002;
            header.rgnid[5] = 0x00000404;
            header.rgnid[6] = 0x00000400;
            header.rgnid[7] = 0x00000400;
            header.rgnid[8] = 0x00008000;
            header.rgnid[9] = 0x00000400;
            header.rgnid[10] = 0x00000400;
            header.rgnid[11] = 0x00000400;
            header.rgnid[12] = 0x00000400;
            header.rgnid[13] = 0x00000404;
            header.rgnid[14] = 0x00000404;
            header.rgnid[15] = 0x00000404;
            header.rgnid[16] = 0x00000400;
            header.rgnid[17] = 0x00000400;
            header.rgnid[18] = 0x00000400;
            header.rgnid[19] = 0x00000400;
            header.rgnid[20] = 0x00000400;
            header.rgnid[21] = 0x00000400;
            header.rgnid[22] = 0x00000400;
            header.rgnid[23] = 0x00000400;
            header.rgnid[24] = 0x00000400;
            header.rgnid[25] = 0x00000400;
            header.rgnid[26] = 0x00000400;
            header.rgnid[27] = 0x00000400;
            header.rgnid[28] = 0x00000400;
            header.rgnid[29] = 0x00000400;
            header.rgnid[30] = 0x00000400;
            header.rgnid[31] = 0x0000040f;

            
            header.root_info.cOrphans = 0;
            header.root_info.ibFileEof = 0x00000000009f2400;
            header.root_info.ibAMapLast = 0x00000000009b4400;
            header.root_info.cbAMapFree = 0x000000000012f240;
            header.root_info.cbPMapFree = 0;
            header.root_info.brefNBT.BlockIdValue = 0x000000000000024b;
            header.root_info.brefNBT.Position = 0x0000000000905200;
            header.root_info.brefBBT.BlockIdValue = 0x0000000000000253;
            header.root_info.brefBBT.Position = 0x0000000000900a00;
            header.root_info.fAMapValid = 0x02;
            header.root_info.bARVec = 0x00;
            header.root_info.cARVec = 0x0000;

            for (int i = 0; i < header.rgbFM.Length; i++)
            {
                header.rgbFM[i] = 0xFF;
            }

            for (int i = 0; i < header.rgbFP.Length; i++)
            {
                header.rgbFP[i] = 0xFF;
            }

            header.bSentinel = 0x80;
            header.bCryptMethod = 0x01;
            header.rgbReserved = new byte[] { 0, 0 };
            header.bidNextB.Value = 0x0000000000001434;
            
            return header;
        }

        

        [TestMethod]
        public void Write_Read()
        {
            var expected = CreateSample();

            var actual = new AnsiHeader();
            
            using (var stream = new MemoryStream())
            {
                expected.WriteWithCalculatingCrc(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            AssertHeader(actual);
        }

        internal static void AssertHeader(AnsiHeader ansiHeader)
        {
            var headerValidator = new CommonHeaderValidator(ansiHeader);

            Assert.IsTrue(headerValidator.IsValid());

            Assert.AreEqual((UInt64)596, ansiHeader.bidNextP.Value);
            Assert.AreEqual((UInt32)69, ansiHeader.dwUnique);

            Assert.AreEqual(32, ansiHeader.rgnid.Length);
            Assert.AreEqual(NidType.NID_TYPE_HID, NodeID.GetNidType(ansiHeader.rgnid[0]));
            Assert.AreEqual(NidType.NID_TYPE_NORMAL_MESSAGE, NodeID.GetNidType(ansiHeader.rgnid[2]));
            Assert.AreEqual(NidType.NID_TYPE_NORMAL_FOLDER, NodeID.GetNidType(ansiHeader.rgnid[4]));

            Assert.AreEqual(0U, ansiHeader.root_info.cOrphans);
            Assert.AreEqual(10429440, ansiHeader.root_info.ibFileEof);
            Assert.AreEqual(10175488, ansiHeader.root_info.ibAMapLast);
            Assert.AreEqual(1241664, ansiHeader.root_info.cbAMapFree);
            Assert.AreEqual(0, ansiHeader.root_info.cbPMapFree);

            Assert.AreEqual(587, ansiHeader.root_info.brefNBT.BlockIdValue);
            Assert.AreEqual(9458176, ansiHeader.root_info.brefNBT.Position);
            Assert.AreEqual(595, ansiHeader.root_info.brefBBT.BlockIdValue);
            Assert.AreEqual(9439744, ansiHeader.root_info.brefBBT.Position);

            Assert.AreEqual(2, ansiHeader.root_info.fAMapValid);

            Assert.AreEqual(128, ansiHeader.rgbFM.Length);
            Assert.AreEqual(128, ansiHeader.rgbFP.Length);

            Assert.AreEqual(128, ansiHeader.bSentinel);
            Assert.AreEqual(1, ansiHeader.bCryptMethod);
            Assert.AreEqual((uint)5172, ansiHeader.bidNextB.Value);
        }
    }
}
