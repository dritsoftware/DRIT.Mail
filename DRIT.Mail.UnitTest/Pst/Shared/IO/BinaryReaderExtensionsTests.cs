namespace DRIT.Mail.Pst.UnitTest.Shared.IO
{
    using System.IO;
    using System.Text;

    using DRIT.Mail.Pst.Shared.IO;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Unit tests for <see cref="BinaryReaderExtensions"/>.
    /// </summary>
    [TestClass]
    public class BinaryReaderExtensionsTests
    {
        // ------------------------------------------------------------------ //
        //  ReadNullTerminatedASCIIString — byte[] extension
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ReadNullTerminatedASCIIString_ByteArray_ReadsUpToNullByte()
        {
            byte[] bytes = Encoding.ASCII.GetBytes("Hello\0World");

            string result = bytes.ReadNullTerminatedASCIIString();

            Assert.AreEqual("Hello", result);
        }

        [TestMethod]
        public void ReadNullTerminatedASCIIString_ByteArray_EmptyStringBeforeNull_ReturnsEmpty()
        {
            byte[] bytes = new byte[] { 0x00, 0x41, 0x42 };

            string result = bytes.ReadNullTerminatedASCIIString();

            Assert.AreEqual(string.Empty, result);
        }

        [TestMethod]
        public void ReadNullTerminatedASCIIString_ByteArray_NoNullByte_ReadsAll()
        {
            byte[] bytes = Encoding.ASCII.GetBytes("ABC");

            string result = bytes.ReadNullTerminatedASCIIString();

            Assert.AreEqual("ABC", result);
        }

        // ------------------------------------------------------------------ //
        //  ReadNullTerminatedASCIIString — BinaryReader extension
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ReadNullTerminatedASCIIString_BinaryReader_ReadsUpToNullByte()
        {
            byte[] bytes = Encoding.ASCII.GetBytes("Test\0Rest");
            using (var ms = new MemoryStream(bytes))
            using (var reader = new BinaryReader(ms))
            {
                string result = reader.ReadNullTerminatedASCIIString();
                Assert.AreEqual("Test", result);
            }
        }

        [TestMethod]
        public void ReadNullTerminatedASCIIString_BinaryReader_EmptyStream_ReturnsEmpty()
        {
            using (var ms = new MemoryStream(new byte[0]))
            using (var reader = new BinaryReader(ms))
            {
                string result = reader.ReadNullTerminatedASCIIString();
                Assert.AreEqual(string.Empty, result);
            }
        }

        // ------------------------------------------------------------------ //
        //  ReadNullTerminatedString
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ReadNullTerminatedString_AsciiEncoding_DelegatesToASCII()
        {
            byte[] bytes = Encoding.ASCII.GetBytes("Hi\0More");
            using (var ms = new MemoryStream(bytes))
            using (var reader = new BinaryReader(ms))
            {
                string result = reader.ReadNullTerminatedString(Encoding.ASCII);
                Assert.AreEqual("Hi", result);
            }
        }

        [TestMethod]
        public void ReadNullTerminatedString_UnicodeEncoding_ReadsUnicodeString()
        {
            // "AB" in Unicode = {0x41,0x00, 0x42,0x00} followed by double-null {0x00,0x00}
            var bytes = new byte[] { 0x41, 0x00, 0x42, 0x00, 0x00, 0x00 };
            using (var ms = new MemoryStream(bytes))
            using (var reader = new BinaryReader(ms))
            {
                string result = reader.ReadNullTerminatedString(Encoding.Unicode);
                Assert.AreEqual("AB", result);
            }
        }

        // ------------------------------------------------------------------ //
        //  ReadFirstNullTerminatedUnicodeString
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void ReadFirstNullTerminatedUnicodeString_ReturnsStringUpToDoubleNull()
        {
            // "Hi" = {0x48,0x00, 0x69,0x00} then null terminator {0x00,0x00}
            var bytes = new byte[] { 0x48, 0x00, 0x69, 0x00, 0x00, 0x00 };
            using (var ms = new MemoryStream(bytes))
            using (var reader = new BinaryReader(ms))
            {
                string result = reader.ReadFirstNullTerminatedUnicodeString();
                Assert.AreEqual("Hi", result);
            }
        }

        [TestMethod]
        public void ReadFirstNullTerminatedUnicodeString_EmptyString_ReturnsEmpty()
        {
            var bytes = new byte[] { 0x00, 0x00 };
            using (var ms = new MemoryStream(bytes))
            using (var reader = new BinaryReader(ms))
            {
                string result = reader.ReadFirstNullTerminatedUnicodeString();
                Assert.AreEqual(string.Empty, result);
            }
        }

        // ------------------------------------------------------------------ //
        //  Bounds checking (H15)
        // ------------------------------------------------------------------ //

        [TestMethod]
        [ExpectedException(typeof(System.IO.InvalidDataException))]
        public void ReadNullTerminatedASCIIString_ExceedingMaxLength_ThrowsInvalidDataException()
        {
            byte[] bytes = new byte[1024 * 1024 + 1];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = 0x41;
            }
            using (var ms = new MemoryStream(bytes))
            using (var reader = new BinaryReader(ms))
            {
                reader.ReadNullTerminatedASCIIString();
            }
        }

        [TestMethod]
        [ExpectedException(typeof(System.IO.InvalidDataException))]
        public void ReadFirstNullTerminatedUnicodeString_ExceedingMaxLength_ThrowsInvalidDataException()
        {
            byte[] bytes = new byte[1024 * 1024 + 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = 0x41;
            }
            using (var ms = new MemoryStream(bytes))
            using (var reader = new BinaryReader(ms))
            {
                reader.ReadFirstNullTerminatedUnicodeString();
            }
        }

        [TestMethod]
        [ExpectedException(typeof(System.ArgumentOutOfRangeException))]
        public void ReadNullTerminatedUnicodeStrings_NegativeSize_ThrowsArgumentOutOfRangeException()
        {
            using (var ms = new MemoryStream(new byte[] { 0x41 }))
            using (var reader = new BinaryReader(ms))
            {
                reader.ReadNullTerminatedUnicodeStrings(-1);
            }
        }

        [TestMethod]
        [ExpectedException(typeof(System.ArgumentOutOfRangeException))]
        public void ReadNullTerminatedUnicodeStrings_SizeExceedsMax_ThrowsArgumentOutOfRangeException()
        {
            using (var ms = new MemoryStream(new byte[] { 0x41 }))
            using (var reader = new BinaryReader(ms))
            {
                reader.ReadNullTerminatedUnicodeStrings(1024 * 1024 + 1);
            }
        }

        [TestMethod]
        public void ReadFirstNullTerminatedUnicodeString_TruncatedStream_ReturnsPartialString()
        {
            var bytes = new byte[] { 0x48, 0x00, 0x69 };
            using (var ms = new MemoryStream(bytes))
            using (var reader = new BinaryReader(ms))
            {
                string result = reader.ReadFirstNullTerminatedUnicodeString();
                Assert.AreEqual("H", result);
            }
        }
    }
}
