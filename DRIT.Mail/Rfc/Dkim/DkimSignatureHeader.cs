namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;

    /// <summary>
    ///     A parsed DKIM-Signature header (RFC 6376 §3.5). The header value is a
    ///     semicolon-separated list of tag=value pairs. Tags are short alphanumeric
    ///     strings. Whitespace is allowed around semicolons and equals signs.
    /// </summary>
    public sealed class DkimSignatureHeader
    {
        private static readonly char[] Semicolon = new[] { ';' };
        private static readonly char[] Colon = new[] { ':' };
        private static readonly char[] Pipe = new[] { '|' };

        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimSignatureHeader"/> class
        ///     with the specified tag values.
        /// </summary>
        public DkimSignatureHeader(
            int version,
            DkimSigningAlgorithm algorithm,
            string? signature,
            string? bodyHash,
            DkimCanonicalizationMode headerCanonicalization,
            DkimCanonicalizationMode bodyCanonicalization,
            string domain,
            IReadOnlyList<string> signedHeaders,
            string? identity,
            long? bodyLength,
            string queryMethod,
            string selector,
            DateTimeOffset? timestamp,
            DateTimeOffset? expiration,
            IReadOnlyList<string> copiedHeaders)
        {
            this.Version = version;
            this.Algorithm = algorithm;
            this.Signature = signature;
            this.BodyHash = bodyHash;
            this.HeaderCanonicalization = headerCanonicalization;
            this.BodyCanonicalization = bodyCanonicalization;
            this.Domain = domain;
            this.SignedHeaders = signedHeaders;
            this.Identity = identity;
            this.BodyLength = bodyLength;
            this.QueryMethod = queryMethod;
            this.Selector = selector;
            this.Timestamp = timestamp;
            this.Expiration = expiration;
            this.CopiedHeaders = copiedHeaders;
        }

        /// <summary>
        ///     Gets the version tag (v=). MUST be 1.
        /// </summary>
        public int Version { get; }

        /// <summary>
        ///     Gets the signing algorithm (a=).
        /// </summary>
        public DkimSigningAlgorithm Algorithm { get; }

        /// <summary>
        ///     Gets the signature data (b=, base64), or null if absent.
        /// </summary>
        public string? Signature { get; }

        /// <summary>
        ///     Gets the body hash (bh=, base64), or null if absent.
        /// </summary>
        public string? BodyHash { get; }

        /// <summary>
        ///     Gets the header canonicalization mode (c=, first part).
        /// </summary>
        public DkimCanonicalizationMode HeaderCanonicalization { get; }

        /// <summary>
        ///     Gets the body canonicalization mode (c=, second part).
        /// </summary>
        public DkimCanonicalizationMode BodyCanonicalization { get; }

        /// <summary>
        ///     Gets the signing domain (d=).
        /// </summary>
        public string Domain { get; }

        /// <summary>
        ///     Gets the signed header fields (h=), colon-separated list.
        /// </summary>
        public IReadOnlyList<string> SignedHeaders { get; }

        /// <summary>
        ///     Gets the signer identity (i=), or null if absent.
        /// </summary>
        public string? Identity { get; }

        /// <summary>
        ///     Gets the body length count (l=), or null if not present.
        /// </summary>
        public long? BodyLength { get; }

        /// <summary>
        ///     Gets the query method (q=). Defaults to "dns/txt".
        /// </summary>
        public string QueryMethod { get; }

        /// <summary>
        ///     Gets the selector (s=).
        /// </summary>
        public string Selector { get; }

        /// <summary>
        ///     Gets the signature timestamp (t=), or null if absent.
        /// </summary>
        public DateTimeOffset? Timestamp { get; }

        /// <summary>
        ///     Gets the signature expiration (x=), or null if absent.
        /// </summary>
        public DateTimeOffset? Expiration { get; }

        /// <summary>
        ///     Gets the copied header fields (z=), pipe-separated list, or empty if absent.
        /// </summary>
        public IReadOnlyList<string> CopiedHeaders { get; }

        /// <summary>
        ///     Parses a DKIM-Signature header value (the part after "DKIM-Signature:").
        /// </summary>
        /// <param name="headerValue">The header value, possibly folded.</param>
        /// <returns>The parsed <see cref="DkimSignatureHeader"/>.</returns>
        /// <exception cref="DkimException">
        ///     Thrown if the header is malformed or a required tag is missing.
        /// </exception>
        public static DkimSignatureHeader Parse(string headerValue)
        {
            if (headerValue == null)
            {
                throw new ArgumentNullException(nameof(headerValue));
            }

            var tags = ParseTags(headerValue);

            int version = GetRequiredInt32(tags, "v");
            if (version != 1)
            {
                throw new DkimException("DKIM version must be 1, got: " + version);
            }

            DkimSigningAlgorithm algorithm = ParseAlgorithm(GetRequiredTag(tags, "a"));

            (DkimCanonicalizationMode headerCanon, DkimCanonicalizationMode bodyCanon) = ParseCanonicalization(GetTag(tags, "c"));

            string domain = GetRequiredTag(tags, "d");
            string selector = GetRequiredTag(tags, "s");

            string hValue = GetRequiredTag(tags, "h");
            IReadOnlyList<string> signedHeaders = ParseHeaderList(hValue);

            string? signature = GetTag(tags, "b");
            string? bodyHash = GetTag(tags, "bh");

            string? identity = GetTag(tags, "i");
            long? bodyLength = GetOptionalInt64(tags, "l");
            string queryMethod = GetTag(tags, "q") ?? "dns/txt";
            DateTimeOffset? timestamp = GetOptionalDateTime(tags, "t");
            DateTimeOffset? expiration = GetOptionalDateTime(tags, "x");

            string? zValue = GetTag(tags, "z");
            IReadOnlyList<string> copiedHeaders = zValue != null
                ? ParseCopiedHeaders(zValue)
                : Array.Empty<string>();

            return new DkimSignatureHeader(
                version,
                algorithm,
                signature,
                bodyHash,
                headerCanon,
                bodyCanon,
                domain,
                signedHeaders,
                identity,
                bodyLength,
                queryMethod,
                selector,
                timestamp,
                expiration,
                copiedHeaders);
        }

        /// <summary>
        ///     Serializes this header back to tag-value form (unfolded, single line,
        ///     without the "DKIM-Signature:" prefix). Tags are emitted in a conventional
        ///     order. The b= tag is included only if <see cref="Signature"/> is non-null.
        /// </summary>
        public override string ToString()
        {
            return this.ToString(includeSignature: true);
        }

        /// <summary>
        ///     Serializes this header to tag-value form. When
        ///     <paramref name="includeSignature"/> is false, the b= tag is emitted with
        ///     an empty value (used during signing and verification).
        /// </summary>
        /// <param name="includeSignature">The include signature used by the operation.</param>
        public string ToString(bool includeSignature)
        {
            var sb = new StringBuilder();
            sb.Append("v=").Append(this.Version);
            sb.Append("; a=").Append(FormatAlgorithm(this.Algorithm));
            sb.Append("; c=").Append(FormatCanonicalization(this.HeaderCanonicalization, this.BodyCanonicalization));
            sb.Append("; d=").Append(this.Domain);
            sb.Append("; s=").Append(this.Selector);

            if (this.Identity != null)
            {
                sb.Append("; i=").Append(this.Identity);
            }

            if (this.Timestamp.HasValue)
            {
                sb.Append("; t=").Append(ToUnixSeconds(this.Timestamp.Value));
            }

            if (this.Expiration.HasValue)
            {
                sb.Append("; x=").Append(ToUnixSeconds(this.Expiration.Value));
            }

            if (this.BodyLength.HasValue)
            {
                sb.Append("; l=").Append(this.BodyLength.Value.ToString(CultureInfo.InvariantCulture));
            }

            sb.Append("; q=").Append(this.QueryMethod);
            sb.Append("; h=").Append(string.Join(":", this.SignedHeaders));

            if (this.CopiedHeaders.Count > 0)
            {
                sb.Append("; z=").Append(string.Join("|", this.CopiedHeaders));
            }

            if (this.BodyHash != null)
            {
                sb.Append("; bh=").Append(this.BodyHash);
            }

            if (includeSignature && this.Signature != null)
            {
                sb.Append("; b=").Append(this.Signature);
            }
            else
            {
                sb.Append("; b=");
            }

            return sb.ToString();
        }

        private static Dictionary<string, string> ParseTags(string headerValue)
        {
            string unfolded = UnfoldHeaderValue(headerValue);
            var tags = new Dictionary<string, string>(StringComparer.Ordinal);

            string[] parts = unfolded.Split(Semicolon, StringSplitOptions.None);
            foreach (string part in parts)
            {
                string trimmed = part.Trim();
                if (trimmed.Length == 0)
                {
                    continue;
                }

                int eq = trimmed.IndexOf('=');
                if (eq < 0)
                {
                    throw new DkimException("DKIM tag is missing '=': " + trimmed);
                }

                string name = trimmed.Substring(0, eq).Trim();
                string value = trimmed.Substring(eq + 1).Trim();

                if (name.Length == 0)
                {
                    throw new DkimException("DKIM tag name is empty.");
                }

                tags[name] = value;
            }

            return tags;
        }

        private static string UnfoldHeaderValue(string value)
        {
            var sb = new StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (c == '\r' && i + 1 < value.Length && value[i + 1] == '\n')
                {
                    i++;
                    if (i + 1 < value.Length && (value[i + 1] == ' ' || value[i + 1] == '\t'))
                    {
                        i++;
                        sb.Append(value[i]);
                    }

                    continue;
                }

                if (c == '\n')
                {
                    if (i + 1 < value.Length && (value[i + 1] == ' ' || value[i + 1] == '\t'))
                    {
                        i++;
                        sb.Append(value[i]);
                    }

                    continue;
                }

                sb.Append(c);
            }

            return sb.ToString();
        }

        private static string GetRequiredTag(Dictionary<string, string> tags, string name)
        {
            if (!tags.TryGetValue(name, out string? value) || value == null || value.Length == 0)
            {
                throw new DkimException("Required DKIM tag is missing or empty: " + name);
            }

            return value;
        }

        private static string? GetTag(Dictionary<string, string> tags, string name)
        {
            tags.TryGetValue(name, out string? value);
            return value;
        }

        private static int GetRequiredInt32(Dictionary<string, string> tags, string name)
        {
            string value = GetRequiredTag(tags, name);
            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
            {
                throw new DkimException("DKIM tag " + name + " is not a valid integer: " + value);
            }

            return result;
        }

        private static long? GetOptionalInt64(Dictionary<string, string> tags, string name)
        {
            if (!tags.TryGetValue(name, out string? value) || value == null || value.Length == 0)
            {
                return null;
            }

            if (!long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long result))
            {
                throw new DkimException("DKIM tag " + name + " is not a valid integer: " + value);
            }

            return result;
        }

        private static DateTimeOffset? GetOptionalDateTime(Dictionary<string, string> tags, string name)
        {
            if (!tags.TryGetValue(name, out string? value) || value == null || value.Length == 0)
            {
                return null;
            }

            if (!long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long seconds))
            {
                throw new DkimException("DKIM tag " + name + " is not a valid Unix timestamp: " + value);
            }

            return DateTimeOffset.FromUnixTimeSeconds(seconds);
        }

        private static DkimSigningAlgorithm ParseAlgorithm(string value)
        {
            switch (value)
            {
                case "rsa-sha256":
                    return DkimSigningAlgorithm.RsaSha256;
                case "rsa-sha1":
                    return DkimSigningAlgorithm.RsaSha1;
                default:
                    throw new DkimException("Unsupported DKIM algorithm: " + value);
            }
        }

        private static string FormatAlgorithm(DkimSigningAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case DkimSigningAlgorithm.RsaSha256:
                    return "rsa-sha256";
                case DkimSigningAlgorithm.RsaSha1:
                    return "rsa-sha1";
                default:
                    throw new DkimException("Unknown DKIM algorithm: " + algorithm);
            }
        }

        private static (DkimCanonicalizationMode, DkimCanonicalizationMode) ParseCanonicalization(string? value)
        {
            if (value == null || value.Length == 0)
            {
                return (DkimCanonicalizationMode.Simple, DkimCanonicalizationMode.Simple);
            }

            string[] parts = value.Split('/');
            DkimCanonicalizationMode header = ParseCanonicalizationMode(parts[0]);
            DkimCanonicalizationMode body = parts.Length > 1
                ? ParseCanonicalizationMode(parts[1])
                : DkimCanonicalizationMode.Simple;
            return (header, body);
        }

        private static DkimCanonicalizationMode ParseCanonicalizationMode(string value)
        {
            switch (value)
            {
                case "simple":
                    return DkimCanonicalizationMode.Simple;
                case "relaxed":
                    return DkimCanonicalizationMode.Relaxed;
                default:
                    throw new DkimException("Unsupported DKIM canonicalization: " + value);
            }
        }

        private static string FormatCanonicalization(DkimCanonicalizationMode header, DkimCanonicalizationMode body)
        {
            return FormatMode(header) + "/" + FormatMode(body);
        }

        private static string FormatMode(DkimCanonicalizationMode mode)
        {
            switch (mode)
            {
                case DkimCanonicalizationMode.Simple:
                    return "simple";
                case DkimCanonicalizationMode.Relaxed:
                    return "relaxed";
                default:
                    throw new DkimException("Unknown DKIM canonicalization mode: " + mode);
            }
        }

        private static IReadOnlyList<string> ParseHeaderList(string value)
        {
            string[] parts = value.Split(Colon, StringSplitOptions.None);
            var result = new List<string>(parts.Length);
            foreach (string p in parts)
            {
                string trimmed = p.Trim();
                if (trimmed.Length > 0)
                {
                    result.Add(trimmed);
                }
            }

            return result;
        }

        private static IReadOnlyList<string> ParseCopiedHeaders(string value)
        {
            string[] parts = value.Split(Pipe, StringSplitOptions.None);
            var result = new List<string>(parts.Length);
            foreach (string p in parts)
            {
                if (p.Length > 0)
                {
                    result.Add(p);
                }
            }

            return result;
        }

        private static long ToUnixSeconds(DateTimeOffset value)
        {
            return value.ToUnixTimeSeconds();
        }
    }
}
