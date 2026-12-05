namespace DRIT.Mail.Rfc.Net.Transport
{
    using System;
    using System.Net.Security;

    /// <summary>
    ///     Abstracts a line-oriented text protocol wire (TCP + optional TLS).
    ///     All socket I/O in <see cref="DRIT.Mail.Rfc.Smtp.SmtpClient"/>,
    ///     <c>Pop3Client</c>, and <c>ImapClient</c> goes through this
    ///     interface so that unit tests can inject an in-process transport
    ///     without a real socket.
    /// </summary>
    public interface ITextProtocolTransport : IDisposable
    {
        /// <summary>
        ///     Gets a value indicating whether the transport is connected.
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        ///     Gets a value indicating whether the transport is encrypted (TLS).
        /// </summary>
        bool IsEncrypted { get; }

        /// <summary>
        ///     Connects to the specified host and port.
        /// </summary>
        /// <param name="host">The server hostname.</param>
        /// <param name="port">The server port.</param>
        /// <param name="timeout">The connection timeout.</param>
        void Connect(string host, int port, TimeSpan timeout);

        /// <summary>
        ///     Connects to the specified host and port, optionally using
        ///     implicit TLS from the moment of TCP connect.
        /// </summary>
        /// <param name="host">The remote host name or address.</param>
        /// <param name="port">The remote service port.</param>
        /// <param name="timeout">The connection timeout.</param>
        /// <param name="useImplicitTls">A value indicating whether TLS starts immediately after connecting.</param>
        /// <param name="validationCallback">Optional certificate validation callback for the TLS handshake.</param>
        void Connect(
            string host,
            int port,
            TimeSpan timeout,
            bool useImplicitTls,
            RemoteCertificateValidationCallback? validationCallback);

        /// <summary>
        ///     Upgrades the current connection to TLS (STARTTLS / STLS).
        /// </summary>
        /// <param name="host">The server hostname, used for certificate validation.</param>
        /// <param name="validationCallback">
        ///     Optional certificate validation callback, or null to use the
        ///     platform default.
        /// </param>
        void UpgradeToSsl(string host, RemoteCertificateValidationCallback? validationCallback);

        /// <summary>
        ///     Writes a range of bytes to the transport.
        /// </summary>
        /// <param name="buffer">The byte data to process.</param>
        /// <param name="offset">The offset within the data.</param>
        /// <param name="count">The count value.</param>
        void Write(byte[] buffer, int offset, int count);

        /// <summary>
        ///     Writes all bytes in the buffer to the transport.
        /// </summary>
        /// <param name="buffer">The byte data to process.</param>
        void Write(byte[] buffer);

        /// <summary>
        ///     Reads one CRLF-terminated line from the transport.
        /// </summary>
        /// <returns>
        ///     The line content (without the trailing CRLF) as bytes, or null
        ///     if the connection was closed and no data remains.
        /// </returns>
        byte[]? ReadLine();

        /// <summary>
        ///     Reads exactly <paramref name="count"/> bytes from the transport.
        ///     Used by IMAP for literal <c>{N}</c> data blocks.
        /// </summary>
        /// <param name="count">The number of bytes to read.</param>
        /// <returns>The bytes read.</returns>
        byte[] ReadBytes(int count);

        /// <summary>
        ///     Flushes any buffered write data.
        /// </summary>
        void Flush();

        /// <summary>
        ///     Closes the transport. Safe to call multiple times.
        /// </summary>
        void Close();
    }
}
