namespace DRIT.Mail.Pst.UnitTest.Folders
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class FolderAssociatedContentsTableTests
    {
        [TestMethod]
        public void Create_ReturnsNonNullTable()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = FolderAssociatedContentsTable.Create(file, node);

                Assert.IsNotNull(table);
            }
        }

        [TestMethod]
        public void Create_ReturnsTableWithColumns()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var table = FolderAssociatedContentsTable.Create(file, node);

                Assert.IsTrue(table.TableColumns.IbitOrderedColumns.Count > 0);
            }
        }

        [TestMethod]
        public void AddRow_AddsNewFAIItem()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                var table = FolderAssociatedContentsTable.Create(file, node);

                table.AddRow(0x8022);

                Assert.AreEqual(1, table.Rows.Count);
            }
        }

        [TestMethod]
        public void AddRow_MultipleTimes_AddsAllRows()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                var table = FolderAssociatedContentsTable.Create(file, node);

                table.AddRow(0x8022);
                table.AddRow(0x8023);

                Assert.AreEqual(2, table.Rows.Count);
            }
        }

        [TestMethod]
        public void DeleteRow_RemovesFAIItem()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                var table = FolderAssociatedContentsTable.Create(file, node);

                var row = table.AddRow(0x8022);
                table.DeleteRowById(row.TCROWID.dwRowID);

                Assert.AreEqual(0, table.Rows.Count);
            }
        }

        [TestMethod]
        public void GetContents_EmptyTable_ReturnsNoRows()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                var table = FolderAssociatedContentsTable.Create(file, node);

                Assert.AreEqual(0, table.GetContents().Count());
            }
        }

        [TestMethod]
        public void GetContents_PopulatedTable_ReturnsAllRows()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                var table = FolderAssociatedContentsTable.Create(file, node);

                table.AddRow(0x8022);
                table.AddRow(0x8023);

                Assert.AreEqual(2, table.GetContents().Count());
            }
        }

        [TestMethod]
        public void GetTemplateProperties_ReturnsNonEmptyList()
        {
            var properties = FolderAssociatedContentsTable.GetTemplateProperties();

            Assert.IsTrue(properties.Any());
        }
    }
}
