namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Collections.Generic;
    using SystemText = System.Text.Encoding;

    using DRIT.Mail.Rfc.Net.Transport;

    /// <summary>
    ///     Sends tagged IMAP commands through a transport. Manages the
    ///     monotonically increasing tag counter (<c>A1</c>, <c>A2</c>, …).
    ///     Handles literal <c>{N}</c> continuation exchanges: when the command
    ///     text contains a literal marker, the sender writes <c>{N}\r\n</c>,
    ///     waits for the <c>+</c> continuation, then writes the literal bytes.
    /// </summary>
    internal sealed class ImapCommandSender
    {
        private readonly ITextProtocolTransport transport;
        private int tagCounter;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapCommandSender"/> class.
        /// </summary>
        public ImapCommandSender(ITextProtocolTransport transport)
        {
            this.transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <summary>
        ///     Sends a command and returns the assigned tag.
        /// </summary>
        /// <param name="command">The command to send.</param>
        /// <returns>The tag assigned to this command (e.g. <c>A1</c>).</returns>
        public string Send(ImapCommand command)
        {
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            string tag = "A" + System.Threading.Interlocked.Increment(ref this.tagCounter);
            string fullText = tag + " " + command.Text;

            if (command.Literals.Count == 0)
            {
                this.WriteLine(fullText);
                return tag;
            }

            this.SendWithLiterals(fullText, command.Literals);
            return tag;
        }

        private void SendWithLiterals(string text, IReadOnlyList<byte[]> literals)
        {
            int literalIndex = 0;
            int pos = 0;

            while (true)
            {
                int bracePos = text.IndexOf('{', pos);
                if (bracePos < 0)
                {
                    this.WriteLine(text.Substring(pos));
                    break;
                }

                this.WriteRaw(text.Substring(pos, bracePos - pos));

                int closeBrace = text.IndexOf('}', bracePos);
                if (closeBrace < 0)
                {
                    throw new ImapProtocolException(
                        "Malformed command text: '{' without closing '}'.");
                }

                string markerContent = text.Substring(bracePos + 1, closeBrace - bracePos - 1);
                if (markerContent.Length > 0 && markerContent[markerContent.Length - 1] == '+')
                {
                    markerContent = markerContent.Substring(0, markerContent.Length - 1);
                }

                int n;
                if (!int.TryParse(markerContent, out n))
                {
                    throw new ImapProtocolException(
                        "Malformed literal marker: {" + markerContent + "}");
                }

                this.WriteRaw("{" + n + "}\r\n");
                this.transport.Flush();

                ImapResponseReader.ReadContinuation(this.transport);

                if (literalIndex >= literals.Count)
                {
                    throw new ImapProtocolException(
                        "Command has fewer literal values than markers.");
                }

                this.transport.Write(literals[literalIndex]);
                literalIndex++;
                pos = closeBrace + 1;
            }
        }

        private void WriteLine(string line)
        {
            this.WriteRaw(line + "\r\n");
            this.transport.Flush();
        }

        private void WriteRaw(string text)
        {
            byte[] bytes = SystemText.ASCII.GetBytes(text);
            this.transport.Write(bytes);
        }
    }
}