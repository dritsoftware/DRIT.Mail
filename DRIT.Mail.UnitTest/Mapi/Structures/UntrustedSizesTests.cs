namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi.Algorithms;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Mapi.Structures.OXCDATA;
    using DRIT.Mail.Mapi.Structures.OXOCAL;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Lengths and counts in the data of a message or a file cannot be trusted: a length that is larger than the data
    ///     ends in one documented exception, and nothing is allocated for it.
    /// </summary>
    [TestClass]
    public class UntrustedSizesTests
    {
        private static byte[] Bytes(params uint[] values)
        {
            return values.SelectMany(BitConverter.GetBytes).ToArray();
        }

        [TestMethod]
        public void GlobalObjectId_WithASizeOfTwoGigabytes_IsRefusedWithoutAllocatingIt()
        {
            var value = new byte[16 + 4 + 8 + 8].Concat(Bytes(0x7FFFFFFF)).ToArray();

            long before = GC.GetTotalMemory(true);
            Assert.ThrowsException<EndOfStreamException>(() => new GlobalObjectId().Read(value));
            Assert.IsTrue(GC.GetTotalMemory(true) - before < 10 * 1024 * 1024);
        }

        [TestMethod]
        public void ContactAddressEntryId_WithAHugeCount_IsRefused()
        {
            var value = Bytes(0).Concat(new byte[16]).Concat(Bytes(3, 4, 0, 0x7FFFFFFF)).ToArray();

            Assert.ThrowsException<EndOfStreamException>(() => new ContactAddressEntryID().Read(new BinaryReader(new MemoryStream(value))));
        }

        [TestMethod]
        public void RecurrencePattern_WithAHugeCountOfDeletedInstances_IsRefused()
        {
            // The fixed part of a weekly pattern, then 0xFFFFFFFF deleted instances.
            var value = new byte[] { 0x04, 0x30, 0x04, 0x30, 0x0B, 0x20, 0x01, 0x00, 0x00, 0x00 }
                .Concat(Bytes(0, 1, 0, 4, 0x2022, 0, 0, 0xFFFFFFFF)).ToArray();

            Assert.ThrowsException<EndOfStreamException>(() => new RecurrencePatternStructure().Read(value));
        }

        [TestMethod]
        public void TimeZoneDefinition_WithMoreRulesThanData_IsRefused()
        {
            var value = new byte[] { 2, 1, 0x08, 0, 2, 0, 0, 0, 0xFF, 0xFF };

            Assert.ThrowsException<EndOfStreamException>(() => new TimezoneDefinitionStructure().Read(value));
        }

        [DataTestMethod]
        [DataRow(0xFFFFFFFFu)]
        [DataRow(0x10000000u)]
        public void MultipleStringProperty_WithAHugeCount_IsRefused(uint count)
        {
            var stub = new StubMapiPropertyReaderWriter();
            stub.SetValue(0x6001, PropertyType.PtypMultipleString, Bytes(count));

            Assert.ThrowsException<EndOfStreamException>(() => stub.GetMultipleString(0x6001));
        }

        [TestMethod]
        public void MultipleStringProperty_WithOffsetsOutOfOrderOrBeyondTheValue_IsRefusedAsInvalidData()
        {
            var backwards = Bytes(2, 12, 4).Concat(new byte[] { 65, 0, 66, 0 }).ToArray();
            var beyond = Bytes(1, 400).Concat(new byte[] { 65, 0 }).ToArray();
            var far = Bytes(1, 0xFFFFFFF0);

            foreach (var value in new[] { backwards, beyond, far })
            {
                var stub = new StubMapiPropertyReaderWriter();
                stub.SetValue(0x6001, PropertyType.PtypMultipleString, value);
                Assert.ThrowsException<InvalidDataException>(() => stub.GetMultipleString(0x6001));
            }
        }

        [TestMethod]
        public void FixedSizeMultipleProperty_WithoutItems_IsAnEmptyArray()
        {
            var stub = new StubMapiPropertyReaderWriter();
            stub.SetValue(0x6001, PropertyType.PtypMultipleInteger32, new byte[0]);
            stub.SetValue(0x6002, PropertyType.PtypMultipleTime, new byte[0]);

            Assert.AreEqual(0, stub.GetMultipleInteger32(0x6001).Length);
            Assert.AreEqual(0, stub.GetMultipleTime(0x6002).Length);
        }

        [TestMethod]
        public void FixedSizeMultipleProperty_WithItems_ReadsThem()
        {
            var stub = new StubMapiPropertyReaderWriter();
            stub.SetValue(0x6001, PropertyType.PtypMultipleInteger32, Bytes(1, 2, 0xFFFFFFFF));
            stub.SetValue(0x6002, PropertyType.PtypMultipleInteger16, new byte[] { 1, 0, 2, 0 });

            CollectionAssert.AreEqual(new[] { 1, 2, -1 }, stub.GetMultipleInteger32(0x6001));
            CollectionAssert.AreEqual(new short[] { 1, 2 }, stub.GetMultipleInteger16(0x6002));
        }

        [TestMethod]
        public void FixedSizeMultipleProperty_WithAPartialItem_IsRefusedAsInvalidData()
        {
            var stub = new StubMapiPropertyReaderWriter();
            stub.SetValue(0x6001, PropertyType.PtypMultipleInteger32, new byte[] { 1, 0, 0, 0, 2, 0 });
            stub.SetValue(0x6002, PropertyType.PtypMultipleInteger64, new byte[12]);
            stub.SetValue(0x6003, PropertyType.PtypMultipleGuid, new byte[17]);

            Assert.ThrowsException<InvalidDataException>(() => stub.GetMultipleInteger32(0x6001));
            Assert.ThrowsException<InvalidDataException>(() => stub.GetMultipleInteger64(0x6002));
            Assert.ThrowsException<InvalidDataException>(() => stub.GetMultipleGuid(0x6003));
        }

        [TestMethod]
        public void MultipleTimeProperty_WithATimeThatIsNotADate_IsRefusedAsInvalidData()
        {
            var stub = new StubMapiPropertyReaderWriter();
            stub.SetValue(0x6001, PropertyType.PtypMultipleTime, BitConverter.GetBytes(-1L));

            Assert.ThrowsException<InvalidDataException>(() => stub.GetMultipleTime(0x6001));
        }

        private static byte[] CompressedRtf(uint claimedSize, params byte[] data)
        {
            var blob = new byte[16 + data.Length];
            BitConverter.GetBytes((uint)(blob.Length - 4)).CopyTo(blob, 0);
            BitConverter.GetBytes(claimedSize).CopyTo(blob, 4);
            BitConverter.GetBytes(0x75465a4cu).CopyTo(blob, 8);
            data.CopyTo(blob, 16);
            BitConverter.GetBytes((uint)CLZF.CalculateCrc32(blob, 16, blob.Length - 16)).CopyTo(blob, 12);
            return blob;
        }

        [DataTestMethod]
        [DataRow(100000000u)]
        [DataRow(2000000000u)]
        [DataRow(0x7FFFFFFFu)]
        [DataRow(0x80000000u)]
        [DataRow(0xFFFFFFFFu)]
        public void CompressedRtf_WhoseHeaderClaimsMoreThanTheDataCanProduce_IsRefusedAsInvalidData(uint claimed)
        {
            Assert.ThrowsException<InvalidDataException>(() => CLZF.DecompressRTF(CompressedRtf(claimed, 1, 2, 3, 4, 5, 6)));
        }

        [TestMethod]
        public void CompressedRtf_WithAReferenceBeforeTheStart_IsRefusedAsInvalidData()
        {
            // A flag byte that makes the first item a reference, whose offset points before the data, and the data runs out.
            var blob = CompressedRtf(40, 0x01, 0xFF, 0xFF);

            Assert.ThrowsException<InvalidDataException>(() => CLZF.DecompressRTF(blob));
        }

        [TestMethod]
        public void CompressedRtf_WithAWrongChecksum_IsRefusedAsInvalidData()
        {
            var blob = CompressedRtf(10, 0, 1, 2, 3);
            blob[17] ^= 0x55;

            Assert.ThrowsException<InvalidDataException>(() => CLZF.DecompressRTF(blob));
        }
    }
}
