namespace DRIT.Mail.Pst.UnitTest.MessagingLayer
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.MessagingLayer;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AbstractPropertyContextMapiPropertyReaderWriterTests
    {
        [TestMethod]
        public void Set_Get_MultiValuedVariableSizeBaseTypeProperties()
        {
            var values = new List<byte[]>();

            values.Add(new byte[] { 1, 2, 3, 4, 5 });
            values.Add(new byte[] { 11, 12, 13, 14 });
            values.Add(new byte[] { 21, 22, 23 });

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                AbstractMapiPropertyReaderWriter.SetMultiValuedVariableSizeBaseTypeProperties(values,writer);

                stream.Position = 0;

                var reader = new BinaryReader(stream);

                var actualValues = AbstractPropertyContextMapiPropertyReaderWriter.GetMultiValuedVariableSizeBaseTypePropertiesItems(
                    reader).ToList();

                Assert.AreEqual(values.Count, actualValues.Count);
                CollectionAssert.AreEquivalent(values[0], actualValues[0]);
                CollectionAssert.AreEquivalent(values[1], actualValues[1]);
                CollectionAssert.AreEquivalent(values[2], actualValues[2]);
            }
        }
    }
}
