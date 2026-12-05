namespace DRIT.Mail.Rfc.Mime.Writing
{
    using System;
    using System.Text;

    /// <summary>
    ///     Writes multipart MIME bodies, including boundary delimiters and child entities
    ///     (RFC 2046 §5.1.1).
    /// </summary>
    public static class MultipartWriter
    {
        /// <summary>
        ///     Writes a multipart entity to the specified <see cref="StringBuilder"/>.
        /// </summary>
        /// <param name="sb">Specifies the sb value.</param>
        /// <param name="multipart">Specifies the multipart value.</param>
        public static void Write(StringBuilder sb, Multipart multipart)
        {
            if (sb == null)
            {
                throw new ArgumentNullException(nameof(sb));
            }

            if (multipart == null)
            {
                throw new ArgumentNullException(nameof(multipart));
            }

            string boundary = multipart.Boundary;

            foreach (var part in multipart.Parts)
            {
                sb.Append("\r\n--").Append(boundary).Append("\r\n");
                MimeWriter.WriteEntity(sb, part);
            }

            sb.Append("\r\n--").Append(boundary).Append("--\r\n");
        }
    }
}
