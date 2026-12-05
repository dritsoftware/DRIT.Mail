namespace DRIT.Mail.Rfc.Crypto.Asn1
{
    using System;
    using System.Text;

    /// <summary>
    ///     Encodes and decodes ASN.1 OBJECT IDENTIFIER values (X.690 §8.19). The first two
    ///     arcs are encoded as <c>40 * arc1 + arc2</c>; subsequent arcs use base-128 with
    ///     the high bit set on all but the last byte.
    /// </summary>
    internal static class OidEncoder
    {
        /// <summary>
        ///     Encodes a dotted-decimal OID string to its DER content bytes.
        /// </summary>
        /// <param name="oid">The oid identifier.</param>
        public static byte[] Encode(string oid)
        {
            if (oid == null)
            {
                throw new ArgumentNullException(nameof(oid));
            }

            string[] parts = oid.Split('.');
            if (parts.Length < 2)
            {
                throw new AsnException("OID must have at least two arcs.");
            }

            var arcs = new long[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!long.TryParse(parts[i], out long arc) || arc < 0)
                {
                    throw new AsnException("OID arc is not a non-negative integer: " + parts[i]);
                }

                arcs[i] = arc;
            }

            if (arcs[0] > 2 || (arcs[0] < 2 && arcs[1] >= 40))
            {
                throw new AsnException("OID first two arcs are out of range.");
            }

            long first = 40 * arcs[0] + arcs[1];

            var bytes = new StringBuilder();
            AppendBase128(bytes, first);
            for (int i = 2; i < arcs.Length; i++)
            {
                AppendBase128(bytes, arcs[i]);
            }

            return ToBytes(bytes);
        }

        /// <summary>
        ///     Decodes DER content bytes of an OBJECT IDENTIFIER to a dotted-decimal string.
        /// </summary>
        /// <param name="content">Specifies the content value.</param>
        public static string Decode(byte[] content)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            if (content.Length == 0)
            {
                throw new AsnException("OID content is empty.");
            }

            var sb = new StringBuilder();

            int first = content[0];
            int arc1;
            int arc2;
            if (first < 40)
            {
                arc1 = 0;
                arc2 = first;
            }
            else if (first < 80)
            {
                arc1 = 1;
                arc2 = first - 40;
            }
            else
            {
                arc1 = 2;
                arc2 = first - 80;
            }

            sb.Append(arc1).Append('.').Append(arc2);

            int i = 1;
            while (i < content.Length)
            {
                long arc = 0;
                bool more;
                do
                {
                    if (i >= content.Length)
                    {
                        throw new AsnException("Truncated OID arc.");
                    }

                    byte b = content[i++];
                    arc = (arc << 7) | (long)(b & 0x7F);
                    more = (b & 0x80) != 0;
                }
                while (more);

                sb.Append('.').Append(arc);
            }

            return sb.ToString();
        }

        private static void AppendBase128(StringBuilder sb, long value)
        {
            if (value == 0)
            {
                sb.Append((char)0);
                return;
            }

            var tmp = new System.Collections.Generic.List<byte>();
            long remaining = value;
            while (remaining > 0)
            {
                tmp.Add((byte)(remaining & 0x7F));
                remaining >>= 7;
            }

            for (int i = tmp.Count - 1; i >= 0; i--)
            {
                byte b = tmp[i];
                if (i > 0)
                {
                    b |= 0x80;
                }

                sb.Append((char)b);
            }
        }

        private static byte[] ToBytes(StringBuilder sb)
        {
            byte[] result = new byte[sb.Length];
            for (int i = 0; i < sb.Length; i++)
            {
                result[i] = (byte)sb[i];
            }

            return result;
        }
    }
}
