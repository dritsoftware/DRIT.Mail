namespace DRIT.Mail.Rfc.Crypto.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PemEncodingTests
    {
        [TestMethod]
        public void Write_SimpleBlock()
        {
            byte[] data = { 0x01, 0x02, 0x03, 0x04 };
            string pem = PemEncoding.Write("TEST", data);

            Assert.IsTrue(pem.Contains("-----BEGIN TEST-----"));
            Assert.IsTrue(pem.Contains("-----END TEST-----"));
        }

        [TestMethod]
        public void Write_Base64WrappedAt64()
        {
            byte[] data = new byte[100];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = (byte)i;
            }

            string pem = PemEncoding.Write("TEST", data);
            string[] lines = pem.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                if (line.StartsWith("-----"))
                {
                    continue;
                }

                Assert.IsTrue(line.Length <= 64, $"Line too long: {line.Length}");
            }
        }

        [TestMethod]
        public void ReadFirst_SimpleBlock()
        {
            byte[] data = { 0x01, 0x02, 0x03, 0x04 };
            string pem = PemEncoding.Write("TEST", data);

            PemBlock? block = PemEncoding.ReadFirst(pem);
            Assert.IsNotNull(block);
            Assert.AreEqual("TEST", block!.Label);
            CollectionAssert.AreEqual(data, block.DerData);
        }

        [TestMethod]
        public void ReadFirst_ReturnsNullForNoBlock()
        {
            PemBlock? block = PemEncoding.ReadFirst("no pem here");
            Assert.IsNull(block);
        }

        [TestMethod]
        public void ReadAll_MultipleBlocks()
        {
            byte[] data1 = { 0x01, 0x02 };
            byte[] data2 = { 0x03, 0x04 };

            string pem = PemEncoding.Write("FIRST", data1) + PemEncoding.Write("SECOND", data2);

            var blocks = PemEncoding.ReadAll(pem);
            Assert.AreEqual(2, blocks.Count);
            Assert.AreEqual("FIRST", blocks[0].Label);
            CollectionAssert.AreEqual(data1, blocks[0].DerData);
            Assert.AreEqual("SECOND", blocks[1].Label);
            CollectionAssert.AreEqual(data2, blocks[1].DerData);
        }

        [TestMethod]
        public void RoundTrip_LargeData()
        {
            byte[] data = new byte[500];
            new Random(42).NextBytes(data);

            string pem = PemEncoding.Write("CERTIFICATE", data);
            PemBlock? block = PemEncoding.ReadFirst(pem);

            Assert.IsNotNull(block);
            Assert.AreEqual("CERTIFICATE", block!.Label);
            CollectionAssert.AreEqual(data, block.DerData);
        }

        [TestMethod]
        public void Read_TolerantOfLeadingText()
        {
            byte[] data = { 0x01, 0x02, 0x03 };
            string pem = "Some leading text\n" + PemEncoding.Write("TEST", data);

            PemBlock? block = PemEncoding.ReadFirst(pem);
            Assert.IsNotNull(block);
            CollectionAssert.AreEqual(data, block!.DerData);
        }

        [TestMethod]
        public void Read_TolerantOfWhitespaceInBase64()
        {
            byte[] data = { 0x01, 0x02, 0x03, 0x04, 0x05 };
            string base64 = Convert.ToBase64String(data);
            string pem = "-----BEGIN TEST-----\n" +
                base64.Substring(0, 3) + "\r\n" +
                base64.Substring(3) + "\n" +
                "-----END TEST-----\n";

            PemBlock? block = PemEncoding.ReadFirst(pem);
            Assert.IsNotNull(block);
            CollectionAssert.AreEqual(data, block!.DerData);
        }

        [TestMethod]
        public void Read_RsaPrivateKeyLabel()
        {
            byte[] data = { 0x30, 0x02, 0x02, 0x00 };
            string pem = PemEncoding.Write("RSA PRIVATE KEY", data);

            PemBlock? block = PemEncoding.ReadFirst(pem);
            Assert.IsNotNull(block);
            Assert.AreEqual("RSA PRIVATE KEY", block!.Label);
        }

        [TestMethod]
        public void Read_CertificateLabel()
        {
            byte[] data = { 0x30, 0x02, 0x02, 0x00 };
            string pem = PemEncoding.Write("CERTIFICATE", data);

            PemBlock? block = PemEncoding.ReadFirst(pem);
            Assert.IsNotNull(block);
            Assert.AreEqual("CERTIFICATE", block!.Label);
        }
    }
}