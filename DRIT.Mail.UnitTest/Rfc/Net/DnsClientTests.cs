namespace DRIT.Mail.Rfc.Net.UnitTest
{
    using System;
    using System.IO;
    using System.Net;
    using System.Net.Sockets;
    using System.Text;
    using System.Threading;

    using DRIT.Mail.Rfc.Net;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DnsClientTests
    {
        [TestMethod]
        public void ResolveTxtRecords_ReturnsTxtValue_FromMockServer()
        {
            using (var server = new MockDnsServer("v=DKIM1; k=rsa; p=testkey"))
            {
                server.Start();

                var client = new DnsClient(TimeSpan.FromSeconds(5), server.Port);
                var result = client.ResolveTxtRecords("test._domainkey.example.com", "127.0.0.1");

                Assert.AreEqual(1, result.Count);
                Assert.AreEqual("v=DKIM1; k=rsa; p=testkey", result[0]);
            }
        }

        [TestMethod]
        public void ResolveTxtRecords_ReturnsMultipleTxtRecords()
        {
            using (var server = new MockDnsServer("record1", "record2"))
            {
                server.Start();

                var client = new DnsClient(TimeSpan.FromSeconds(5), server.Port);
                var result = client.ResolveTxtRecords("test._domainkey.example.com", "127.0.0.1");

                Assert.AreEqual(2, result.Count);
                Assert.AreEqual("record1", result[0]);
                Assert.AreEqual("record2", result[1]);
            }
        }

        [TestMethod]
        public void ResolveTxtRecords_ReturnsEmpty_ForNxDomain()
        {
            using (var server = new MockDnsServer(DnsResponseCode.NameError))
            {
                server.Start();

                var client = new DnsClient(TimeSpan.FromSeconds(5), server.Port);
                var result = client.ResolveTxtRecords("nonexistent._domainkey.example.com", "127.0.0.1");

                Assert.AreEqual(0, result.Count);
            }
        }

        [TestMethod]
        public void ResolveTxtRecords_ReturnsEmpty_WhenNoTxtRecords()
        {
            using (var server = new MockDnsServer(Array.Empty<string>()))
            {
                server.Start();

                var client = new DnsClient(TimeSpan.FromSeconds(5), server.Port);
                var result = client.ResolveTxtRecords("test._domainkey.example.com", "127.0.0.1");

                Assert.AreEqual(0, result.Count);
            }
        }

        [TestMethod]
        public void ResolveTxtRecords_Throws_WhenAllServersFail()
        {
            // Use a port that nothing is listening on
            var client = new DnsClient(TimeSpan.FromMilliseconds(500), 59999);

            Assert.ThrowsException<DnsException>(() =>
                client.ResolveTxtRecords("test._domainkey.example.com", "127.0.0.1"));
        }

        [TestMethod]
        public void ResolveTxtRecords_NormalizesTrailingDot()
        {
            using (var server = new MockDnsServer("v=DKIM1; p=test"))
            {
                server.Start();

                var client = new DnsClient(TimeSpan.FromSeconds(5), server.Port);
                var result = client.ResolveTxtRecords("test._domainkey.example.com.", "127.0.0.1");

                Assert.AreEqual(1, result.Count);
            }
        }

        [TestMethod]
        public void ResolveTxtRecords_NormalizesUpperCase()
        {
            using (var server = new MockDnsServer("v=DKIM1; p=test"))
            {
                server.Start();

                var client = new DnsClient(TimeSpan.FromSeconds(5), server.Port);
                var result = client.ResolveTxtRecords("TEST._DomainKey.EXAMPLE.COM", "127.0.0.1");

                Assert.AreEqual(1, result.Count);
            }
        }

        [TestMethod]
        public void ResolveTxtRecords_LongDkimKeyRecord()
        {
            // Simulate a realistic DKIM key record (2048-bit RSA key base64)
            string keyRecord = "v=DKIM1; k=rsa; p=MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA" +
                               new string('A', 300) +
                               "IDAQAB";

            using (var server = new MockDnsServer(keyRecord))
            {
                server.Start();

                var client = new DnsClient(TimeSpan.FromSeconds(5), server.Port);
                var result = client.ResolveTxtRecords("selector1._domainkey.example.com", "127.0.0.1");

                Assert.AreEqual(1, result.Count);
                Assert.AreEqual(keyRecord, result[0]);
            }
        }

        [TestMethod]
        public void ResolveTxtRecords_NullName_Throws()
        {
            var client = new DnsClient();
            Assert.ThrowsException<ArgumentNullException>(() => client.ResolveTxtRecords(null!));
        }

        [TestMethod]
        public void ResolveTxtRecords_EmptyNameservers_Throws()
        {
            var client = new DnsClient();
            Assert.ThrowsException<ArgumentException>(() =>
                client.ResolveTxtRecords("example.com", Array.Empty<string>()));
        }

        [TestMethod]
        public void ResolveTxtRecords_InvalidNameserverAddress_ThrowsAfterAllFail()
        {
            var client = new DnsClient(TimeSpan.FromMilliseconds(500));
            Assert.ThrowsException<DnsException>(() =>
                client.ResolveTxtRecords("example.com", "not-an-ip-address"));
        }

        [TestMethod]
        public void Constructor_ZeroTimeout_Throws()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new DnsClient(TimeSpan.Zero));
        }

        [TestMethod]
        public void Constructor_NegativeTimeout_Throws()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new DnsClient(TimeSpan.FromSeconds(-1)));
        }

        /// <summary>
        /// A minimal mock DNS server that listens on a local UDP port and
        /// responds to TXT queries with pre-configured records.
        /// </summary>
        private sealed class MockDnsServer : IDisposable
        {
            private readonly UdpClient udp;
            private readonly string[] txtValues;
            private readonly DnsResponseCode responseCode;
            private readonly bool useCustomResponseCode;
            private Thread? serverThread;
            private CancellationTokenSource? cts;
            private bool disposed;

            public MockDnsServer(params string[] txtValues)
            {
                this.txtValues = txtValues;
                this.udp = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
                this.Port = ((IPEndPoint)this.udp.Client.LocalEndPoint).Port;
            }

            public MockDnsServer(DnsResponseCode responseCode)
            {
                this.responseCode = responseCode;
                this.useCustomResponseCode = true;
                this.txtValues = Array.Empty<string>();
                this.udp = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
                this.Port = ((IPEndPoint)this.udp.Client.LocalEndPoint).Port;
            }

            public int Port { get; }

            public void Start()
            {
                this.cts = new CancellationTokenSource();
                this.serverThread = new Thread(() => this.ServerLoop(this.cts.Token))
                {
                    IsBackground = true,
                };
                this.serverThread.Start();
            }

            public void Dispose()
            {
                if (this.disposed)
                {
                    return;
                }

                this.disposed = true;
                this.cts?.Cancel();
                this.udp?.Close();

                if (this.serverThread != null && this.serverThread.IsAlive)
                {
                    this.serverThread.Join(TimeSpan.FromSeconds(2));
                }

                this.cts?.Dispose();
            }

            private void ServerLoop(CancellationToken ct)
            {
                while (!ct.IsCancellationRequested)
                {
                    IPEndPoint remoteEp;
                    byte[] query;

                    try
                    {
                        remoteEp = new IPEndPoint(IPAddress.Any, 0);
                        query = this.udp.Receive(ref remoteEp);
                    }
                    catch (SocketException)
                    {
                        break;
                    }
                    catch (ObjectDisposedException)
                    {
                        break;
                    }

                    if (query.Length < 12)
                    {
                        continue;
                    }

                    ushort id = (ushort)((query[0] << 8) | query[1]);

                    // Extract the question name from the query
                    string name = ExtractQuestionName(query);

                    DnsResponseCode rcode = this.useCustomResponseCode ? this.responseCode : DnsResponseCode.NoError;
                    byte[] response = BuildResponse(id, name, rcode, this.txtValues);

                    try
                    {
                        this.udp.Send(response, response.Length, remoteEp);
                    }
                    catch (SocketException)
                    {
                        break;
                    }
                    catch (ObjectDisposedException)
                    {
                        break;
                    }
                }
            }

            private static string ExtractQuestionName(byte[] query)
            {
                int pos = 12;
                var labels = new System.Collections.Generic.List<string>();

                while (pos < query.Length)
                {
                    byte len = query[pos];
                    if (len == 0)
                    {
                        break;
                    }

                    pos++;
                    if (pos + len > query.Length)
                    {
                        break;
                    }

                    labels.Add(Encoding.ASCII.GetString(query, pos, len));
                    pos += len;
                }

                return string.Join(".", labels);
            }

            private static byte[] BuildResponse(ushort id, string name, DnsResponseCode rcode, string[] txtValues)
            {
                using (var ms = new MemoryStream())
                {
                    // Header
                    WriteUInt16(ms, id);
                    WriteUInt16(ms, (ushort)(0x8180 | (ushort)rcode)); // QR=1, RD=1, RA=1
                    WriteUInt16(ms, 1); // QDCOUNT
                    WriteUInt16(ms, (ushort)(rcode == DnsResponseCode.NoError ? txtValues.Length : 0));
                    WriteUInt16(ms, 0);
                    WriteUInt16(ms, 0);

                    // Question
                    WriteName(ms, name);
                    WriteUInt16(ms, (ushort)DnsRecordType.Txt);
                    WriteUInt16(ms, 1);

                    // Answers
                    if (rcode == DnsResponseCode.NoError)
                    {
                        foreach (string value in txtValues)
                        {
                            WriteName(ms, name);
                            WriteUInt16(ms, (ushort)DnsRecordType.Txt);
                            WriteUInt16(ms, 1);
                            WriteUInt32(ms, 300);
                            byte[] rdata = BuildTxtRdata(value);
                            WriteUInt16(ms, (ushort)rdata.Length);
                            ms.Write(rdata, 0, rdata.Length);
                        }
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

            private static void WriteName(MemoryStream ms, string name)
            {
                if (string.IsNullOrEmpty(name))
                {
                    ms.WriteByte(0);
                    return;
                }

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
        }
    }
}