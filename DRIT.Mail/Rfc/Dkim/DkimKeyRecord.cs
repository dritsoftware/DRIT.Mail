namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     A parsed DKIM key record from DNS (RFC 6376 §3.6.1). The record is stored
    ///     as a TXT record at <c>&lt;selector&gt;._domainkey.&lt;domain&gt;</c> and
    ///     contains tag-value pairs describing the public key and its constraints.
    /// </summary>
    public sealed class DkimKeyRecord
    {
        private static readonly char[] Semicolon = new[] { ';' };
        private static readonly char[] Colon = new[] { ':' };

        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimKeyRecord"/> class.
        /// </summary>
        public DkimKeyRecord(
            string? version,
            string keyType,
            string? publicKey,
            IReadOnlyList<string> hashAlgorithms,
            string serviceType,
            IReadOnlyList<string> flags,
            string? notes)
        {
            this.Version = version;
            this.KeyType = keyType;
            this.PublicKey = publicKey;
            this.HashAlgorithms = hashAlgorithms;
            this.ServiceType = serviceType;
            this.Flags = flags;
            this.Notes = notes;
        }

        /// <summary>
        ///     Gets the version tag (v=). Should be "DKIM1" if present. Defaults to "DKIM1".
        /// </summary>
        public string? Version { get; }

        /// <summary>
        ///     Gets the key type (k=). Defaults to "rsa".
        /// </summary>
        public string KeyType { get; }

        /// <summary>
        ///     Gets the public key data (p=, base64-encoded DER RSAPublicKey). Empty string
        ///     means the key has been revoked. Null if the tag is absent.
        /// </summary>
        public string? PublicKey { get; }

        /// <summary>
        ///     Gets the acceptable hash algorithms (h=), or empty if not specified.
        /// </summary>
        public IReadOnlyList<string> HashAlgorithms { get; }

        /// <summary>
        ///     Gets the service type (s=). Defaults to "email".
        /// </summary>
        public string ServiceType { get; }

        /// <summary>
        ///     Gets the flags (t=), or empty if not specified. Common values: "y" (testing),
        ///     "s" (no subdomains).
        /// </summary>
        public IReadOnlyList<string> Flags { get; }

        /// <summary>
        ///     Gets the notes (n=), or null if absent.
        /// </summary>
        public string? Notes { get; }

        /// <summary>
        ///     Gets a value indicating whether the key has been revoked (p= is empty or absent).
        /// </summary>
        public bool IsRevoked => this.PublicKey == null || this.PublicKey.Length == 0;

        /// <summary>
        ///     Gets a value indicating whether the key is in testing mode (t= contains "y").
        /// </summary>
        public bool IsTesting => this.HasFlag("y");

        /// <summary>
        ///     Gets a value indicating whether the key must not be used for subdomains
        ///     (t= contains "s").
        /// </summary>
        public bool NoSubdomains => this.HasFlag("s");

        /// <summary>
        ///     Parses a DKIM key record (the full TXT record value).
        /// </summary>
        /// <param name="record">The key record text.</param>
        /// <returns>The parsed <see cref="DkimKeyRecord"/>.</returns>
        /// <exception cref="DkimException">
        ///     Thrown if the record is malformed.
        /// </exception>
        public static DkimKeyRecord Parse(string record)
        {
            if (record == null)
            {
                throw new ArgumentNullException(nameof(record));
            }

            var tags = new Dictionary<string, string>(StringComparer.Ordinal);

            string[] parts = record.Split(Semicolon, StringSplitOptions.None);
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
                    continue;
                }

                string name = trimmed.Substring(0, eq).Trim();
                string value = trimmed.Substring(eq + 1).Trim();

                if (name.Length > 0)
                {
                    tags[name] = value;
                }
            }

            string? version = GetTag(tags, "v");
            if (version != null && !string.Equals(version, "DKIM1", StringComparison.OrdinalIgnoreCase))
            {
                throw new DkimException("DKIM key record version must be DKIM1, got: " + version);
            }

            string keyType = GetTag(tags, "k") ?? "rsa";
            string? publicKey = GetTag(tags, "p");

            string? hValue = GetTag(tags, "h");
            IReadOnlyList<string> hashAlgorithms = hValue != null && hValue.Length > 0
                ? hValue.Split(Colon)
                : Array.Empty<string>();

            string serviceType = GetTag(tags, "s") ?? "email";

            string? tValue = GetTag(tags, "t");
            IReadOnlyList<string> flags = tValue != null && tValue.Length > 0
                ? tValue.Split(Colon)
                : Array.Empty<string>();

            string? notes = GetTag(tags, "n");

            return new DkimKeyRecord(version, keyType, publicKey, hashAlgorithms, serviceType, flags, notes);
        }

        private static string? GetTag(Dictionary<string, string> tags, string name)
        {
            tags.TryGetValue(name, out string? value);
            return value;
        }

        private bool HasFlag(string flag)
        {
            foreach (string f in this.Flags)
            {
                if (string.Equals(f, flag, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
