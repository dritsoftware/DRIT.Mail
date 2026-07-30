namespace DRIT.Mail.Pst.UnitTest.MessagingLayer
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class OutgoingQueueTableContextRowTests
    {
        [TestMethod]
        public void Create()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = OutgoingQueueTable.Create(file, node);
                var row = table.AddRow(1);
                var outgoingRow = new OutgoingQueueTableContextRow(table, row);

                outgoingRow.ClientSubmitTime = new DateTime(2024, 1, 15, 10, 0, 0);

                table.Write();
            }
        }

        [TestMethod]
        public void ClientSubmitTime_Set_Get_ReturnsValue()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = OutgoingQueueTable.Create(file, node);
                var row = table.AddRow(1);
                var outgoingRow = new OutgoingQueueTableContextRow(table, row);

                var expectedTime = new DateTime(2024, 1, 15, 10, 0, 0);
                outgoingRow.ClientSubmitTime = expectedTime;

                Assert.AreEqual(expectedTime, outgoingRow.ClientSubmitTime);
            }
        }

        [TestMethod]
        public void LtpRowId_Set_Get_ReturnsValue()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = OutgoingQueueTable.Create(file, node);
                var row = table.AddRow(1);
                var outgoingRow = new OutgoingQueueTableContextRow(table, row);

                outgoingRow.LtpRowId = 42;

                Assert.AreEqual(42, outgoingRow.LtpRowId);
            }
        }

        [TestMethod]
        public void LtpRowVer_Set_Get_ReturnsValue()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = OutgoingQueueTable.Create(file, node);
                var row = table.AddRow(1);
                var outgoingRow = new OutgoingQueueTableContextRow(table, row);

                outgoingRow.LtpRowVer = 7;

                Assert.AreEqual(7, outgoingRow.LtpRowVer);
            }
        }

        [TestMethod]
        public void SpoolerStatus_Set_Get_ReturnsValue()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = OutgoingQueueTable.Create(file, node);
                var row = table.AddRow(1);
                var outgoingRow = new OutgoingQueueTableContextRow(table, row);

                outgoingRow.SpoolerStatus = 3;

                Assert.AreEqual(3, outgoingRow.SpoolerStatus);
            }
        }

        [TestMethod]
        public void SubmitFlags_Set_Get_ReturnsValue()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = OutgoingQueueTable.Create(file, node);
                var row = table.AddRow(1);
                var outgoingRow = new OutgoingQueueTableContextRow(table, row);

                outgoingRow.SubmitFlags = 1;

                Assert.AreEqual(1, outgoingRow.SubmitFlags);
            }
        }

        [TestMethod]
        public void GetTypedRows_AfterAddRow_ReturnsRow()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = OutgoingQueueTable.Create(file, node);
                table.AddRow(1);

                int count = 0;
                foreach (var row in table.GetTypedRows())
                {
                    count++;
                }

                Assert.AreEqual(1, count);
            }
        }
    }
}
