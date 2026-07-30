namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi.NamePropertyLookup;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class NAMEIDTests
    {
        [TestMethod]
        public void BucketCount()
        {
            ////int bucketCount = (5 ^ (129 & 0xFFFF)) % 251;

            //byte first = 5;
            //byte second = 129;

            //int bucketCount = (first ^ (second & 0xFFFF)) % 251;

            uint first = BitConverter.ToUInt32(new byte[] { 0x5, 0x81, 0x0, 0x0 }, 0);
            uint second = BitConverter.ToUInt32(new byte[] { 0xC, 0x0, 0x14, 0x0 }, 0);

            //uint first = 0x5;
            //uint second = 0x81;

            uint secondFFFF = second & 0XFFFF;

            uint xor = first ^ secondFFFF;

            uint result = xor%251;
        }
        [TestMethod]
        public void Write_Read_N_false()
        {
            var expectedNameId = new NAMEID();
            expectedNameId.dwPropertyID = 1;
            expectedNameId.N = false;
            expectedNameId.wGuid = 2;
            expectedNameId.wPropIdx = 3;

            var actualNameId = new NAMEID();
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                expectedNameId.Write(writer);

                stream.Position = 0;

                var reader = new BinaryReader(stream);
                actualNameId.Read(reader);
            }

            Assert.AreEqual(expectedNameId.dwPropertyID, actualNameId.dwPropertyID);
            Assert.AreEqual(expectedNameId.N, actualNameId.N);
            Assert.AreEqual(expectedNameId.wGuid, actualNameId.wGuid);
            Assert.AreEqual(expectedNameId.wPropIdx, actualNameId.wPropIdx);
        }

        [TestMethod]
        public void Write_Read_N_true()
        {
            var expectedNameId = new NAMEID();
            expectedNameId.dwPropertyID = UInt32.MaxValue -1;
            expectedNameId.N = true;
            expectedNameId.wGuid = (UInt16.MaxValue / 2) - 2;
            expectedNameId.wPropIdx = UInt16.MaxValue - 3;

            var actualNameId = new NAMEID();
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                expectedNameId.Write(writer);

                stream.Position = 0;

                var reader = new BinaryReader(stream);
                actualNameId.Read(reader);
            }

            Assert.AreEqual(expectedNameId.dwPropertyID, actualNameId.dwPropertyID);
            Assert.AreEqual(expectedNameId.N, actualNameId.N);
            Assert.AreEqual(expectedNameId.wGuid, actualNameId.wGuid);
            Assert.AreEqual(expectedNameId.wPropIdx, actualNameId.wPropIdx);
        }
    }
}
