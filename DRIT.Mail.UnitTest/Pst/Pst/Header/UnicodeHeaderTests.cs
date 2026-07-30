namespace DRIT.Mail.Pst.UnitTest.Pst.Header
{
    using System.IO;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeHeaderTests
    {
        internal static UnicodeHeader CreateSample()
        {
            var header = new UnicodeHeader();
            BuildSampleCommonHeader(header);
            header.bidUnused.Value = 0x0000000100000004;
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

            header.qwUnused = 0;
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
            header.rgbReserved = 0;
            header.bidNextB.Value = 0x0000000000001434;
            header.dwCRCFull = 0x1fd283d6;
            return header;
        }

        internal static void BuildSampleCommonHeader(CommonHeader header)
        {
            header.dwMagic = 0x4e444221;
            header.dwCRCPartial = 0x379aa90e;
            header.wMagicClient = 0x4d53;
            header.wVer = 0x0017;
            header.wVerClient = 0x0013;
            header.bPlatformCreate = 0x01;
            header.bPlatformAccess = 0x01;
            header.dwOpenDBID = 0x0000075c;
            header.dwOpenClaimID = 0x0b997bd0;
        }

        [TestMethod]
        public void Write_Read()
        {
            var expected = CreateSample();

            var actual = new UnicodeHeader();
            actual.StopAtdwCRCFull = true;
            using (var stream = new MemoryStream())
            {
                expected.WriteWithCalculatingCrc(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            SampleHeaderTests.AssertSample(actual);
        }
    }
}
