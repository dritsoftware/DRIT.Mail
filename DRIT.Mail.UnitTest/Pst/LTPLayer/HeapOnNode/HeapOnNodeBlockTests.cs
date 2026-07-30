using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer.HeapOnNode
{
    using System.IO;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class HeapOnNodeBlockTests
    {
        private HeapOnNodeValidator _validator;

        private NdbConfiguration _ndbConfiguration;

        [TestInitialize]
        public void TestInitialize()
        {
            this._validator = new HeapOnNodeValidator();
            this._ndbConfiguration = NdbConfiguration.CreateUnicodeNdbConfiguration();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     Should set the HeapFillLevel to Empty for the first 8 blocks.
        /// </remarks>
        [TestMethod]
        public void Create()
        {
            var block = HeapOnNodeBlock.CreatePropertyContextHeapOnNodeBlock(0,this._validator,this._ndbConfiguration);

            for (int i = 0; i < 8; i++)
            {
                Assert.AreEqual(HeapFillLevel.HeapFillEmpty, block.HeapOnNodeHeader.GetHeapFillLevel(i));
            }
        }

        [TestMethod]
        public void Create_Allocate_Write()
        {
            var block = HeapOnNodeBlock.CreatePropertyContextHeapOnNodeBlock(0,this._validator,this._ndbConfiguration);

            var heapId = new HeapID(0,0);
            block.Allocate(heapId,8);

            HeapOnNodeBlock actual;
            using (var stream = new MemoryStream())
            {
                actual = new HeapOnNodeBlock(stream,HeapOnNodeDataBlockType.Header,0,this._validator,this._ndbConfiguration);
                block.WriteHeaderAndPageMap(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read();
            }

            Assert.AreEqual(20U, actual.HeapOnNodeHeader.ibHnpm);
            Assert.AreEqual(1, actual.PageMap.cAlloc);
            Assert.AreEqual(12, actual.PageMap.rgibAlloc[0]);
            Assert.AreEqual(20, actual.PageMap.rgibAlloc[1]);


        }
    }
}
