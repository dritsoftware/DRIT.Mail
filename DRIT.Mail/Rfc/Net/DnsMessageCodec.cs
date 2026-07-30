namespace DRIT.Mail.Rfc.Net
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    /// <summary>
    ///     Encodes DNS query messages and decodes DNS response messages (RFC 1035 §4).
    ///     All multi-byte integer fields are big-endian (network byte order).
    /// </summary>
    internal static class DnsMessageCodec
    {
        private const int MaxLabelLength = 63;
        private const int MaxNameLength = 253;
        private const int MaxCompressionJumps = 64;

        /// <summary>
        ///     Encodes a DNS query message (header + single question).
        /// </summary>
        /// <param name="id">The 16-bit query identifier.</param>
        /// <param name="question">The question to send.</param>
        /// <returns>The encoded DNS query message bytes.</returns>
        public static byte[] EncodeQuery(int id, DnsQuestion question)
        {
            if (question == null)
            {
                throw new ArgumentNullException(nameof(question));
            }

            ValidateName(question.Name);

            using (var ms = new MemoryStream())
            {
                // Header (12 bytes)
                WriteUInt16(ms, (ushort)(id & 0xFFFF));
                WriteUInt16(ms, 0x0100); // QR=0, OPCODE=0, RD=1
                WriteUInt16(ms, 1);      // QDCOUNT
                WriteUInt16(ms, 0);      // ANCOUNT
                WriteUInt16(ms, 0);      // NSCOUNT
                WriteUInt16(ms, 0);      // ARCOUNT

                // Question section
                WriteName(ms, question.Name);
                WriteUInt16(ms, (ushort)question.RecordType);
                WriteUInt16(ms, question.RecordClass);

                return ms.ToArray();
            }
        }

        /// <summary>
        ///     Decodes a DNS response message.
        /// </summary>
        /// <param name="data">The raw response bytes.</param>
        /// <returns>The parsed <see cref="DnsResponse"/>.</returns>
        /// <exception cref="DnsException">Thrown if the message is malformed.</exception>
        public static DnsResponse DecodeResponse(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (data.Length < 12)
            {
                throw new DnsException("DNS response is too short (minimum 12 bytes for header).");
            }

            var reader = new DnsMessageReader(data);

            int id = reader.ReadUInt16();
            ushort flags = reader.ReadUInt16();
            int qdCount = reader.ReadUInt16();
            int anCount = reader.ReadUInt16();
            int nsCount = reader.ReadUInt16();
            int arCount = reader.ReadUInt16();

            bool isResponse = (flags & 0x8000) != 0;
            if (!isResponse)
            {
                throw new DnsException("DNS message has QR=0 (not a response).");
            }

            var responseCode = (DnsResponseCode)(flags & 0x000F);
            bool isAuthoritative = (flags & 0x0400) != 0;
            bool isTruncated = (flags & 0x0200) != 0;
            bool recursionAvailable = (flags & 0x0080) != 0;

            var questions = new List<DnsQuestion>(qdCount);
            for (int i = 0; i < qdCount; i++)
            {
                string name = reader.ReadName();
                ushort qType = reader.ReadUInt16();
                ushort qClass = reader.ReadUInt16();
                questions.Add(new DnsQuestion(name, (DnsRecordType)qType, qClass));
            }

            var answers = new List<DnsRecord>(anCount);
            for (int i = 0; i < anCount; i++)
            {
                answers.Add(ReadRecord(reader));
            }

            var authority = new List<DnsRecord>(nsCount);
            for (int i = 0; i < nsCount; i++)
            {
                authority.Add(ReadRecord(reader));
            }

            var additional = new List<DnsRecord>(arCount);
            for (int i = 0; i < arCount; i++)
            {
                additional.Add(ReadRecord(reader));
            }

            return new DnsResponse(
                id,
                responseCode,
                isAuthoritative,
                isTruncated,
                recursionAvailable,
                questions,
                answers,
                authority,
                additional);
        }

        /// <summary>
        ///     Extracts the concatenated character-string value from TXT RDATA
        ///     (RFC 1035 §3.3.14). A TXT RDATA consists of one or more
        ///     length-prefixed character-strings that are concatenated.
        /// </summary>
        /// <param name="rdata">The raw RDATA bytes of a TXT record.</param>
        /// <returns>The concatenated string value.</returns>
        /// <exception cref="DnsException">Thrown if the RDATA is malformed.</exception>
        public static string ExtractTxtString(byte[] rdata)
        {
            if (rdata == null)
            {
                throw new ArgumentNullException(nameof(rdata));
            }

            if (rdata.Length == 0)
            {
                return string.Empty;
            }

            var sb = new StringBuilder(rdata.Length);
            int pos = 0;
            while (pos < rdata.Length)
            {
                int len = rdata[pos];
                pos++;
                if (pos + len > rdata.Length)
                {
                    throw new DnsException("TXT character-string extends past RDATA boundary.");
                }

                sb.Append(Encoding.ASCII.GetString(rdata, pos, len));
                pos += len;
            }

            return sb.ToString();
        }

        private static DnsRecord ReadRecord(DnsMessageReader reader)
        {
            string name = reader.ReadName();
            ushort rType = reader.ReadUInt16();
            ushort rClass = reader.ReadUInt16();
            int ttl = (int)reader.ReadUInt32();
            int rdLength = reader.ReadUInt16();

            byte[] rdata = reader.ReadBytes(rdLength);
            return new DnsRecord(name, rType, rClass, ttl, rdata);
        }

        private static void WriteName(MemoryStream ms, string name)
        {
            string[] labels = name.Split('.');
            foreach (string label in labels)
            {
                byte[] labelBytes = Encoding.ASCII.GetBytes(label);
                ms.WriteByte((byte)labelBytes.Length);
                ms.Write(labelBytes, 0, labelBytes.Length);
            }

            ms.WriteByte(0); // root label terminator
        }

        private static void ValidateName(string name)
        {
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            if (name.Length == 0)
            {
                throw new DnsException("DNS name cannot be empty.");
            }

            if (name.Length > MaxNameLength)
            {
                throw new DnsException("DNS name exceeds " + MaxNameLength + " characters.");
            }

            string[] labels = name.Split('.');
            foreach (string label in labels)
            {
                if (label.Length == 0)
                {
                    throw new DnsException("DNS name contains an empty label.");
                }

                if (label.Length > MaxLabelLength)
                {
                    throw new DnsException("DNS label exceeds " + MaxLabelLength + " characters.");
                }
            }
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

        /// <summary>
        ///     Cursor-based reader over a DNS message byte array. Handles name
        ///     compression (RFC 1035 §4.1.4) transparently.
        /// </summary>
        private sealed class DnsMessageReader
        {
            private readonly byte[] data;
            private int position;

            public DnsMessageReader(byte[] data)
            {
                this.data = data;
                this.position = 0;
            }

            public ushort ReadUInt16()
            {
                this.EnsureData(2);
                ushort value = (ushort)((this.data[this.position] << 8) | this.data[this.position + 1]);
                this.position += 2;
                return value;
            }

            public uint ReadUInt32()
            {
                this.EnsureData(4);
                uint value = (uint)(
                    (this.data[this.position] << 24) |
                    (this.data[this.position + 1] << 16) |
                    (this.data[this.position + 2] << 8) |
                    this.data[this.position + 3]);
                this.position += 4;
                return value;
            }

            public byte[] ReadBytes(int count)
            {
                this.EnsureData(count);
                byte[] result = new byte[count];
                if (count > 0)
                {
                    Array.Copy(this.data, this.position, result, 0, count);
                }

                this.position += count;
                return result;
            }

            public string ReadName()
            {
                var labels = new List<string>();
                int jumpCount = 0;
                bool jumped = false;
                int consumed = 0;

                while (true)
                {
                    this.EnsureData(1);
                    byte b = this.data[this.position];

                    if (b == 0)
                    {
                        this.position++;
                        if (!jumped)
                        {
                            consumed = this.position;
                        }

                        break;
                    }

                    if ((b & 0xC0) == 0xC0)
                    {
                        // Compression pointer
                        this.EnsureData(2);
                        int pointer = ((b & 0x3F) << 8) | this.data[this.position + 1];
                        if (!jumped)
                        {
                            consumed = this.position + 2;
                        }

                        this.position = pointer;
                        jumped = true;
                        jumpCount++;
                        if (jumpCount > MaxCompressionJumps)
                        {
                            throw new DnsException("Too many compression pointer jumps (possible loop).");
                        }
                    }
                    else if ((b & 0xC0) == 0)
                    {
                        // Regular label
                        int labelLen = b;
                        this.position++;
                        this.EnsureData(labelLen);
                        labels.Add(Encoding.ASCII.GetString(this.data, this.position, labelLen));
                        this.position += labelLen;
                    }
                    else
                    {
                        throw new DnsException("Invalid label length byte: 0x" + b.ToString("X2"));
                    }
                }

                this.position = consumed;
                return string.Join(".", labels);
            }

            private void EnsureData(int count)
            {
                if (this.position + count > this.data.Length)
                {
                    throw new DnsException("Unexpected end of DNS message.");
                }
            }
        }
    }
}