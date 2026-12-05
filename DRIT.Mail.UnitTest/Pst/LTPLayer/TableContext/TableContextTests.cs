using System;
using System.IO;
using System.Text;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.Folders;
using DRIT.Mail.Pst.NDBLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DRIT.Mail.Pst.Shared.Extensions;
using DRIT.Mail.Pst.PhysicalLayout;
using DRIT.Mail.Pst.LTPLayer.TableContext;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer
{
    [TestClass]
    public class TableContextTests
    {
        //TODO Test Heap and subnode saving.
        [TestMethod]
        public void AddRows_RowID_RowIndex()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var heapOnNode = Mail.Pst.LTPLayer.HeapOnNode.HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
                var tableContext = new TableContextReaderWriter(heapOnNode);

                FolderHierarchyTable.CreateTemplate(tableContext);

                tableContext.AddRow(0x00008022);
                tableContext.AddRow(0x00008042);
                tableContext.AddRow(0x00002223);

                Assert.AreEqual(0x00008022U, tableContext.Rows[0].TCROWID.dwRowID);
                Assert.AreEqual(0x00008042U, tableContext.Rows[1].TCROWID.dwRowID);
                Assert.AreEqual(0x00002223U, tableContext.Rows[2].TCROWID.dwRowID);

                Assert.AreEqual(0U, tableContext.Rows[0].TCROWID.dwRowIndex);
                Assert.AreEqual(1U, tableContext.Rows[1].TCROWID.dwRowIndex);
                Assert.AreEqual(2U, tableContext.Rows[2].TCROWID.dwRowIndex);
            }
        }

        [TestMethod]
        public void AddRows_Set_Integer_Values()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var heapOnNode = Mail.Pst.LTPLayer.HeapOnNode.HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
                var tableContext = new TableContextReaderWriter(heapOnNode);

                FolderHierarchyTable.CreateTemplate(tableContext);

                var row1 = tableContext.AddRow(0x00008022);
                var row2 = tableContext.AddRow(0x00008042);
                var row3 = tableContext.AddRow(0x00002223);

                tableContext.SetRowValue(row1, Constants.PidTagContentCount,BitConverter.GetBytes(1));
                tableContext.SetRowValue(row2, Constants.PidTagContentCount, BitConverter.GetBytes(2));
                tableContext.SetRowValue(row3, Constants.PidTagContentCount, BitConverter.GetBytes(3));

                Assert.AreEqual(1, BitConverter.ToInt32(tableContext.GetRowValue(row1, Constants.PidTagContentCount), 0));
                Assert.AreEqual(2, BitConverter.ToInt32(tableContext.GetRowValue(row2, Constants.PidTagContentCount), 0));
                Assert.AreEqual(3, BitConverter.ToInt32(tableContext.GetRowValue(row3, Constants.PidTagContentCount), 0));

                tableContext.Write();

                var readTableContext = new TableContextReaderWriter(file, node);
                stream.Position = node.Block.GetBlockStartPosition();
                readTableContext.Read(file.GetDataBlockStream());
                Assert.AreEqual(1, BitConverter.ToInt32(readTableContext.GetRowValue(row1, Constants.PidTagContentCount), 0));
                Assert.AreEqual(2, BitConverter.ToInt32(readTableContext.GetRowValue(row2, Constants.PidTagContentCount), 0));
                Assert.AreEqual(3, BitConverter.ToInt32(readTableContext.GetRowValue(row3, Constants.PidTagContentCount), 0));

            }
        }

        [TestMethod]
        public void AddRows_Set_String_Values()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var heapOnNode = Mail.Pst.LTPLayer.HeapOnNode.HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
                var tableContext = new TableContextReaderWriter(heapOnNode);

                FolderHierarchyTable.CreateTemplate(tableContext);

                var row1 = tableContext.AddRow(0x00008022);
                var row2 = tableContext.AddRow(0x00008042);
                var row3 = tableContext.AddRow(0x00002223);

                tableContext.SetRowValue(row1, Constants.PidTagDisplayName, Encoding.Unicode.GetBytes("DisplayName1"));
                tableContext.SetRowValue(row2, Constants.PidTagDisplayName, Encoding.Unicode.GetBytes("DisplayName2"));
                tableContext.SetRowValue(row3, Constants.PidTagDisplayName, Encoding.Unicode.GetBytes("DisplayName3"));

                Assert.AreEqual("DisplayName1", Encoding.Unicode.GetString(tableContext.GetRowValue(row1, Constants.PidTagDisplayName)));
                Assert.AreEqual("DisplayName2", Encoding.Unicode.GetString(tableContext.GetRowValue(row2, Constants.PidTagDisplayName)));
                Assert.AreEqual("DisplayName3", Encoding.Unicode.GetString(tableContext.GetRowValue(row3, Constants.PidTagDisplayName)));

                tableContext.Write();

                var readTableContext = new TableContextReaderWriter(file, node);
                stream.Position = node.Block.GetBlockStartPosition();
                readTableContext.Read(file.GetDataBlockStream());
                Assert.AreEqual("DisplayName1", Encoding.Unicode.GetString(readTableContext.GetRowValue(row1, Constants.PidTagDisplayName)));
                Assert.AreEqual("DisplayName2", Encoding.Unicode.GetString(readTableContext.GetRowValue(row2, Constants.PidTagDisplayName)));
                Assert.AreEqual("DisplayName3", Encoding.Unicode.GetString(readTableContext.GetRowValue(row3, Constants.PidTagDisplayName)));
            }
        }

        [TestMethod]
        public void Write_Read()
        {
            using (var fileStream = new MemoryStream())
            {
                var file =  PstFile.CreateBlank(fileStream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var tableContext = new TableContextReaderWriter(file,node);
                FolderHierarchyTable.CreateTemplate(tableContext);

                this.AddSampleRows(tableContext);

                Assert.AreEqual(5, tableContext.Rows[0].RowValues.Count);
                Assert.AreEqual(1, tableContext.Rows[0].HeapOrSubnodeValues.Count);
                Assert.AreEqual(165, tableContext.TableRowMatrix.GetSize());

                tableContext.Write();

                Assert.AreNotEqual(Convert.ToUInt32(0),(uint)tableContext.TCINFO.hidRowIndex);
                var tableContextStorage = (WriteLaterHeapOnNodeTableContextStorage)tableContext.TableContextStorage;
                Assert.AreEqual(3, tableContextStorage.RowIndexBTreeOnHeap.DataEntries.Count);

                var heapOnNode = tableContextStorage.HeapOnNode;

                var tableRowIndexBTHEntriesData =  heapOnNode.GetData(tableContextStorage.RowIndexBTreeOnHeap.BTHHeader.hidRoot);
                fileStream.Position = node.Block.BlockReference.Position;
                var actualTableContext = new TableContextReaderWriter(file,node);
                actualTableContext.Read(file.GetDataBlockStream());

                SampleTCTests.AssertColumns(actualTableContext.TCINFO);

                Assert.AreEqual(
                    0x00008022U,
                    tableContext.TableRowIndex.RowIndexIdMap.Forward[0]);
                Assert.AreEqual(
                    0x00008042U,
                    tableContext.TableRowIndex.RowIndexIdMap.Forward[1]);
                Assert.AreEqual(
                    0x00002223U,
                    tableContext.TableRowIndex.RowIndexIdMap.Forward[2]);

                this.AssertSampleTable(actualTableContext);
            }

        }

        [TestMethod]
        public void Delete_Column_New_File()
        {
            using (var fileStream = new MemoryStream())
            {
                var file =  PstFile.CreateBlank(fileStream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
          
                var tableContext = new TableContextReaderWriter(file,node);

                FolderHierarchyTable.CreateTemplate(tableContext);

                this.AddSampleRows(tableContext);

                tableContext.Write();
                file.Write();

                var fileB = new PstFile(fileStream);
                var nodeB = fileB.NodeDatabase.GetNode(node.NbtEntry);
                var tableContextB = new TableContextReaderWriter(fileB, nodeB);
                tableContextB.Read(file.GetDataBlockStream());
                //readTableContext.TableColumns;
                tableContextB.Write();
                fileB.Write();

                var fileC = new PstFile(fileStream);
                var nodeC = fileC.NodeDatabase.GetNode(node.NbtEntry);
                var tableContextC = new TableContextReaderWriter(fileC, nodeC);
                tableContextC.Read(file.GetDataBlockStream());
                
            }
        }

        [TestMethod]
        public void Delete_Row_New_File()
        {
            using (var stream = new MemoryStream())
            {
                var file =  PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var heapOnNode = Mail.Pst.LTPLayer.HeapOnNode.HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
                var tableContext = new TableContextReaderWriter(file,node);

                FolderHierarchyTable.CreateTemplate(tableContext);

                this.AddSampleRows(tableContext);

                tableContext.Write();
                file.Write();

                var readFile = new PstFile(stream);
                // The node of the file that is being changed, not an entry of the file that wrote it.
                var readNode = readFile.NodeDatabase.GetNode(node.NbtEntry.Nid).Value;
                var readTableContext = new TableContextReaderWriter(readFile, readNode);
                readTableContext.Read(file.GetDataBlockStream());
                readTableContext.DeleteRowById(0x00002223);
                readTableContext.Write();
                readFile.Write();

                var changedFile = new PstFile(stream);
                var changedNode = changedFile.NodeDatabase.GetNode(node.NbtEntry.Nid).Value;
                var changedTableContext = new TableContextReaderWriter(changedFile, changedNode);
                changedTableContext.Read(file.GetDataBlockStream());
                Assert.AreEqual(2,changedTableContext.Rows.Count);
                Assert.AreEqual("Top of Personal Folders", tableContext.GetRowValue(tableContext.Rows[0], Constants.PidTagDisplayName).ToStringAsUnicode());
                Assert.AreEqual("Search Root", tableContext.GetRowValue(tableContext.Rows[1], Constants.PidTagDisplayName).ToStringAsUnicode());
            }
        }

        [TestMethod]
        public void Write_Read_Write_again()
        {
            using (var fileStream = new MemoryStream())
            {
                var file =  PstFile.CreateBlank(fileStream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var tableContext = new TableContextReaderWriter(file,node);

                FolderHierarchyTable.CreateTemplate(tableContext);

                this.AddSampleRows(tableContext);

                tableContext.Write();

                fileStream.Position = node.Block.BlockReference.Position;
                var actualTableContext = new TableContextReaderWriter(file.NodeDatabase, node);
                actualTableContext.Read(file.GetDataBlockStream());

                actualTableContext.Write();
            }

        }

        [TestMethod]
        public void Write_Close_Read_Write_again()
        {
            using (var stream = new MemoryStream())
            {
                PstFile file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var tableContext = new TableContextReaderWriter(file, node);

                FolderHierarchyTable.CreateTemplate(tableContext);

                AddSampleRows(tableContext);

                tableContext.Write();

                file.Write();

                var fileB = new PstFile(stream);

                Node readNode = fileB.NodeDatabase.GetNode(node.NbtEntry);
                var tableContextB = new TableContextReaderWriter(fileB, readNode);
                tableContextB.Read(fileB.GetDataBlockStream());
                AssertSampleTable(tableContextB);
                tableContextB.Write();
                fileB.Write();

                var fileC = new PstFile(stream);

                Node nodeC = fileC.NodeDatabase.GetNode(node.NbtEntry);
                var tableContextC = new TableContextReaderWriter(fileC, nodeC);
                tableContextC.Read(fileC.GetDataBlockStream());
                AssertSampleTable(tableContextC);
            }
        }

        private void AddSampleRows(TableContextReaderWriter tableContext)
        {
            var row1 = tableContext.AddRow(0x00008022);
            var row2 = tableContext.AddRow(0x00008042);
            var row3 = tableContext.AddRow(0x00002223);

            var folderHierarchyRow1 = new FolderHierarchyTableContextRow(tableContext, row1);
            var folderHierarchyRow2 = new FolderHierarchyTableContextRow(tableContext, row2);
            var folderHierarchyRow3 = new FolderHierarchyTableContextRow(tableContext, row3);

            folderHierarchyRow1.ReplChangenum = 0;
            folderHierarchyRow1.DisplayName = "Top of Personal Folders";
            folderHierarchyRow1.ContentCount = 0;
            folderHierarchyRow1.ContentUnreadCount = 0;
            folderHierarchyRow1.Subfolders = true;

            folderHierarchyRow2.ReplChangenum = 0;
            folderHierarchyRow2.DisplayName = "Search Root";
            folderHierarchyRow2.ContentCount = 0;
            folderHierarchyRow2.ContentUnreadCount = 0;
            folderHierarchyRow2.Subfolders = false;

            folderHierarchyRow3.ReplChangenum = 0;
            folderHierarchyRow3.DisplayName = "SPAM Search Folder 2";
            folderHierarchyRow3.ContentCount = 0;
            folderHierarchyRow3.ContentUnreadCount = 0;
            folderHierarchyRow3.Subfolders = false;
        }

        private void AssertSampleTable(TableContextReaderWriter tableContext)
        {
            Assert.AreEqual(0, BitConverter.ToInt32(tableContext.Rows[0].RowValues[Constants.PidTagContentCount], 0));
            Assert.AreEqual(0, BitConverter.ToInt32(tableContext.Rows[1].RowValues[Constants.PidTagContentCount], 0));
            //Assert.AreEqual(0, BitConverter.ToInt32(tableContext.Rows[2].RowValues[Constants.PidTagContentCount], 0));

            Assert.AreEqual(0, BitConverter.ToInt32(tableContext.Rows[0].RowValues[Constants.PidTagContentUnreadCount], 0));
            Assert.AreEqual(0, BitConverter.ToInt32(tableContext.Rows[1].RowValues[Constants.PidTagContentUnreadCount], 0));
            Assert.AreEqual(0, BitConverter.ToInt32(tableContext.Rows[2].RowValues[Constants.PidTagContentUnreadCount], 0));

            Assert.AreEqual(1, tableContext.Rows[0].RowValues[Constants.PidTagSubfolders][0]);
            Assert.AreEqual(0, tableContext.Rows[1].RowValues[Constants.PidTagSubfolders][0]);
            Assert.AreEqual(0, tableContext.Rows[2].RowValues[Constants.PidTagSubfolders][0]);

            Assert.AreEqual("Top of Personal Folders", tableContext.GetRowValue(tableContext.Rows[0], Constants.PidTagDisplayName).ToStringAsUnicode());
            Assert.AreEqual("Search Root", tableContext.GetRowValue(tableContext.Rows[1], Constants.PidTagDisplayName).ToStringAsUnicode());
            Assert.AreEqual("SPAM Search Folder 2", tableContext.GetRowValue(tableContext.Rows[2], Constants.PidTagDisplayName).ToStringAsUnicode());
        }
    }
}
