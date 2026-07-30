namespace DRIT.Mail.Pst.UnitTest.Shared.IO
{
    using System.IO;
    using System.Text;

    using DRIT.Mail.Pst.Shared.IO;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="BinaryWriterExtensions"/>.
    /// </summary>
    [TestClass]
    public class BinaryWriterExtensionsTests
    {
        // ------------------------------------------------------------------ //
        //  WriteNullTerminatedASCIIString
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void WriteNullTerminatedASCIIString_WritesTextPlusSingleNullByte()
        {
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                writer.WriteNullTerminatedASCIIString("Hi");
                byte[] result = ms.ToArray();

                Assert.AreEqual(3, result.Length);
                Assert.AreEqual((byte)'H', result[0]);
                Assert.AreEqual((byte)'i', result[1]);
                Assert.AreEqual(0x00, result[2], "null terminator expected");
            }
        }

        [TestMethod]
        public void WriteNullTerminatedASCIIString_EmptyString_WritesSingleNullByte()
        {
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                writer.WriteNullTerminatedASCIIString(string.Empty);
                byte[] result = ms.ToArray();

                Assert.AreEqual(1, result.Length);
                Assert.AreEqual(0x00, result[0]);
            }
        }

        // ------------------------------------------------------------------ //
        //  WriteNullTerminatedString — ASCII encoding
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void WriteNullTerminatedString_ASCII_WritesTextPlusOneByte()
        {
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                writer.WriteNullTerminatedString("AB", Encoding.ASCII);
                byte[] result = ms.ToArray();

                Assert.AreEqual(3, result.Length);
                Assert.AreEqual((byte)'A', result[0]);
                Assert.AreEqual((byte)'B', result[1]);
                Assert.AreEqual(0x00, result[2]);
            }
        }

        // ------------------------------------------------------------------ //
        //  WriteNullTerminatedString — Unicode encoding
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void WriteNullTerminatedString_Unicode_WritesTextPlusTwoNullBytes()
        {
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                writer.WriteNullTerminatedString("A", Encoding.Unicode);
                byte[] result = ms.ToArray();

                // "A" in Unicode = {0x41, 0x00}, terminator = {0x00, 0x00}
                Assert.AreEqual(4, result.Length);
                Assert.AreEqual(0x41, result[0]);
                Assert.AreEqual(0x00, result[1]);
                Assert.AreEqual(0x00, result[2], "first null terminator byte");
                Assert.AreEqual(0x00, result[3], "second null terminator byte");
            }
        }

        // ------------------------------------------------------------------ //
        //  Round-trip: write then read back
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void WriteNullTerminatedASCIIString_RoundTrip_ReadBackMatchesOriginal()
        {
            const string original = "Hello";
            using (var ms = new MemoryStream())
            {
                using (var writer = new BinaryWriter(ms, Encoding.ASCII, leaveOpen: true))
                {
                    writer.WriteNullTerminatedASCIIString(original);
                }

                ms.Position = 0;
                using (var reader = new BinaryReader(ms))
                {
                    string result = reader.ReadNullTerminatedASCIIString();
                    Assert.AreEqual(original, result);
                }
            }
        }
    }
}
