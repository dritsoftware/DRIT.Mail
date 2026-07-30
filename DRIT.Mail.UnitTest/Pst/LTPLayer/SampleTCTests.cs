using System.Reflection;
using DRIT.Mail.Pst.NDBLayer;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer
{
    using System;
    using System.Linq;
    using System.IO;
    using DRIT.Mail.Mapi.Property;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Pst.Shared.Bytes;
    using DRIT.Mail.Pst.Shared.Extensions;
    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Pst.Shared.Reflection;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;

    [TestClass]
    public class SampleTCTests
    {
        [TestMethod]
        public void Test()
        {
            long blockStartPosition = 0;
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Pst.UnitTest.TestFiles.SampleTC.txt", Assembly.GetExecutingAssembly()).ToList();
            var bytes = new HexTextDisplayByteArrayReader(testFileLines).ReadBytes();
            using (var stream = new MemoryStream(bytes))
            {
                var heapOnNode = new SingleBlockHeapOnNode(NdbConfiguration.CreateUnicodeNdbConfiguration());
                var tableContext = new SingleBlockUnicodeTableContext(heapOnNode);
                tableContext.Read(stream);

                Assert.AreEqual(0xEC, heapOnNode.HeapOnNodeHeader.bSig);
                Assert.AreEqual(HeapClientSignature.TableContext, heapOnNode.HeapOnNodeHeader.bClientSig);
                Assert.AreEqual((System.UInt32)0x00000040, heapOnNode.HeapOnNodeHeader.hidUserRoot.Value);
                Assert.AreEqual(444, heapOnNode.HeapOnNodeHeader.ibHnpm);

                Assert.AreEqual(7, heapOnNode.HeapOnNodeBlocks[0].PageMap.cAlloc);
                Assert.AreEqual(0, heapOnNode.HeapOnNodeBlocks[0].PageMap.cFree);

                Assert.AreEqual(0x7C, tableContext.TCINFO.bType);
                Assert.AreEqual(0x0D, tableContext.TCINFO.cCols);
                Assert.AreEqual((HeapID)0, tableContext.TCINFO.hidIndex);
                Assert.AreEqual((HeapID)32, tableContext.TCINFO.hidRowIndex);
                Assert.AreEqual((HeapNodeID)128, tableContext.TCINFO.hnidRows);

                Assert.AreEqual(52, tableContext.TCINFO.rgib[0]);
                Assert.AreEqual(52, tableContext.TCINFO.rgib[1]);
                Assert.AreEqual(53, tableContext.TCINFO.rgib[2]);
                Assert.AreEqual(55, tableContext.TCINFO.rgib[3]);

                AssertColumns(tableContext.TCINFO);

                Assert.AreEqual(0x00008022U, tableContext.TableRowIndex.RowIndexIdMap.Forward[0]);
                Assert.AreEqual(0x00008042U, tableContext.TableRowIndex.RowIndexIdMap.Forward[1]);
                Assert.AreEqual(0x00002223U, tableContext.TableRowIndex.RowIndexIdMap.Forward[2]);

                Assert.IsTrue(tableContext.Rows[0].GetCellExists(Constants.PidTagContentCount));
                Assert.IsTrue(tableContext.Rows[0].GetCellExists(Constants.PidTagDisplayName));
                Assert.IsFalse(tableContext.Rows[0].GetCellExists(Constants.PidTagContainerClass));

                Assert.AreEqual("11111100 00000000", new BitInfoList(tableContext.Rows[0].rgbCEB).ToString());
                Assert.AreEqual(0, BitConverter.ToInt32(tableContext.Rows[0].RowValues[Constants.PidTagContentCount], 0));
                Assert.AreEqual(0, BitConverter.ToInt32(tableContext.Rows[1].RowValues[Constants.PidTagContentCount], 0));
                Assert.AreEqual(0, BitConverter.ToInt32(tableContext.Rows[2].RowValues[Constants.PidTagContentCount], 0));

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

        /// <summary>
        ///     The order of columns should not matter. PST does not store columns in iBit ascending order.
        /// </summary>
        /// <param name="tcInfo"></param>
        internal static void AssertColumns(TCINFO tcInfo)
        {
            //PidTagReplItemid
            Assert.AreEqual(PropertyType.PtypBinary, tcInfo.rgTCOLDESC[Constants.PidTagReplItemid].PropertyType);
            Assert.AreEqual(20, tcInfo.rgTCOLDESC[Constants.PidTagReplItemid].ibData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[Constants.PidTagReplItemid].cbData);
            Assert.AreEqual(6, tcInfo.rgTCOLDESC[Constants.PidTagReplItemid].iBit);

            //PidTagReplChangenum
            Assert.AreEqual(PropertyType.PtypInteger64, tcInfo.rgTCOLDESC[Constants.PidTagReplChangenum].PropertyType);
            Assert.AreEqual(24, tcInfo.rgTCOLDESC[Constants.PidTagReplChangenum].ibData);
            Assert.AreEqual(8, tcInfo.rgTCOLDESC[Constants.PidTagReplChangenum].cbData);
            Assert.AreEqual(7, tcInfo.rgTCOLDESC[Constants.PidTagReplChangenum].iBit);

            //PidTagReplVersionHistory
            Assert.AreEqual(PropertyType.PtypBinary, tcInfo.rgTCOLDESC[Constants.PidTagReplVersionHistory].PropertyType);
            Assert.AreEqual(32, tcInfo.rgTCOLDESC[Constants.PidTagReplVersionHistory].ibData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[Constants.PidTagReplVersionHistory].cbData);
            Assert.AreEqual(8, tcInfo.rgTCOLDESC[Constants.PidTagReplVersionHistory].iBit);

            //PidTagReplFlags
            Assert.AreEqual(PropertyType.PtypInteger32, tcInfo.rgTCOLDESC[Constants.PidTagReplFlags].PropertyType);
            Assert.AreEqual(36, tcInfo.rgTCOLDESC[Constants.PidTagReplFlags].ibData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[Constants.PidTagReplFlags].cbData);
            Assert.AreEqual(9, tcInfo.rgTCOLDESC[Constants.PidTagReplFlags].iBit);

            //PidTagDisplayName
            Assert.AreEqual(PropertyType.PtypString, tcInfo.rgTCOLDESC[Constants.PidTagDisplayName].PropertyType);
            Assert.AreEqual(8, tcInfo.rgTCOLDESC[Constants.PidTagDisplayName].ibData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[Constants.PidTagDisplayName].cbData);
            Assert.AreEqual(2, tcInfo.rgTCOLDESC[Constants.PidTagDisplayName].iBit);

            //PidTagContentCount
            Assert.AreEqual(PropertyType.PtypInteger32, tcInfo.rgTCOLDESC[Constants.PidTagContentCount].PropertyType);
            Assert.AreEqual(12, tcInfo.rgTCOLDESC[Constants.PidTagContentCount].ibData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[Constants.PidTagContentCount].cbData);
            Assert.AreEqual(3, tcInfo.rgTCOLDESC[Constants.PidTagContentCount].iBit);

            //PidTagContentUnreadCount
            Assert.AreEqual(PropertyType.PtypInteger32, tcInfo.rgTCOLDESC[Constants.PidTagContentUnreadCount].PropertyType);
            Assert.AreEqual(16, tcInfo.rgTCOLDESC[Constants.PidTagContentUnreadCount].ibData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[Constants.PidTagContentUnreadCount].cbData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[Constants.PidTagContentUnreadCount].iBit);

            //PidTagSubfolders
            Assert.AreEqual(PropertyType.PtypBoolean, tcInfo.rgTCOLDESC[Constants.PidTagSubfolders].PropertyType);
            Assert.AreEqual(52, tcInfo.rgTCOLDESC[Constants.PidTagSubfolders].ibData);
            Assert.AreEqual(1, tcInfo.rgTCOLDESC[Constants.PidTagSubfolders].cbData);
            Assert.AreEqual(5, tcInfo.rgTCOLDESC[Constants.PidTagSubfolders].iBit);

            //PidTagContainerClass
            Assert.AreEqual(PropertyType.PtypString, tcInfo.rgTCOLDESC[Constants.PidTagContainerClass].PropertyType);
            Assert.AreEqual(40, tcInfo.rgTCOLDESC[Constants.PidTagContainerClass].ibData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[Constants.PidTagContainerClass].cbData);
            Assert.AreEqual(10, tcInfo.rgTCOLDESC[Constants.PidTagContainerClass].iBit);

            //PidTagPstHiddenCount
            Assert.AreEqual(PropertyType.PtypInteger32, tcInfo.rgTCOLDESC[(ushort)PstPropertyTag.PidTagPstHiddenCount].PropertyType);
            Assert.AreEqual(44, tcInfo.rgTCOLDESC[(ushort)PstPropertyTag.PidTagPstHiddenCount].ibData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[(ushort)PstPropertyTag.PidTagPstHiddenCount].cbData);
            Assert.AreEqual(11, tcInfo.rgTCOLDESC[(ushort)PstPropertyTag.PidTagPstHiddenCount].iBit);

            //PidTagPstHiddenUnread
            Assert.AreEqual(PropertyType.PtypInteger32, tcInfo.rgTCOLDESC[(ushort)PstPropertyTag.PidTagPstHiddenUnread].PropertyType);
            Assert.AreEqual(48, tcInfo.rgTCOLDESC[(ushort)PstPropertyTag.PidTagPstHiddenUnread].ibData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[(ushort)PstPropertyTag.PidTagPstHiddenUnread].cbData);
            Assert.AreEqual(12, tcInfo.rgTCOLDESC[(ushort)PstPropertyTag.PidTagPstHiddenUnread].iBit);

            //PidTagLtpRowId
            Assert.AreEqual(PropertyType.PtypInteger32, tcInfo.rgTCOLDESC[Constants.PidTagLtpRowId].PropertyType);
            Assert.AreEqual(0, tcInfo.rgTCOLDESC[Constants.PidTagLtpRowId].ibData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[Constants.PidTagLtpRowId].cbData);
            Assert.AreEqual(0, tcInfo.rgTCOLDESC[Constants.PidTagLtpRowId].iBit);

            //PidTagLtpRowVer
            Assert.AreEqual(PropertyType.PtypInteger32, tcInfo.rgTCOLDESC[Constants.PidTagLtpRowVer].PropertyType);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[Constants.PidTagLtpRowVer].ibData);
            Assert.AreEqual(4, tcInfo.rgTCOLDESC[Constants.PidTagLtpRowVer].cbData);
            Assert.AreEqual(1, tcInfo.rgTCOLDESC[Constants.PidTagLtpRowVer].iBit);
        }
    }
}
