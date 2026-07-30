using System;
using System.IO;
using System.Text;
using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.PhysicalLayout;
using DRIT.Mail.Pst.Shared;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer.HeapOnNode
{
    [TestClass]
    public class HeapOnNodeTests
    {
        [TestMethod]
        public void Construct()
        {
            using (var stream = new MemoryStream())
            {
                PstFile file = PstFile.CreateBlank(stream);
                var heapOnNode = new HeapOnNodeReaderWriter(file.NodeDatabase,
                    file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL));
            }
        }

        [TestMethod]
        public void Allocate()
        {
            using (var stream = new MemoryStream())
            {
                PstFile file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                var heapOnNode = new HeapOnNodeReaderWriter(file.NodeDatabase, node);

                HeapID heapID1 = heapOnNode.Allocate(64);
                HeapID heapID2 = heapOnNode.Allocate(128);
                HeapID heapID3 = heapOnNode.Allocate(256);


                Assert.AreEqual("0x20", heapID1.ToString());
                Assert.AreEqual("0x40", heapID2.ToString());
                Assert.AreEqual("0x60", heapID3.ToString());

                Range<long> range1 = heapOnNode.GetRange(heapID1);
                Range<long> range2 = heapOnNode.GetRange(heapID2);
                Range<long> range3 = heapOnNode.GetRange(heapID3);

                Assert.AreEqual(64, range1.Maximum - range1.Minimum);
                Assert.AreEqual(128, range2.Maximum - range2.Minimum);
                Assert.AreEqual(256, range3.Maximum - range3.Minimum);
            }
        }

        [TestMethod]
        public void Allocate_FreeAllocation()
        {
            using (var stream = new MemoryStream())
            {
                PstFile file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                var heapOnNode = new HeapOnNodeReaderWriter(file.NodeDatabase, node);

                HeapID heapID1 = heapOnNode.Allocate(64);
                HeapID heapID2 = heapOnNode.Allocate(128);
                heapOnNode.Allocate(256);

                heapOnNode.FreeAllocation(heapID2);

                Assert.AreEqual(2, heapOnNode.HeapOnNodeBlocks[0].PageMap.cAlloc);
                Assert.AreEqual(1, heapOnNode.HeapOnNodeBlocks[0].PageMap.cFree);
                Assert.AreEqual(3, heapOnNode.HeapOnNodeBlocks[0].PageMap.rgibAlloc.Length);
                Range<long> range1 = heapOnNode.GetRange(heapID1);
                Range<long> range2 = heapOnNode.GetRange(heapID2);


                Assert.AreEqual(64, range1.Maximum - range1.Minimum);
                Assert.AreEqual(256, range2.Maximum - range2.Minimum);
            }
        }

        [TestMethod]
        public void Write_Read_Data()
        {
            using (var stream = new MemoryStream())
            {
                PstFile file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                var heapOnNode = new HeapOnNodeReaderWriter(file.NodeDatabase, node);

                HeapID heapID1 = heapOnNode.WriteData(BitConverter.GetBytes(int.MaxValue));
                HeapID heapID2 = heapOnNode.WriteData(Encoding.Unicode.GetBytes("TestString"));

                Assert.AreEqual(int.MaxValue, BitConverter.ToInt32(heapOnNode.GetData(heapID1), 0));
                Assert.AreEqual("TestString", Encoding.Unicode.GetString(heapOnNode.GetData(heapID2)));
            }
        }

        [TestMethod]
        public void Write_Read()
        {
            using (var stream = new MemoryStream())
            {
                PstFile file = PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                //using (var nodeStream = new MemoryStream())
                //{
                var heapOnNode = new HeapOnNodeReaderWriter(file.NodeDatabase, node);

                
                HeapID heapID1 = heapOnNode.WriteData(BitConverter.GetBytes(int.MaxValue));
                HeapID heapID2 = heapOnNode.WriteData(Encoding.Unicode.GetBytes("TestString"));

                //TODO Should be able to set header earlier on
                heapOnNode.HeapOnNodeHeader.bClientSig = HeapClientSignature.TableContext;
                heapOnNode.Write();

                stream.Position = 0;

                var actualHeapOnNode = new HeapOnNodeReaderWriter(file.NodeDatabase, node);
                actualHeapOnNode.Read(file.GetDataBlockStream());

                Assert.AreEqual(heapOnNode.HeapOnNodeHeader.bSig, actualHeapOnNode.HeapOnNodeHeader.bSig);
                Assert.AreEqual(heapOnNode.HeapOnNodeHeader.bClientSig, actualHeapOnNode.HeapOnNodeHeader.bClientSig);
                Assert.AreEqual(heapOnNode.HeapOnNodeHeader.ibHnpm, actualHeapOnNode.HeapOnNodeHeader.ibHnpm);
                Assert.AreEqual(heapOnNode.HeapOnNodeHeader.hidUserRoot, actualHeapOnNode.HeapOnNodeHeader.hidUserRoot);
                Assert.AreEqual(heapOnNode.HeapOnNodeHeader.rgbFillLevel, actualHeapOnNode.HeapOnNodeHeader.rgbFillLevel);

                HeapOnNodeBlock expectedBlock = heapOnNode.HeapOnNodeBlocks[0];
                HeapOnNodeBlock actualBlock = actualHeapOnNode.HeapOnNodeBlocks[0];
                Assert.AreEqual(expectedBlock.PageMap.cAlloc, actualBlock.PageMap.cAlloc);
                Assert.AreEqual(expectedBlock.PageMap.cFree, actualBlock.PageMap.cFree);
                CollectionAssert.AreEqual(expectedBlock.PageMap.rgibAlloc,
                    actualBlock.PageMap.rgibAlloc);

                Assert.AreEqual(int.MaxValue, BitConverter.ToInt32(heapOnNode.GetData(heapID1), 0));
                Assert.AreEqual("TestString", Encoding.Unicode.GetString(heapOnNode.GetData(heapID2)));

                //Assert.AreEqual(int.MaxValue, BitConverter.ToInt32(actualHeapOnNode.GetData(heapID1), 0));
                //Assert.AreEqual("TestString", Encoding.Unicode.GetString(actualHeapOnNode.GetData(heapID2)));
            }

            //}
        }
    }
}
