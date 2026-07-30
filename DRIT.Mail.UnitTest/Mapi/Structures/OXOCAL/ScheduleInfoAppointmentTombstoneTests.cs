namespace DRIT.Mail.Mapi.UnitTest.Structures.OXOCAL
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi.Structures.OXOCAL;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ScheduleInfoAppointmentTombstoneTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var expectedTombstone = new ScheduleInfoAppointmentTombstone();
            var actualTombstone = new ScheduleInfoAppointmentTombstone();
            expectedTombstone.RecordsCount = 1;
            var tombStoneRecord1 = new ScheduleInfoAppointmentTombstoneRecord();
            tombStoneRecord1.StartTime = new DateTime(2010, 2, 3);
            Assert.AreEqual(new DateTime(2010, 2, 3), tombStoneRecord1.StartTime);
            tombStoneRecord1.EndTime = new DateTime(2010, 2, 4);
            Assert.AreEqual(new DateTime(2010, 2, 4), tombStoneRecord1.EndTime);

            tombStoneRecord1.GlobalObjectId = GlobalObjectIdTests.CreateSampleGlobalObjectId();
            tombStoneRecord1.GlobalObjectIdSize = Convert.ToUInt32(tombStoneRecord1.GlobalObjectId.TotalSize);
            tombStoneRecord1.Username = "TestUser";

            expectedTombstone.Records.Add(tombStoneRecord1);

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                var reader = new BinaryReader(stream);
                expectedTombstone.Write(writer);
                stream.Position = 0;
                actualTombstone.Read(reader);
            }

            Assert.AreEqual(expectedTombstone.Identifier, actualTombstone.Identifier);
            Assert.AreEqual(expectedTombstone.HeaderSize, actualTombstone.HeaderSize);
            Assert.AreEqual(expectedTombstone.Version, actualTombstone.Version);
            Assert.AreEqual(expectedTombstone.RecordsCount, actualTombstone.RecordsCount);
            Assert.AreEqual(expectedTombstone.RecordsSize, actualTombstone.RecordsSize);

            Assert.AreEqual(expectedTombstone.Records[0].StartTime, actualTombstone.Records[0].StartTime);
            Assert.AreEqual(expectedTombstone.Records[0].EndTime, actualTombstone.Records[0].EndTime);
        }
    }
}
