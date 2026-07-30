namespace DRIT.Mail.Pst.UnitTest.LTPLayer.PropertyContext
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SingleBlockPropertyContextTests
    {
        //[TestMethod]
        //public void Sample_Read()
        //{
        //    var testFileLines =
        //        ResourceHelper.ReadStringLines("DRIT.Mail.Pst.UnitTest.TestFiles.SampleHeapOnNode.txt", Assembly.GetExecutingAssembly()).ToList();
        //    var bytes = new HexTextDisplayByteArrayReader(testFileLines).ReadBytes();
        //    using (var stream = new MemoryStream(bytes))
        //    {
        //        var heapOnNode = new SingleBlockHeapOnNode(NdbConfiguration.CreateUnicodeNdbConfiguration());
        //        heapOnNode.Read(stream);
        //        var propertyContextStorage = new SingleBlockPropertyContextStorage(heapOnNode);
        //        var propertyContext = new SingleBlockPropertyContext(heapOnNode);
        //        propertyContext.Read();
        //        this.AssertSample(propertyContext);
        //    }
        //}

        //private void AssertSample(SingleBlockPropertyContext propertyContext)
        //{
        //    Assert.AreEqual((byte)HeapClientSignature.BTreeOnHeap,propertyContext.BtreeOnHeap.BTHHeader.bType);
        //    Assert.AreEqual(2, propertyContext.BtreeOnHeap.BTHHeader.cbKey);
        //    Assert.AreEqual(6, propertyContext.BtreeOnHeap.BTHHeader.cbEnt);
        //    Assert.AreEqual((UInt32)0x40, propertyContext.BtreeOnHeap.BTHHeader.hidRoot.Value);
        //    Assert.AreEqual(0, propertyContext.BtreeOnHeap.BTHHeader.bIdxLevels);


        //    //Assert.AreEqual("UNICODE1", propertyContext.GetString(Constants.PidTagDisplayName));
        //}

        [TestMethod]
        public void Sample_Write_Read()
        {
        }

    }
}
