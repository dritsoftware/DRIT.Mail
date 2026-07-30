namespace DRIT.Mail.Pst.UnitTest.Algorithms
{
    using System.IO;
    using DRIT.Mail.Pst.Algorithms;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DecodingStreamTests
    {
        // ------------------------------------------------------------------ //
        //  Bug 1 — Read(byte[], int, int) must decode bytes into the caller's
        //          buffer.  Previously the method reassigned the local variable
        //          'buffer' (a no-op for the caller), so raw encrypted bytes
        //          were returned instead of decoded plaintext.
        // ------------------------------------------------------------------ //

        // The substitution table IS the decode table: SubstitutionTable[ciphertext] = plaintext.
        // To construct a stream that decodes to a known plaintext, we need the *encoded* byte:
        // the index c such that SubstitutionTable[c] == plaintext.
        // CompressibleEncoder.Encode() builds this reverse lookup, so we use it on a single byte.
        private static byte EncodeByte(byte plaintext)
        {
            var buf = new byte[] { plaintext };
            CompressibleEncoder.Encode(buf);
            return buf[0];
        }

        [TestMethod]
        public void Read_DecodesIntoCallerBuffer_ZeroOffset()
        {
            // Arrange: build the ciphertext byte that decodes back to plaintext.
            byte plaintext = 0x41; // 'A'
            byte ciphertext = EncodeByte(plaintext);

            var underlyingStream = new MemoryStream(new byte[] { ciphertext });
            var decodingStream = new DecodingStream(underlyingStream);

            var buffer = new byte[1];

            // Act
            int bytesRead = decodingStream.Read(buffer, 0, 1);

            // Assert: the caller's buffer must contain the decoded byte
            Assert.AreEqual(1, bytesRead);
            Assert.AreEqual(plaintext, buffer[0],
                "Read() must decode bytes into the caller's buffer. " +
                "Raw (encrypted) byte returned instead of decoded plaintext.");
        }

        [TestMethod]
        public void Read_DecodesIntoCallerBuffer_NonZeroOffset()
        {
            // Arrange: two bytes with a non-zero read offset.
            byte plaintext0 = 0x41; // 'A'
            byte plaintext1 = 0x42; // 'B'
            byte cipher0 = EncodeByte(plaintext0);
            byte cipher1 = EncodeByte(plaintext1);

            var underlyingStream = new MemoryStream(new byte[] { cipher0, cipher1 });
            var decodingStream = new DecodingStream(underlyingStream);

            // Use a 4-byte buffer and read into positions [1] and [2].
            var buffer = new byte[4];
            buffer[0] = 0xFF; // sentinel — must not be touched
            buffer[3] = 0xFF; // sentinel — must not be touched

            // Act
            int bytesRead = decodingStream.Read(buffer, 1, 2);

            // Assert
            Assert.AreEqual(2, bytesRead);
            Assert.AreEqual(0xFF, buffer[0], "Bytes before the offset must not be modified.");
            Assert.AreEqual(plaintext0, buffer[1], "buffer[offset] must hold the first decoded byte.");
            Assert.AreEqual(plaintext1, buffer[2], "buffer[offset+1] must hold the second decoded byte.");
            Assert.AreEqual(0xFF, buffer[3], "Bytes after count must not be modified.");
        }

        [TestMethod]
        public void Read_RoundTrip_MatchesWrittenData()
        {
            // Encode known data through DecodingStream.Write and read it back;
            // the decoded result must equal the original plaintext.
            var plaintext = new byte[] { 0x10, 0x20, 0x30, 0x40, 0x50 };

            var storage = new MemoryStream();
            var writer = new DecodingStream(storage);
            // Write a COPY so we can verify the caller's buffer is not mutated.
            var plaintextCopy = (byte[])plaintext.Clone();
            writer.Write(plaintextCopy, 0, plaintextCopy.Length);

            storage.Position = 0;
            var reader = new DecodingStream(storage);
            var result = new byte[plaintext.Length];
            reader.Read(result, 0, result.Length);

            CollectionAssert.AreEqual(plaintext, result,
                "Data written via DecodingStream.Write then read back via DecodingStream.Read must equal original plaintext.");
        }

        // ------------------------------------------------------------------ //
        //  Bug 2 — Write(byte[], int, int) must NOT mutate the caller's buffer.
        //          Previously CompressibleEncoder.Encode() was called directly
        //          on the caller's array (in-place), corrupting it.
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Write_DoesNotMutateCallerBuffer()
        {
            var plaintext = new byte[] { 0x41, 0x42, 0x43, 0x44 }; // 'A','B','C','D'
            var originalCopy = (byte[])plaintext.Clone();

            var storage = new MemoryStream();
            var decodingStream = new DecodingStream(storage);

            // Act
            decodingStream.Write(plaintext, 0, plaintext.Length);

            // Assert: caller's buffer must be unchanged after Write
            CollectionAssert.AreEqual(originalCopy, plaintext,
                "Write() must not mutate the caller's buffer. " +
                "The buffer was modified in-place by CompressibleEncoder.Encode().");
        }

        [TestMethod]
        public void Write_DoesNotMutateCallerBuffer_WithOffset()
        {
            // Write only the middle 2 bytes; surrounding sentinels must survive too.
            var buffer = new byte[] { 0xFF, 0x41, 0x42, 0xFF };
            var originalCopy = (byte[])buffer.Clone();

            var storage = new MemoryStream();
            var decodingStream = new DecodingStream(storage);

            // Act: write bytes at offset=1, count=2
            decodingStream.Write(buffer, 1, 2);

            // Assert
            CollectionAssert.AreEqual(originalCopy, buffer,
                "Write() must not mutate any part of the caller's buffer.");
        }

        [TestMethod]
        public void Write_WritesEncodedBytesToUnderlyingStream()
        {
            // Verify that Write actually puts the *encoded* bytes into the stream
            // (i.e. the caller sees plaintext; the stream stores ciphertext).
            byte plaintext = 0x41;
            int expectedCipherIndex = -1;
            for (int i = 0; i < 256; i++)
            {
                if (CompressibleEncoder.SubstitutionTable[i] == plaintext)
                {
                    expectedCipherIndex = i;
                    break;
                }
            }

            var storage = new MemoryStream();
            var decodingStream = new DecodingStream(storage);
            decodingStream.Write(new byte[] { plaintext }, 0, 1);

            Assert.AreEqual((byte)expectedCipherIndex, storage.ToArray()[0],
                "The underlying stream must contain the encoded (ciphertext) byte.");
        }

        [TestMethod]
        public void Flush_DelegatesToUnderlyingStream()
        {
            var storage = new MemoryStream();
            var decodingStream = new DecodingStream(storage);

            decodingStream.Flush();
        }

        [TestMethod]
        public void SetLength_DelegatesToUnderlyingStream()
        {
            var storage = new MemoryStream();
            var decodingStream = new DecodingStream(storage);

            decodingStream.SetLength(64);

            Assert.AreEqual(64, storage.Length);
        }

        [TestMethod]
        public void ReadByte_ReturnsSingleDecodedByte()
        {
            byte plaintext = 0x41;
            byte ciphertext = EncodeByte(plaintext);

            var storage = new MemoryStream(new byte[] { ciphertext });
            var decodingStream = new DecodingStream(storage);

            int result = decodingStream.ReadByte();

            Assert.AreEqual(plaintext, (byte)result);
        }

        [TestMethod]
        public void ReadCompressibleEncodedByte_ReturnsDecodedByte()
        {
            byte plaintext = 0x42;
            byte ciphertext = EncodeByte(plaintext);

            var storage = new MemoryStream(new byte[] { ciphertext });

            byte result = DecodingStream.ReadCompressibleEncodedByte(storage);

            Assert.AreEqual(plaintext, result);
        }

        [TestMethod]
        public void ReadCompressibleEncodedBytes_ReturnsDecodedArray()
        {
            byte[] plaintexts = { 0x41, 0x42, 0x43 };
            byte[] ciphertexts = new byte[plaintexts.Length];
            for (int i = 0; i < plaintexts.Length; i++)
            {
                ciphertexts[i] = EncodeByte(plaintexts[i]);
            }

            var storage = new MemoryStream(ciphertexts);

            byte[] result = DecodingStream.ReadCompressibleEncodedBytes(storage, plaintexts.Length);

            CollectionAssert.AreEqual(plaintexts, result);
        }

        [TestMethod]
        public void CanWrite_ReturnsTrue()
        {
            var storage = new MemoryStream();
            var decodingStream = new DecodingStream(storage);

            Assert.IsTrue(decodingStream.CanWrite);
        }

        [TestMethod]
        public void Length_ReturnsUnderlyingStreamLength()
        {
            var storage = new MemoryStream(new byte[] { 0x01, 0x02, 0x03 });
            var decodingStream = new DecodingStream(storage);

            Assert.AreEqual(3, decodingStream.Length);
        }

        [TestMethod]
        public void Position_Set_DelegatesToUnderlyingStream()
        {
            var storage = new MemoryStream(new byte[] { 0x01, 0x02, 0x03 });
            var decodingStream = new DecodingStream(storage);

            decodingStream.Position = 2;

            Assert.AreEqual(2, storage.Position);
        }
    }
}
