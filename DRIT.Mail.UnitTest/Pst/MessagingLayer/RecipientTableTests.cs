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
    public class RecipientTableTests
    {
        [TestMethod]
        public void Create()
        {
            using (var fileStream = new MemoryStream())
            {
                var file =  PstFile.CreateBlank(fileStream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = RecipientTable.Create(file, node);
                var row = table.AddRow(1);
                var recipientTableContextRow = new RecipientTableContextRow(table, row);

                recipientTableContextRow.EmailAddress = "a@test.com";

                table.Write();
            }
        }
        [TestMethod]
        public void CreateTemplate()
        {
            using (var fileStream = new MemoryStream())
            {
                var file =  PstFile.CreateBlank(fileStream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                HeapOnNodeReaderWriter heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
                var tableContext = new TableContextReaderWriter(heapOnNode);

                RecipientTable.CreateTemplate(tableContext);
            }
        }

        [TestMethod]
        public void DisplayName_Set_Get_ReturnsValue()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(fileStream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = RecipientTable.Create(file, node);
                var row = table.AddRow(1);
                var recipientRow = new RecipientTableContextRow(table, row);

                recipientRow.DisplayName = "John Doe";

                Assert.AreEqual("John Doe", recipientRow.DisplayName);
            }
        }

        [TestMethod]
        public void EmailAddress_Set_Get_ReturnsValue()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(fileStream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = RecipientTable.Create(file, node);
                var row = table.AddRow(1);
                var recipientRow = new RecipientTableContextRow(table, row);

                recipientRow.EmailAddress = "john@example.com";

                Assert.AreEqual("john@example.com", recipientRow.EmailAddress);
            }
        }

        [TestMethod]
        public void RecipientType_Set_Get_ReturnsValue()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(fileStream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = RecipientTable.Create(file, node);
                var row = table.AddRow(1);
                var recipientRow = new RecipientTableContextRow(table, row);

                recipientRow.RecipientType = 1;

                Assert.AreEqual(1, recipientRow.RecipientType);
            }
        }

        [TestMethod]
        public void AddressType_Set_Get_ReturnsValue()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(fileStream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = RecipientTable.Create(file, node);
                var row = table.AddRow(1);
                var recipientRow = new RecipientTableContextRow(table, row);

                recipientRow.AddressType = "SMTP";

                Assert.AreEqual("SMTP", recipientRow.AddressType);
            }
        }
    }
}
