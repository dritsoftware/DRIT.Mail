namespace DRIT.Mail.Pst.UnitTest.Shared.Security
{
    using System.Text;

    using DRIT.Mail.Pst.Shared.Security;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="Md5Hasher"/>.
    /// </summary>
    [TestClass]
    public class Md5HasherTests
    {
        // ------------------------------------------------------------------ //
        //  GetMd5HexHash(string)
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetMd5HexHash_EmptyString_ReturnsKnownHash()
        {
            // Encoding.Unicode.GetBytes("") = empty byte array
            // MD5 of empty = d41d8cd98f00b204e9800998ecf8427e
            string hash = Md5Hasher.GetMd5HexHash(string.Empty);
            Assert.AreEqual("d41d8cd98f00b204e9800998ecf8427e", hash);
        }

        [TestMethod]
        public void GetMd5HexHash_String_Returns32CharLowercaseHex()
        {
            string hash = Md5Hasher.GetMd5HexHash("hello");
            Assert.AreEqual(32, hash.Length);
            Assert.AreEqual(hash.ToLower(), hash);
        }

        [TestMethod]
        public void GetMd5HexHash_SameInput_ProducesConsistentOutput()
        {
            string hash1 = Md5Hasher.GetMd5HexHash("test");
            string hash2 = Md5Hasher.GetMd5HexHash("test");
            Assert.AreEqual(hash1, hash2);
        }

        [TestMethod]
        public void GetMd5HexHash_DifferentInputs_ProduceDifferentHashes()
        {
            string hash1 = Md5Hasher.GetMd5HexHash("abc");
            string hash2 = Md5Hasher.GetMd5HexHash("xyz");
            Assert.AreNotEqual(hash1, hash2);
        }

        // ------------------------------------------------------------------ //
        //  GetMd5HexHash(byte[])
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetMd5HexHash_EmptyByteArray_ReturnsKnownHash()
        {
            // MD5 of empty byte array = d41d8cd98f00b204e9800998ecf8427e
            string hash = Md5Hasher.GetMd5HexHash(new byte[0]);
            Assert.AreEqual("d41d8cd98f00b204e9800998ecf8427e", hash);
        }

        [TestMethod]
        public void GetMd5HexHash_ByteArray_Returns32CharLowercaseHex()
        {
            string hash = Md5Hasher.GetMd5HexHash(new byte[] { 0x01, 0x02, 0x03 });
            Assert.AreEqual(32, hash.Length);
            Assert.AreEqual(hash.ToLower(), hash);
        }

        [TestMethod]
        public void GetMd5HexHash_StringOverload_MatchesByteArrayWithUnicodeEncoding()
        {
            const string value = "hello";
            string viaString = Md5Hasher.GetMd5HexHash(value);
            byte[] bytes = Encoding.Unicode.GetBytes(value);
            string viaBytes = Md5Hasher.GetMd5HexHash(bytes);
            Assert.AreEqual(viaBytes, viaString,
                "String overload must hash the Unicode bytes of the string.");
        }
    }
}
