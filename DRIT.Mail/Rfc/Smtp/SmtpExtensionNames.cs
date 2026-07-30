namespace DRIT.Mail.Rfc.Smtp
{
    /// <summary>
    ///     EHLO extension keyword names (RFC 5321 §4.1.1.0, RFC 2920, RFC 3207,
    ///     RFC 4954, RFC 1870, RFC 1652, RFC 6531, RFC 3463).
    /// </summary>
    public static class SmtpExtensionNames
    {
        /// <summary>Pipelining extension (RFC 2920).</summary>
        public const string Pipelining = "PIPELINING";

        /// <summary>STARTTLS extension (RFC 3207).</summary>
        public const string StartTls = "STARTTLS";

        /// <summary>AUTH extension (RFC 4954).</summary>
        public const string Auth = "AUTH";

        /// <summary>SIZE extension (RFC 1870).</summary>
        public const string Size = "SIZE";

        /// <summary>8BITMIME extension (RFC 1652).</summary>
        public const string EightBitMime = "8BITMIME";

        /// <summary>SMTPUTF8 extension (RFC 6531).</summary>
        public const string SmtpUtf8 = "SMTPUTF8";

        /// <summary>ENHANCEDSTATUSCODES extension (RFC 3463).</summary>
        public const string EnhancedStatusCodes = "ENHANCEDSTATUSCODES";

        /// <summary>HELP extension (RFC 5321 §4.1.1.8).</summary>
        public const string Help = "HELP";

        /// <summary>ETRN extension (RFC 1985).</summary>
        public const string Etrn = "ETRN";
    }
}