namespace DRIT.Mail.Rfc.Net.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Net;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DnsMessageCodecTests
    {
        [TestMethod]
        public void EncodeQuery_Header_HasCorrectId()
        {
            byte[] query = DnsMessageCodec.EncodeQuery(0x1234, new DnsQuestion("example.com", DnsRecordType.Txt));

            Assert.AreEqual(0x12, query[0]);
            Assert.AreEqual(0x34, query[1]);
        }

        [TestMethod]
        public void EncodeQuery_Header_HasQueryFlags()
        {
            byte[] query = DnsMessageCodec.EncodeQuery(0, new DnsQuestion("example.com", DnsRecordType.Txt));

            // QR=0, OPCODE=0, RD=1 → 0x0100
            Assert.AreEqual(0x01, query[2]);
            Assert.AreEqual(0x00, query[3]);
        }

        [TestMethod]
        public void EncodeQuery_Header_HasQdCount1()
        {
            byte[] query = DnsMessageCodec.EncodeQuery(0, new DnsQuestion("example.com", DnsRecordType.Txt));

            Assert.AreEqual(0, query[4]);
            Assert.AreEqual(1, query[5]);
            Assert.AreEqual(0, query[6]);
            Assert.AreEqual(0, query[7]);
            Assert.AreEqual(0, query[8]);
            Assert.AreEqual(0, query[9]);
            Assert.AreEqual(0, query[10]);
            Assert.AreEqual(0, query[11]);
        }

        [TestMethod]
        public void EncodeQuery_Qname_EncodesLabels()
        {
            byte[] query = DnsMessageCodec.EncodeQuery(0, new DnsQuestion("example.com", DnsRecordType.Txt));

            // QNAME starts at offset 12
            // 07 e x a m p l e 03 c o m 00
            byte[] expectedName =
            {
                0x07, 0x65, 0x78, 0x61, 0x6D, 0x70, 0x6C, 0x65,
                0x03, 0x63, 0x6F, 0x6D,
                0x00,
            };
            byte[] actualName = new byte[expectedName.Length];
            Array.Copy(query, 12, actualName, 0, expectedName.Length);
            CollectionAssert.AreEqual(expectedName, actualName);
        }

        [TestMethod]
        public void EncodeQuery_Qtype_IsTxt()
        {
            byte[] query = DnsMessageCodec.EncodeQuery(0, new DnsQuestion("example.com", DnsRecordType.Txt));

            // QTYPE follows QNAME (12 + 13 = 25)
            Assert.AreEqual(0, query[25]);
            Assert.AreEqual(16, query[26]);
        }

        [TestMethod]
        public void EncodeQuery_Qclass_IsIn()
        {
            byte[] query = DnsMessageCodec.EncodeQuery(0, new DnsQuestion("example.com", DnsRecordType.Txt));

            // QCLASS follows QTYPE (25 + 2 = 27)
            Assert.AreEqual(0, query[27]);
            Assert.AreEqual(1, query[28]);
        }

        [TestMethod]
        public void EncodeQuery_DkimDomainName()
        {
            byte[] query = DnsMessageCodec.EncodeQuery(0, new DnsQuestion("selector1._domainkey.example.com", DnsRecordType.Txt));

            // Verify the full QNAME encoding
            // 09 selector1 10 _domainkey 07 example 03 com 00
            byte[] expectedName =
            {
                0x09, (byte)'s', (byte)'e', (byte)'l', (byte)'e', (byte)'c', (byte)'t', (byte)'o', (byte)'r', (byte)'1',
                0x0A, (byte)'_', (byte)'d', (byte)'o', (byte)'m', (byte)'a', (byte)'i', (byte)'n', (byte)'k', (byte)'e', (byte)'y',
                0x07, (byte)'e', (byte)'x', (byte)'a', (byte)'m', (byte)'p', (byte)'l', (byte)'e',
                0x03, (byte)'c', (byte)'o', (byte)'m',
                0x00,
            };
            byte[] actualName = new byte[expectedName.Length];
            Array.Copy(query, 12, actualName, 0, expectedName.Length);
            CollectionAssert.AreEqual(expectedName, actualName);
        }

        [TestMethod]
        public void DecodeResponse_ParsesHeader()
        {
            byte[] response = BuildTxtResponse(0xABCD, "example.com", "v=DKIM1; k=rsa; p=test");

            DnsResponse result = DnsMessageCodec.DecodeResponse(response);

            Assert.AreEqual(0xABCD, result.Id);
            Assert.AreEqual(DnsResponseCode.NoError, result.ResponseCode);
            Assert.IsFalse(result.IsAuthoritative);
            Assert.IsFalse(result.IsTruncated);
            Assert.IsTrue(result.RecursionAvailable);
        }

        [TestMethod]
        public void DecodeResponse_ParsesQuestion()
        {
            byte[] response = BuildTxtResponse(0, "example.com", "test");

            DnsResponse result = DnsMessageCodec.DecodeResponse(response);

            Assert.AreEqual(1, result.Questions.Count);
            Assert.AreEqual("example.com", result.Questions[0].Name);
            Assert.AreEqual(DnsRecordType.Txt, result.Questions[0].RecordType);
            Assert.AreEqual((ushort)1, result.Questions[0].RecordClass);
        }

        [TestMethod]
        public void DecodeResponse_ParsesTxtAnswer()
        {
            byte[] response = BuildTxtResponse(0, "example.com", "v=DKIM1; k=rsa; p=test");

            DnsResponse result = DnsMessageCodec.DecodeResponse(response);

            Assert.AreEqual(1, result.Answers.Count);
            DnsRecord record = result.Answers[0];
            Assert.AreEqual("example.com", record.Name);
            Assert.IsTrue(record.IsTxt);
            Assert.AreEqual((ushort)1, record.RecordClass);
            Assert.AreEqual(300, record.Ttl);
        }

        [TestMethod]
        public void DecodeResponse_HandlesNameCompression()
        {
            byte[] response = BuildTxtResponseWithCompression(0, "example.com", "v=DKIM1; p=test");

            DnsResponse result = DnsMessageCodec.DecodeResponse(response);

            Assert.AreEqual(1, result.Answers.Count);
            Assert.AreEqual("example.com", result.Answers[0].Name);
        }

        [TestMethod]
        public void DecodeResponse_ParsesMultipleAnswers()
        {
            byte[] response = BuildMultiTxtResponse(0, "example.com", new[] { "record1", "record2" });

            DnsResponse result = DnsMessageCodec.DecodeResponse(response);

            Assert.AreEqual(2, result.Answers.Count);
            Assert.AreEqual("record1", DnsMessageCodec.ExtractTxtString(result.Answers[0].Rdata));
            Assert.AreEqual("record2", DnsMessageCodec.ExtractTxtString(result.Answers[1].Rdata));
        }

        [TestMethod]
        public void DecodeResponse_NxDomain()
        {
            byte[] response = BuildResponse(0, "example.com", DnsResponseCode.NameError, new TxtEntry[0]);

            DnsResponse result = DnsMessageCodec.DecodeResponse(response);

            Assert.AreEqual(DnsResponseCode.NameError, result.ResponseCode);
            Assert.AreEqual(0, result.Answers.Count);
        }

        [TestMethod]
        public void DecodeResponse_TooShort_Throws()
        {
            byte[] tooShort = { 0x00, 0x01, 0x80, 0x00, 0x00, 0x01 };

            Assert.ThrowsException<DnsException>(() => DnsMessageCodec.DecodeResponse(tooShort));
        }

        [TestMethod]
        public void DecodeResponse_NotResponse_Throws()
        {
            byte[] query = DnsMessageCodec.EncodeQuery(0, new DnsQuestion("example.com", DnsRecordType.Txt));

            Assert.ThrowsException<DnsException>(() => DnsMessageCodec.DecodeResponse(query));
        }

        [TestMethod]
        public void ExtractTxtString_SingleSegment()
        {
            // One character-string: "Hello"
            byte[] rdata = { 5, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o' };

            string result = DnsMessageCodec.ExtractTxtString(rdata);

            Assert.AreEqual("Hello", result);
        }

        [TestMethod]
        public void ExtractTxtString_MultipleSegments()
        {
            // Two character-strings: "Hello" + "World"
            byte[] rdata =
            {
                5, (byte)'H', (byte)'e', (byte)'l', (byte)'l', (byte)'o',
                5, (byte)'W', (byte)'o', (byte)'r', (byte)'l', (byte)'d',
            };

            string result = DnsMessageCodec.ExtractTxtString(rdata);

            Assert.AreEqual("HelloWorld", result);
        }

        [TestMethod]
        public void ExtractTxtString_Empty()
        {
            byte[] rdata = Array.Empty<byte>();

            string result = DnsMessageCodec.ExtractTxtString(rdata);

            Assert.AreEqual(string.Empty, result);
        }

        [TestMethod]
        public void ExtractTxtString_EmptyString()
        {
            // One zero-length character-string
            byte[] rdata = { 0 };

            string result = DnsMessageCodec.ExtractTxtString(rdata);

            Assert.AreEqual(string.Empty, result);
        }

        [TestMethod]
        public void ExtractTxtString_DkimKeyRecord()
        {
            string dkimRecord = "v=DKIM1; k=rsa; p=MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA";
            byte[] rdata = BuildTxtRdata(dkimRecord);

            string result = DnsMessageCodec.ExtractTxtString(rdata);

            Assert.AreEqual(dkimRecord, result);
        }

        [TestMethod]
        public void ExtractTxtString_LongRecordSplitAcrossSegments()
        {
            // Simulate a long DKIM key split across two 255-byte character-strings
            string part1 = new string('A', 255);
            string part2 = new string('B', 100);
            string full = part1 + part2;

            byte[] rdata = BuildTxtRdataSplit(full, 255);

            string result = DnsMessageCodec.ExtractTxtString(rdata);

            Assert.AreEqual(full, result);
        }

        [TestMethod]
        public void ExtractTxtString_TruncatedSegment_Throws()
        {
            // Length byte says 5 but only 3 bytes follow
            byte[] rdata = { 5, (byte)'A', (byte)'B', (byte)'C' };

            Assert.ThrowsException<DnsException>(() => DnsMessageCodec.ExtractTxtString(rdata));
        }

        [TestMethod]
        public void RoundTrip_EncodeQuery_DecodeAsResponse()
        {
            // Encode a query, then manually flip the QR bit and decode
            byte[] query = DnsMessageCodec.EncodeQuery(0x4242, new DnsQuestion("test._domainkey.example.org", DnsRecordType.Txt));

            // Flip QR bit to make it look like a response
            query[2] |= 0x80;

            DnsResponse response = DnsMessageCodec.DecodeResponse(query);

            Assert.AreEqual(0x4242, response.Id);
            Assert.AreEqual(1, response.Questions.Count);
            Assert.AreEqual("test._domainkey.example.org", response.Questions[0].Name);
            Assert.AreEqual(DnsRecordType.Txt, response.Questions[0].RecordType);
        }

        private static byte[] BuildTxtResponse(ushort id, string name, string txtValue)
        {
            return BuildResponse(id, name, DnsResponseCode.NoError, new[] { new TxtEntry(name, txtValue) });
        }

        private static byte[] BuildTxtResponseWithCompression(ushort id, string name, string txtValue)
        {
            return BuildResponseWithCompression(id, name, DnsResponseCode.NoError, new[] { new TxtEntry(name, txtValue) });
        }

        private static byte[] BuildMultiTxtResponse(ushort id, string name, string[] txtValues)
        {
            var entries = new TxtEntry[txtValues.Length];
            for (int i = 0; i < txtValues.Length; i++)
            {
                entries[i] = new TxtEntry(name, txtValues[i]);
            }

            return BuildResponse(id, name, DnsResponseCode.NoError, entries);
        }

        private static byte[] BuildResponse(ushort id, string name, DnsResponseCode rcode, TxtEntry[] answers)
        {
            using (var ms = new MemoryStream())
            {
                // Header
                WriteUInt16(ms, id);
                WriteUInt16(ms, (ushort)(0x8180 | (ushort)rcode)); // QR=1, RD=1, RA=1
                WriteUInt16(ms, 1); // QDCOUNT
                WriteUInt16(ms, (ushort)answers.Length); // ANCOUNT
                WriteUInt16(ms, 0); // NSCOUNT
                WriteUInt16(ms, 0); // ARCOUNT

                // Question
                WriteName(ms, name);
                WriteUInt16(ms, (ushort)DnsRecordType.Txt);
                WriteUInt16(ms, 1); // IN

                // Answers
                foreach (TxtEntry entry in answers)
                {
                    WriteName(ms, entry.Name);
                    WriteUInt16(ms, (ushort)DnsRecordType.Txt);
                    WriteUInt16(ms, 1); // IN
                    WriteUInt32(ms, 300); // TTL
                    byte[] rdata = BuildTxtRdata(entry.Value);
                    WriteUInt16(ms, (ushort)rdata.Length);
                    ms.Write(rdata, 0, rdata.Length);
                }

                return ms.ToArray();
            }
        }

        private static byte[] BuildResponseWithCompression(ushort id, string name, DnsResponseCode rcode, TxtEntry[] answers)
        {
            using (var ms = new MemoryStream())
            {
                // Header
                WriteUInt16(ms, id);
                WriteUInt16(ms, (ushort)(0x8180 | (ushort)rcode));
                WriteUInt16(ms, 1);
                WriteUInt16(ms, (ushort)answers.Length);
                WriteUInt16(ms, 0);
                WriteUInt16(ms, 0);

                // Question (starts at offset 12)
                WriteName(ms, name);
                WriteUInt16(ms, (ushort)DnsRecordType.Txt);
                WriteUInt16(ms, 1);

                // Answers with compression pointer to offset 12 (the question name)
                foreach (TxtEntry entry in answers)
                {
                    ms.WriteByte(0xC0);
                    ms.WriteByte(0x0C);
                    WriteUInt16(ms, (ushort)DnsRecordType.Txt);
                    WriteUInt16(ms, 1);
                    WriteUInt32(ms, 300);
                    byte[] rdata = BuildTxtRdata(entry.Value);
                    WriteUInt16(ms, (ushort)rdata.Length);
                    ms.Write(rdata, 0, rdata.Length);
                }

                return ms.ToArray();
            }
        }

        private static byte[] BuildTxtRdata(string value)
        {
            using (var ms = new MemoryStream())
            {
                int offset = 0;
                while (offset < value.Length)
                {
                    int chunk = Math.Min(255, value.Length - offset);
                    ms.WriteByte((byte)chunk);
                    byte[] bytes = Encoding.ASCII.GetBytes(value.Substring(offset, chunk));
                    ms.Write(bytes, 0, bytes.Length);
                    offset += chunk;
                }

                if (ms.Length == 0)
                {
                    ms.WriteByte(0);
                }

                return ms.ToArray();
            }
        }

        private static byte[] BuildTxtRdataSplit(string value, int splitAt)
        {
            using (var ms = new MemoryStream())
            {
                string part1 = value.Substring(0, splitAt);
                string part2 = value.Substring(splitAt);

                ms.WriteByte((byte)part1.Length);
                ms.Write(Encoding.ASCII.GetBytes(part1), 0, part1.Length);

                ms.WriteByte((byte)part2.Length);
                ms.Write(Encoding.ASCII.GetBytes(part2), 0, part2.Length);

                return ms.ToArray();
            }
        }

        private static void WriteName(MemoryStream ms, string name)
        {
            string[] labels = name.Split('.');
            foreach (string label in labels)
            {
                byte[] bytes = Encoding.ASCII.GetBytes(label);
                ms.WriteByte((byte)bytes.Length);
                ms.Write(bytes, 0, bytes.Length);
            }

            ms.WriteByte(0);
        }

        private static void WriteUInt16(MemoryStream ms, ushort value)
        {
            ms.WriteByte((byte)(value >> 8));
            ms.WriteByte((byte)(value & 0xFF));
        }

        private static void WriteUInt32(MemoryStream ms, uint value)
        {
            ms.WriteByte((byte)(value >> 24));
            ms.WriteByte((byte)((value >> 16) & 0xFF));
            ms.WriteByte((byte)((value >> 8) & 0xFF));
            ms.WriteByte((byte)(value & 0xFF));
        }

        private struct TxtEntry
        {
            public TxtEntry(string name, string value)
            {
                this.Name = name;
                this.Value = value;
            }

            public string Name { get; }

            public string Value { get; }
        }
    }
}