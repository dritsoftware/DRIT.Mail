namespace DRIT.Mail.Mapi.UnitTest.Structures.OXOCAL
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi.Structures.OXOCAL;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class GlobalObjectIdTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var expectedGlobalObjectId = CreateSampleGlobalObjectId();
            var actualGlobalObjectId = new GlobalObjectId();
            

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                expectedGlobalObjectId.Write(writer);
                actualGlobalObjectId.Read(stream.ToArray());
            }

            Assert.AreEqual(expectedGlobalObjectId.ByteArrayID,actualGlobalObjectId.ByteArrayID);
            Assert.AreEqual(expectedGlobalObjectId.YH, actualGlobalObjectId.YH);
            Assert.AreEqual(expectedGlobalObjectId.YL, actualGlobalObjectId.YL);
            Assert.AreEqual(expectedGlobalObjectId.M, actualGlobalObjectId.M);
            Assert.AreEqual(expectedGlobalObjectId.D, actualGlobalObjectId.D);
            Assert.AreEqual(expectedGlobalObjectId.CreationTime, actualGlobalObjectId.CreationTime);
            Assert.AreEqual(expectedGlobalObjectId.X, actualGlobalObjectId.X);
            Assert.AreEqual(expectedGlobalObjectId.Size, actualGlobalObjectId.Size);
        }

        internal static GlobalObjectId CreateSampleGlobalObjectId()
        {
            var expectedGlobalObjectId = new GlobalObjectId();
            expectedGlobalObjectId.ByteArrayID = Guid.NewGuid();
            expectedGlobalObjectId.YH = 1;
            expectedGlobalObjectId.YL = 2;
            expectedGlobalObjectId.M = 3;
            expectedGlobalObjectId.D = 4;
            expectedGlobalObjectId.CreationTime = new DateTime(2010, 2, 3);
            expectedGlobalObjectId.X = 0;
            expectedGlobalObjectId.Size = 8;
            expectedGlobalObjectId.Data = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };

            return expectedGlobalObjectId;
        }
    }
}
