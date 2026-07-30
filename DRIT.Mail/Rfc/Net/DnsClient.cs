namespace DRIT.Mail.Rfc.Net
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.NetworkInformation;
    using System.Net.Sockets;
    using System.Threading;

    /// <summary>
    ///     A minimal DNS client for TXT record lookup (RFC 1035). Supports UDP
    ///     transport with TCP fallback for truncated responses, configurable
    ///     query timeout, and multiple nameservers.
    /// </summary>
    public sealed class DnsClient
    {
        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(5);
        private static readonly Random Random = new Random();

        private readonly TimeSpan queryTimeout;
        private readonly int port;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DnsClient"/> class
        ///     with a default 5-second query timeout.
        /// </summary>
        public DnsClient()
            : this(DefaultTimeout)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DnsClient"/> class
        ///     with the specified query timeout.
        /// </summary>
        /// <param name="queryTimeout">The timeout for each DNS query attempt.</param>
        public DnsClient(TimeSpan queryTimeout)
            : this(queryTimeout, 53)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DnsClient"/> class
        ///     with the specified query timeout and port. This constructor is
        ///     internal to allow testing with a mock server on a non-standard port.
        /// </summary>
        internal DnsClient(TimeSpan queryTimeout, int port)
        {
            if (queryTimeout <= TimeSpan.Zero && queryTimeout != Timeout.InfiniteTimeSpan)
            {
                throw new ArgumentOutOfRangeException(nameof(queryTimeout), "Query timeout must be positive.");
            }

            if (port < 1 || port > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1 and 65535.");
            }

            this.queryTimeout = queryTimeout;
            this.port = port;
        }

        /// <summary>
        ///     Resolves TXT records for the given domain name using the system's
        ///     configured DNS nameservers.
        /// </summary>
        /// <param name="name">The domain name to query (e.g., "selector._domainkey.example.com").</param>
        /// <returns>
        ///     A list of TXT record values. Each entry is the concatenated
        ///     character-string value of one TXT record in the answer section.
        ///     Returns an empty list if no TXT records are found.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        ///     Thrown if <paramref name="name"/> is null.
        /// </exception>
        /// <exception cref="DnsException">
        ///     Thrown if the query fails on all nameservers (timeout, network
        ///     error, or server failure).
        /// </exception>
        public IReadOnlyList<string> ResolveTxtRecords(string name)
        {
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            string[] nameservers = GetSystemNameservers();
            return this.ResolveTxtRecords(name, nameservers);
        }

        /// <summary>
        ///     Resolves TXT records for the given domain name using the specified
        ///     nameservers. Nameservers are tried in order; the first to return
        ///     a definitive answer is used.
        /// </summary>
        /// <param name="name">The domain name to query.</param>
        /// <param name="nameservers">
        ///     IPv4 or IPv6 addresses of DNS nameservers to query, in
        ///     preference order.
        /// </param>
        /// <returns>
        ///     A list of TXT record values. Returns an empty list if the name
        ///     exists but has no TXT records, or if the name does not exist
        ///     (NXDOMAIN).
        /// </returns>
        /// <exception cref="ArgumentNullException">
        ///     Thrown if <paramref name="name"/> or <paramref name="nameservers"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     Thrown if <paramref name="nameservers"/> is empty.
        /// </exception>
        /// <exception cref="DnsException">
        ///     Thrown if all nameservers fail to respond.
        /// </exception>
        public IReadOnlyList<string> ResolveTxtRecords(string name, params string[] nameservers)
        {
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            if (nameservers == null)
            {
                throw new ArgumentNullException(nameof(nameservers));
            }

            if (nameservers.Length == 0)
            {
                throw new ArgumentException("At least one nameserver must be specified.", nameof(nameservers));
            }

            string normalizedName = NormalizeName(name);
            int queryId = GenerateQueryId();
            byte[] query = DnsMessageCodec.EncodeQuery(queryId, new DnsQuestion(normalizedName, DnsRecordType.Txt));

            Exception? lastError = null;

            foreach (string ns in nameservers)
            {
                IPAddress address;
                try
                {
                    address = IPAddress.Parse(ns);
                }
                catch (FormatException)
                {
                    lastError = new DnsException($"Invalid nameserver address: {ns}");
                    continue;
                }

                try
                {
                    DnsResponse response = this.QueryServer(query, address);

                    if (response.Id != queryId)
                    {
                        continue;
                    }

                    if (response.ResponseCode == DnsResponseCode.NameError)
                    {
                        return Array.Empty<string>();
                    }

                    if (response.ResponseCode != DnsResponseCode.NoError)
                    {
                        lastError = new DnsException($"DNS server {ns} returned error: {response.ResponseCode}");
                        continue;
                    }

                    var results = new List<string>();
                    foreach (DnsRecord record in response.Answers)
                    {
                        if (record.IsTxt)
                        {
                            string txt = DnsMessageCodec.ExtractTxtString(record.Rdata);
                            results.Add(txt);
                        }
                    }

                    return results;
                }
                catch (DnsException ex)
                {
                    lastError = ex;
                }
                catch (SocketException ex)
                {
                    lastError = new DnsException($"DNS query to {ns} failed.", ex);
                }
            }

            throw new DnsException(
                $"Failed to resolve TXT records for '{name}' from any nameserver.",
                lastError);
        }

        private DnsResponse QueryServer(byte[] query, IPAddress nameserver)
        {
            DnsResponse? response = this.QueryUdp(query, nameserver);

            if (response != null && response.IsTruncated)
            {
                response = this.QueryTcp(query, nameserver);
            }

            return response ?? throw new DnsException($"DNS query to {nameserver} returned no response.");
        }

        private DnsResponse? QueryUdp(byte[] query, IPAddress nameserver)
        {
            var endpoint = new IPEndPoint(nameserver, this.port);
            int timeoutMs = this.GetTimeoutMs();

            using (var udp = new UdpClient(nameserver.AddressFamily))
            {
                try
                {
                    udp.Client.SendTimeout = timeoutMs;
                    udp.Client.ReceiveTimeout = timeoutMs;
                    udp.Send(query, query.Length, endpoint);

                    var remoteEp = new IPEndPoint(nameserver.AddressFamily == AddressFamily.InterNetwork ? IPAddress.Any : IPAddress.IPv6Any, 0);
                    byte[] responseBytes = udp.Receive(ref remoteEp);

                    if (responseBytes.Length < 12)
                    {
                        throw new DnsException("UDP response is too short.");
                    }

                    return DnsMessageCodec.DecodeResponse(responseBytes);
                }
                catch (SocketException ex)
                {
                    if (ex.SocketErrorCode == SocketError.TimedOut)
                    {
                        return null;
                    }

                    throw;
                }
            }
        }

        private DnsResponse QueryTcp(byte[] query, IPAddress nameserver)
        {
            int timeoutMs = this.GetTimeoutMs();

            using (var tcp = new TcpClient(nameserver.AddressFamily))
            {
                IAsyncResult connectResult = tcp.BeginConnect(nameserver, this.port, null, null);
                if (!connectResult.AsyncWaitHandle.WaitOne(timeoutMs))
                {
                    tcp.Close();
                    throw new DnsException($"TCP connection to {nameserver} timed out.");
                }

                try
                {
                    tcp.EndConnect(connectResult);
                }
                catch (SocketException ex)
                {
                    throw new DnsException($"TCP connection to {nameserver} failed.", ex);
                }

                using (NetworkStream stream = tcp.GetStream())
                {
                    stream.ReadTimeout = timeoutMs;
                    stream.WriteTimeout = timeoutMs;

                    byte[] lengthPrefix = new byte[] { (byte)((query.Length >> 8) & 0xFF), (byte)(query.Length & 0xFF) };
                    stream.Write(lengthPrefix, 0, 2);
                    stream.Write(query, 0, query.Length);
                    stream.Flush();

                    int hi = stream.ReadByte();
                    int lo = stream.ReadByte();
                    if (hi < 0 || lo < 0)
                    {
                        throw new DnsException("Truncated TCP response (missing length prefix).");
                    }

                    int responseLength = (hi << 8) | lo;
                    if (responseLength < 12)
                    {
                        throw new DnsException("TCP response is too short.");
                    }

                    byte[] responseBytes = new byte[responseLength];
                    int totalRead = 0;
                    while (totalRead < responseLength)
                    {
                        int read = stream.Read(responseBytes, totalRead, responseLength - totalRead);
                        if (read == 0)
                        {
                            throw new DnsException("Connection closed during TCP response read.");
                        }

                        totalRead += read;
                    }

                    return DnsMessageCodec.DecodeResponse(responseBytes);
                }
            }
        }

        private int GetTimeoutMs()
        {
            return this.queryTimeout == Timeout.InfiniteTimeSpan
                ? -1
                : (int)this.queryTimeout.TotalMilliseconds;
        }

        private static int GenerateQueryId()
        {
            lock (Random)
            {
                return Random.Next(0, 0x10000);
            }
        }

        private static string NormalizeName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new DnsException("DNS name cannot be empty.");
            }

            if (name.EndsWith("."))
            {
                name = name.Substring(0, name.Length - 1);
            }

            if (name.Length == 0)
            {
                throw new DnsException("DNS name cannot be just a root label.");
            }

            if (name.Length > 253)
            {
                throw new DnsException("DNS name exceeds 253 characters.");
            }

            string[] labels = name.Split('.');
            foreach (string label in labels)
            {
                if (label.Length == 0)
                {
                    throw new DnsException("DNS name contains an empty label.");
                }

                if (label.Length > 63)
                {
                    throw new DnsException("DNS label exceeds 63 characters.");
                }
            }

            return name.ToLowerInvariant();
        }

        private static string[] GetSystemNameservers()
        {
            var servers = new List<string>();
            try
            {
                NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();
                foreach (NetworkInterface nic in interfaces)
                {
                    if (nic.OperationalStatus != OperationalStatus.Up)
                    {
                        continue;
                    }

                    IPInterfaceProperties ipProps = nic.GetIPProperties();
                    foreach (IPAddress addr in ipProps.DnsAddresses)
                    {
                        if (addr.AddressFamily == AddressFamily.InterNetwork ||
                            addr.AddressFamily == AddressFamily.InterNetworkV6)
                        {
                            servers.Add(addr.ToString());
                        }
                    }
                }
            }
            catch
            {
            }

            if (servers.Count == 0)
            {
                servers.Add("8.8.8.8");
                servers.Add("8.8.4.4");
            }

            return servers.Distinct().ToArray();
        }
    }
}