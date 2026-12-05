namespace DRIT.Mail.Pst.UnitTest.Algorithms
{
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Pst.Algorithms;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ZlibCodecTests
    {
        [TestMethod]
        public void Adler32_OfAKnownText_IsTheKnownChecksum()
        {
            // The example of RFC 1950 / Wikipedia.
            Assert.AreEqual(0x11E60398u, ZlibCodec.Adler32(Encoding.ASCII.GetBytes("Wikipedia")));
        }

        [TestMethod]
        public void Compress_StartsWithTheDefaultZlibHeaderAndEndsWithTheChecksum()
        {
            var data = Enumerable.Repeat((byte)'a', 5000).ToArray();

            var compressed = ZlibCodec.Compress(data);

            Assert.AreEqual(0x78, compressed[0]);
            Assert.AreEqual(0x9C, compressed[1]);
            Assert.IsTrue(compressed.Length < 100);
            uint adler = ((uint)compressed[compressed.Length - 4] << 24) | ((uint)compressed[compressed.Length - 3] << 16)
                | ((uint)compressed[compressed.Length - 2] << 8) | compressed[compressed.Length - 1];
            Assert.AreEqual(ZlibCodec.Adler32(data), adler);
        }

        [TestMethod]
        public void Compress_Result_CanBeInflated()
        {
            var data = new byte[20000];
            new System.Random(5).NextBytes(data);
            for (int i = 0; i < data.Length; i += 3)
            {
                data[i] = 7;
            }

            var compressed = ZlibCodec.Compress(data);

            using (var source = new MemoryStream(compressed, 2, compressed.Length - 2))
            using (var deflate = new DeflateStream(source, CompressionMode.Decompress))
            using (var result = new MemoryStream())
            {
                deflate.CopyTo(result);
                CollectionAssert.AreEqual(data, result.ToArray());
            }
        }
    }
}
