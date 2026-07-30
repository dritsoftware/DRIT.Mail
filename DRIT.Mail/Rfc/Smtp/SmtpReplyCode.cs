namespace DRIT.Mail.Rfc.Smtp
{
    /// <summary>
    ///     Standard SMTP reply code values (RFC 5321 §4.2.2, RFC 4954 §4, RFC 3463).
    /// </summary>
    public static class SmtpReplyCode
    {
        /// <summary>System status, or system help reply.</summary>
        public const int SystemStatus = 211;

        /// <summary>Help message.</summary>
        public const int HelpMessage = 214;

        /// <summary>&lt;domain&gt; Service ready.</summary>
        public const int ServiceReady = 220;

        /// <summary>&lt;domain&gt; Service closing transmission channel.</summary>
        public const int ServiceClosing = 221;

        /// <summary>Authentication successful (RFC 4954).</summary>
        public const int AuthenticationSuccessful = 235;

        /// <summary>Requested mail action okay, completed.</summary>
        public const int Completed = 250;

        /// <summary>User not local; will forward to &lt;forward-path&gt;.</summary>
        public const int UserNotLocalWillForward = 251;

        /// <summary>Cannot verify user, but will accept message and attempt delivery.</summary>
        public const int CannotVerifyWillAccept = 252;

        /// <summary>Start mail input; end with &lt;CRLF&gt;.&lt;CRLF&gt;.</summary>
        public const int StartMailInput = 354;

        /// <summary>&lt;domain&gt; Service not available, closing transmission channel.</summary>
        public const int ServiceNotAvailable = 421;

        /// <summary>Requested mail action not taken: mailbox unavailable.</summary>
        public const int MailboxBusy = 450;

        /// <summary>Requested action aborted: local error in processing.</summary>
        public const int LocalError = 451;

        /// <summary>Requested action not taken: insufficient system storage.</summary>
        public const int InsufficientStorage = 452;

        /// <summary>Syntax error, command unrecognized.</summary>
        public const int SyntaxError = 500;

        /// <summary>Syntax error in parameters or arguments.</summary>
        public const int ParameterSyntaxError = 501;

        /// <summary>Command not implemented.</summary>
        public const int CommandNotImplemented = 502;

        /// <summary>Bad sequence of commands.</summary>
        public const int BadSequence = 503;

        /// <summary>Command parameter not implemented.</summary>
        public const int ParameterNotImplemented = 504;

        /// <summary>Host does not accept mail (RFC 7504).</summary>
        public const int DoesNotAcceptMail = 521;

        /// <summary>Authentication failed (RFC 4954).</summary>
        public const int AuthenticationFailed = 535;

        /// <summary>Requested action not taken: mailbox unavailable.</summary>
        public const int MailboxUnavailable = 550;

        /// <summary>User not local; please try &lt;forward-path&gt;.</summary>
        public const int UserNotLocalTryForward = 551;

        /// <summary>Requested mail action aborted: exceeded storage allocation.</summary>
        public const int ExceededStorage = 552;

        /// <summary>Requested action not taken: mailbox name not allowed.</summary>
        public const int MailboxNameNotAllowed = 553;

        /// <summary>Transaction failed.</summary>
        public const int TransactionFailed = 554;
    }
}