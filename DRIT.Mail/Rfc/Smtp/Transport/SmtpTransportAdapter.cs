namespace DRIT.Mail.Rfc.Smtp.Transport
{
    using System;
    using System.Net.Security;

    using DRIT.Mail.Rfc.Net.Transport;

    /// <summary>
    ///     Wraps an <see cref="ITextProtocolTransport"/> and converts
    ///     <see cref="TextProtocolException"/> /
    ///     <see cref="TextProtocolTimeoutException"/> thrown by the wire layer
    ///     into the SMTP exception hierarchy
    ///     (<see cref="SmtpException"/> / <see cref="SmtpTimeoutException"/>).
    ///     This keeps the SMTP public exception surface stable while sharing
    ///     the underlying <see cref="TextProtocolTransport"/> with POP3/IMAP.
    /// </summary>
    internal sealed class SmtpTransportAdapter : ISmtpTransport
    {
        private readonly ITextProtocolTransport inner;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpTransportAdapter"/> class.
        /// </summary>
        /// <param name="inner">Specifies the inner value.</param>
        public SmtpTransportAdapter(ITextProtocolTransport inner)
        {
            this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        /// <summary>
        ///     Gets the underlying transport (for direct disposal by the client).
        /// </summary>
        public ITextProtocolTransport Inner => this.inner;

        /// <summary>
        ///     Gets a value indicating whether the transport is connected.
        /// </summary>
        public bool IsConnected => this.inner.IsConnected;

        /// <summary>
        ///     Gets a value indicating whether the transport is encrypted (TLS).
        /// </summary>
        public bool IsEncrypted => this.inner.IsEncrypted;

        /// <summary>
        ///     Connects to the specified host and port.
        /// </summary>
        /// <param name="host">Specifies the host value.</param>
        /// <param name="port">Specifies the port value.</param>
        /// <param name="timeout">Specifies the timeout value.</param>
        public void Connect(string host, int port, TimeSpan timeout)
        {
            try
            {
                this.inner.Connect(host, port, timeout);
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new SmtpTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new SmtpException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Connects to the specified host and port, optionally using
        ///     implicit TLS.
        /// </summary>
        public void Connect(
            string host,
            int port,
            TimeSpan timeout,
            bool useImplicitTls,
            RemoteCertificateValidationCallback? validationCallback)
        {
            try
            {
                this.inner.Connect(host, port, timeout, useImplicitTls, validationCallback);
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new SmtpTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new SmtpException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Upgrades the current connection to TLS.
        /// </summary>
        /// <param name="host">Specifies the host value.</param>
        /// <param name="validationCallback">The validation callback used by the operation.</param>
        public void UpgradeToSsl(string host, RemoteCertificateValidationCallback? validationCallback)
        {
            try
            {
                this.inner.UpgradeToSsl(host, validationCallback);
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new SmtpTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new SmtpException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Writes a range of bytes to the transport.
        /// </summary>
        /// <param name="buffer">The byte data to process.</param>
        /// <param name="offset">The offset within the data.</param>
        /// <param name="count">The count value.</param>
        public void Write(byte[] buffer, int offset, int count)
        {
            try
            {
                this.inner.Write(buffer, offset, count);
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new SmtpTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new SmtpException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Writes all bytes in the buffer to the transport.
        /// </summary>
        /// <param name="buffer">The byte data to process.</param>
        public void Write(byte[] buffer)
        {
            try
            {
                this.inner.Write(buffer);
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new SmtpTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new SmtpException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Reads one CRLF-terminated line from the transport.
        /// </summary>
        public byte[]? ReadLine()
        {
            try
            {
                return this.inner.ReadLine();
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new SmtpTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new SmtpException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Reads exactly <paramref name="count"/> bytes from the transport.
        /// </summary>
        /// <param name="count">The count value.</param>
        public byte[] ReadBytes(int count)
        {
            try
            {
                return this.inner.ReadBytes(count);
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new SmtpTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new SmtpException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Flushes any buffered write data.
        /// </summary>
        public void Flush()
        {
            try
            {
                this.inner.Flush();
            }
            catch (TextProtocolTimeoutException ex)
            {
                throw new SmtpTimeoutException(ex.Message, ex);
            }
            catch (TextProtocolException ex)
            {
                throw new SmtpException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Closes the transport. Safe to call multiple times.
        /// </summary>
        public void Close()
        {
            this.inner.Close();
        }

        /// <summary>
        ///     Disposes the transport.
        /// </summary>
        public void Dispose()
        {
            this.inner.Dispose();
        }
    }
}
