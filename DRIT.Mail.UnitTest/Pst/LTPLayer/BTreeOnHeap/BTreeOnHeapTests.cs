using System;
using System.IO;
using DRIT.Mail.Pst.LTPLayer.BTreeOnHeap;
using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.PhysicalLayout;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer.BTreeOnHeap
{
    [TestClass]
    public class BTreeOnHeapTests
    {
        [TestMethod]
        public void Create_2_6()
        {
            using (var stream = new MemoryStream())
            {
                PstFile file = PstFile.CreateBlank(stream);


                Mail.Pst.LTPLayer.BTreeOnHeap.BTreeOnHeapReaderWriter bth = Mail.Pst.LTPLayer.BTreeOnHeap.BTreeOnHeapReaderWriter.Create(file.NodeDatabase,
                    file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL), 2, 8);

                Assert.AreEqual(HeapClientSignature.BTreeOnHeap, (HeapClientSignature) bth.BTHHeader.bType);
                Assert.AreEqual(2, bth.BTHHeader.cbKey);
                Assert.AreEqual(8, bth.BTHHeader.cbEnt);
                Assert.AreEqual(0, bth.BTHHeader.bIdxLevels);
                Assert.AreEqual(0U, bth.BTHHeader.hidRoot.Value);
            }
        }

        [TestMethod]
        public void AddEntry_Write_Read()
        {
            using (var stream = new MemoryStream())
            {
                PstFile file = PstFile.CreateBlank(stream);

                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                Mail.Pst.LTPLayer.BTreeOnHeap.BTreeOnHeapReaderWriter bth = Mail.Pst.LTPLayer.BTreeOnHeap.BTreeOnHeapReaderWriter.Create(file.NodeDatabase, node, 2, 8);

                bth.AddEntry(BitConverter.GetBytes((short) 1), BitConverter.GetBytes((long) 10));
                bth.AddEntry(BitConverter.GetBytes((short) 2), BitConverter.GetBytes((long) 11));

                bth.Write();

                Assert.AreEqual("0x40", bth.BTHHeader.hidRoot.ToString());

                stream.Position = Convert.ToInt64(node.Block.BlockReference.Position);

                var actualHeapOnNode = new HeapOnNodeReaderWriter(file.NodeDatabase, node);
                actualHeapOnNode.Read(file.GetDataBlockStream());

                Assert.AreEqual(bth.HeapOnNode.HeapOnNodeHeader.bSig, actualHeapOnNode.HeapOnNodeHeader.bSig);
                Assert.AreEqual(
                    bth.HeapOnNode.HeapOnNodeHeader.bClientSig,
                    actualHeapOnNode.HeapOnNodeHeader.bClientSig);
                Assert.AreEqual(bth.HeapOnNode.HeapOnNodeHeader.ibHnpm, actualHeapOnNode.HeapOnNodeHeader.ibHnpm);
                Assert.AreEqual(
                    bth.HeapOnNode.HeapOnNodeHeader.hidUserRoot,
                    actualHeapOnNode.HeapOnNodeHeader.hidUserRoot);
                Assert.AreEqual(
                    bth.HeapOnNode.HeapOnNodeHeader.rgbFillLevel,
                    actualHeapOnNode.HeapOnNodeHeader.rgbFillLevel);

                Assert.AreEqual(12, actualHeapOnNode.HeapOnNodeBlocks[0].PageMap.rgibAlloc[0]);
                Assert.AreEqual(20, actualHeapOnNode.HeapOnNodeBlocks[0].PageMap.rgibAlloc[1]);
                Assert.AreEqual(40, actualHeapOnNode.HeapOnNodeBlocks[0].PageMap.rgibAlloc[2]);
                var actualBth = new BTreeOnHeapReaderWriter(actualHeapOnNode);
                actualBth.Read();

                Assert.AreEqual(2, actualBth.DataEntries.Count);
            }
        }

        [TestMethod]
        public void Write_1_Level_Index()
        {
            using (var stream = new MemoryStream())
            {
                PstFile file = PstFile.CreateBlank(stream);

                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                Mail.Pst.LTPLayer.BTreeOnHeap.BTreeOnHeapReaderWriter bth = Mail.Pst.LTPLayer.BTreeOnHeap.BTreeOnHeapReaderWriter.Create(file.NodeDatabase, node, 2, 8);

                this.AddTestEntries_2_8(bth,400);

                bth.Write();
            }
        }

        private void AddTestEntries_2_8(Mail.Pst.LTPLayer.BTreeOnHeap.BTreeOnHeapReaderWriter bth, int count)
        {
            for (int i = 0; i < count; i++)
            {
                bth.AddEntry(BitConverter.GetBytes((short)i), BitConverter.GetBytes((long)i));
            }
        }
    }
}
