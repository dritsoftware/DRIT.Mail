using System.Reflection;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer.HeapOnNode
{
    using System.IO;
    using System.Linq;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Pst.Shared.Reflection;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SingleBlockHeapOnNodeTests
    {
        [TestMethod]
        public void Sample_Read()
        {
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Pst.UnitTest.TestFiles.SampleHeapOnNode.txt", Assembly.GetExecutingAssembly()).ToList();
            var bytes = new HexTextDisplayByteArrayReader(testFileLines).ReadBytes();
            using (var stream = new MemoryStream(bytes))
            {
                var heapOnNode = new SingleBlockHeapOnNode(NdbConfiguration.CreateUnicodeNdbConfiguration());
                heapOnNode.Read(stream);
                this.AssertSample(stream, heapOnNode);
            }
        }

        private void AssertSample(Stream stream, SingleBlockHeapOnNode heapOnNode)
        {
            Assert.AreEqual(0xEC, heapOnNode.HeapOnNodeHeader.bSig);
            Assert.AreEqual(HeapClientSignature.PropertyContext, heapOnNode.HeapOnNodeHeader.bClientSig);
            Assert.AreEqual(32U, heapOnNode.HeapOnNodeHeader.hidUserRoot.Value);
            Assert.AreEqual(1U, heapOnNode.HeapOnNodeHeader.hidUserRoot.Index);
            Assert.AreEqual(0x00EC, heapOnNode.HeapOnNodeHeader.ibHnpm);
            Assert.AreEqual(HeapFillLevel.HeapFillEmpty, heapOnNode.HeapOnNodeHeader.GetHeapFillLevel(0));

            Assert.AreEqual(8, heapOnNode.HeapOnNodeBlocks[0].PageMap.cAlloc);
            Assert.AreEqual(0, heapOnNode.HeapOnNodeBlocks[0].PageMap.cFree);

            Assert.AreEqual(258, heapOnNode.HeapOnNodeBlocks[0].Size);

            CollectionAssert.AreEqual(new ushort[] { 12, 20, 108, 124, 140, 164, 188, 212, 236 }, heapOnNode.HeapOnNodeBlocks[0].PageMap.rgibAlloc);
        }

        [TestMethod]
        public void Sample_Write_Read()
        {
            using (var stream = new MemoryStream())
            {
                var heapOnNode = new SingleBlockHeapOnNode(NdbConfiguration.CreateUnicodeNdbConfiguration());
                HeapOnNodeBlock block = HeapOnNodeBlock.CreatePropertyContextHeapOnNodeBlock(0,heapOnNode.Validator, NdbConfiguration.CreateUnicodeNdbConfiguration());

                var heapId = new HeapID(0,0);

                block.Allocate(heapId, 20 - 12);
                block.Allocate(heapId, 108 - 20);
                block.Allocate(heapId, 124 - 108);
                block.Allocate(heapId, 140 - 124);
                block.Allocate(heapId, 164 - 140);
                block.Allocate(heapId, 188 - 164);
                block.Allocate(heapId, 212 - 188);
                block.Allocate(heapId, 236 - 212);

                heapOnNode.HeapOnNodeBlocks.Add(block);
                var actual = new SingleBlockHeapOnNode(NdbConfiguration.CreateUnicodeNdbConfiguration());

                heapOnNode.Write(stream);
                stream.Position = 0;
                actual.Read(stream);
                    
                this.AssertSample(stream,actual);
            }
        }
    }
}
