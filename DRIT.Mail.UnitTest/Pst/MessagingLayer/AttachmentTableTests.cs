namespace DRIT.Mail.Pst.UnitTest.MessagingLayer
{
    using DRIT.Mail.Pst.LTPLayer;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using System.IO;

    [TestClass]
    public class AttachmentTableTests
    {
        [TestMethod]
        public void Create()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = AttachmentTable.Create(file, node);
                var row = table.AddRow(1);
                var attachmentRow = new AttachmentTableContextRow(table, row);

                attachmentRow.AttachFilename = "TestAttachFilename";

                table.Write();
            }
        }

        [TestMethod]
        public void CreateTemplate()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(fileStream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                HeapOnNodeReaderWriter heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
                var tableContext = new TableContextReaderWriter(heapOnNode);

                AttachmentTable.CreateTemplate(tableContext);
            }
        }

        [TestMethod]
        public void AttachMethod_Set_Get_ReturnsValue()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = AttachmentTable.Create(file, node);
                var row = table.AddRow(1);
                var attachmentRow = new AttachmentTableContextRow(table, row);

                attachmentRow.AttachMethod = 1;

                Assert.AreEqual(1, attachmentRow.AttachMethod);
            }
        }

        [TestMethod]
        public void AttachSize_Set_Get_ReturnsValue()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = AttachmentTable.Create(file, node);
                var row = table.AddRow(1);
                var attachmentRow = new AttachmentTableContextRow(table, row);

                attachmentRow.AttachSize = 4096;

                Assert.AreEqual(4096, attachmentRow.AttachSize);
            }
        }

        [TestMethod]
        public void LtpRowId_Set_Get_ReturnsValue()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = AttachmentTable.Create(file, node);
                var row = table.AddRow(1);
                var attachmentRow = new AttachmentTableContextRow(table, row);

                attachmentRow.LtpRowId = 10;

                Assert.AreEqual(10, attachmentRow.LtpRowId);
            }
        }

        [TestMethod]
        public void LtpRowVer_Set_Get_ReturnsValue()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = AttachmentTable.Create(file, node);
                var row = table.AddRow(1);
                var attachmentRow = new AttachmentTableContextRow(table, row);

                attachmentRow.LtpRowVer = 2;

                Assert.AreEqual(2, attachmentRow.LtpRowVer);
            }
        }

        [TestMethod]
        public void RenderingPosition_Set_Get_ReturnsValue()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = AttachmentTable.Create(file, node);
                var row = table.AddRow(1);
                var attachmentRow = new AttachmentTableContextRow(table, row);

                attachmentRow.RenderingPosition = 5;

                Assert.AreEqual(5, attachmentRow.RenderingPosition);
            }
        }
    }
}
