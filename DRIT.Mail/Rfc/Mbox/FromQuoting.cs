namespace DRIT.Mail.Rfc.Mbox
{
    using System;
    using System.IO;

    /// <summary>
    ///     Provides <c>mboxrd</c> From-quoting and unquoting for MBOX body lines.
    ///     Per the mboxrd convention, any body line matching <c>&gt;*From </c>
    ///     (zero or more <c>&gt;</c> followed by <c>From </c>) is quoted by
    ///     prepending one <c>&gt;</c>; unquoting strips exactly one leading
    ///     <c>&gt;</c> from lines matching <c>&gt;*From </c> (one or more
    ///     <c>&gt;</c> followed by <c>From </c>).
    /// </summary>
    internal static class FromQuoting
    {
        private static readonly byte[] CrLf = { 0x0D, 0x0A };

        internal static byte[] Quote(byte[] messageBytes)
        {
            if (messageBytes == null)
            {
                throw new ArgumentNullException(nameof(messageBytes));
            }

            if (messageBytes.Length == 0)
            {
                return messageBytes;
            }

            using var input = new MemoryStream(messageBytes);
            using var output = new MemoryStream(messageBytes.Length + 64);

            while (true)
            {
                byte[]? currentLine = ReadLine(input);
                if (currentLine == null)
                {
                    break;
                }

                if (MatchesFromStarSpace(currentLine))
                {
                    output.WriteByte((byte)'>');
                }

                if (currentLine.Length > 0)
                {
                    output.Write(currentLine, 0, currentLine.Length);
                }

                output.Write(CrLf, 0, CrLf.Length);
            }

            return output.ToArray();
        }

        internal static byte[] Unquote(byte[] messageBytes)
        {
            if (messageBytes == null)
            {
                throw new ArgumentNullException(nameof(messageBytes));
            }

            if (messageBytes.Length == 0)
            {
                return messageBytes;
            }

            using var input = new MemoryStream(messageBytes);
            using var output = new MemoryStream(messageBytes.Length);

            while (true)
            {
                byte[]? currentLine = ReadLine(input);
                if (currentLine == null)
                {
                    break;
                }

                if (IsMboxrdQuoted(currentLine))
                {
                    output.Write(currentLine, 1, currentLine.Length - 1);
                }
                else
                {
                    if (currentLine.Length > 0)
                    {
                        output.Write(currentLine, 0, currentLine.Length);
                    }
                }

                output.Write(CrLf, 0, CrLf.Length);
            }

            return output.ToArray();
        }

        internal static bool MatchesFromStarSpace(byte[] line)
        {
            int i = 0;
            while (i < line.Length && line[i] == (byte)'>')
            {
                i++;
            }

            return i + 5 <= line.Length &&
                line[i] == (byte)'F' &&
                line[i + 1] == (byte)'r' &&
                line[i + 2] == (byte)'o' &&
                line[i + 3] == (byte)'m' &&
                line[i + 4] == (byte)' ';
        }

        internal static bool IsMboxrdQuoted(byte[] line)
        {
            return line.Length > 0 && line[0] == (byte)'>' && MatchesFromStarSpace(line);
        }

        private static byte[]? ReadLine(MemoryStream stream)
        {
            using var ms = new MemoryStream();
            bool any = false;

            while (true)
            {
                int b = stream.ReadByte();
                if (b == -1)
                {
                    return any ? ms.ToArray() : null;
                }

                any = true;

                if (b == '\r')
                {
                    int next = stream.ReadByte();
                    if (next == '\n')
                    {
                        return ms.ToArray();
                    }

                    if (next != -1)
                    {
                        ms.WriteByte((byte)b);
                        ms.WriteByte((byte)next);
                    }
                    else
                    {
                        return ms.ToArray();
                    }

                    continue;
                }

                if (b == '\n')
                {
                    return ms.ToArray();
                }

                ms.WriteByte((byte)b);
            }
        }
    }
}