namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Net.UnitTest.Transport;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Literals ({n}) inside the items of a FETCH response: servers send a string as a literal when it has a quote, a
    ///     backslash, 8-bit text or is long. A literal inside ENVELOPE is the value of that string, and a literal inside an
    ///     item that is skipped (BODYSTRUCTURE, an unknown item) must not be taken for the body that follows.
    /// </summary>
    [TestClass]
    public class ImapFetchLiteralTests
    {
        private const string Body = "From: alice@example.com\r\nSubject: the real body\r\n\r\nHello.\r\n";

        private const string Addresses = "((\"Alice\" NIL \"alice\" \"example.com\")) NIL NIL ((NIL NIL \"bob\" \"example.net\")) NIL NIL NIL \"<id@example.com>\"";

        private static string Literal(string text) => "{" + System.Text.Encoding.UTF8.GetByteCount(text) + "}\r\n" + text;

        private static ImapMessageInfo Parse(string response)
        {
            var transport = new InMemoryTextTransport();
            transport.EnqueueResponseBytes(System.Text.Encoding.UTF8.GetBytes(response + "\r\n"));
            ImapResponse parsed = ImapResponseReader.ReadResponse(transport);
            return ImapParser.ParseFetchResponse(parsed.Text, parsed.Literals);
        }

        private static string BodyOf(ImapMessageInfo info)
        {
            Assert.IsNotNull(info.Envelope);
            return info.Envelope!.Subject ?? string.Empty;
        }

        [TestMethod]
        public void EnvelopeSubjectAsLiteral_IsTheSubject()
        {
            ImapMessageInfo info = Parse(
                "* 1 FETCH (UID 7 ENVELOPE (\"Fri, 19 Jul 2026 12:00:00 +0000\" " + Literal("Say \"hi\" \\ ok") + " " + Addresses + "))");

            Assert.AreEqual(7, info.Uid);
            Assert.AreEqual("Say \"hi\" \\ ok", info.Envelope!.Subject);
        }

        [TestMethod]
        public void EnvelopeSubjectAsLiteral_WithUtf8_IsDecoded()
        {
            ImapMessageInfo info = Parse(
                "* 1 FETCH (ENVELOPE (NIL " + Literal("Árvíztűrő tükörfúrógép") + " " + Addresses + "))");

            Assert.AreEqual("Árvíztűrő tükörfúrógép", info.Envelope!.Subject);
        }

        [TestMethod]
        public void EnvelopeLiteral_ThenBody_TheBodyIsTheBody()
        {
            ImapMessageInfo info = Parse(
                "* 1 FETCH (ENVELOPE (NIL " + Literal("a \"quoted\" subject") + " " + Addresses + ") BODY[] " + Literal(Body) + ")");

            Assert.AreEqual("a \"quoted\" subject", info.Envelope!.Subject);
        }

        [TestMethod]
        public void DisplayNameAsLiteral_IsTheName()
        {
            string addresses = "((" + Literal("O'Brien \"Ed\"") + " NIL \"ed\" \"example.com\")) NIL NIL NIL NIL NIL NIL NIL";
            ImapMessageInfo info = Parse("* 1 FETCH (ENVELOPE (NIL \"s\" " + addresses + "))");

            MailboxAddress from = info.Envelope!.From.Mailboxes.Single();
            Assert.AreEqual("ed@example.com", from.Address);
            Assert.AreEqual("O'Brien \"Ed\"", from.Name);
        }

        [TestMethod]
        public void BodyStructureWithALiteral_ThenBody_TheBodyIsNotTheLiteral()
        {
            string structure = "(\"application\" \"pdf\" (\"name\" " + Literal("Ünnepi \"terv\".pdf") + ") NIL NIL \"base64\" 1234 NIL NIL NIL NIL)";
            ImapMessageInfo info = Parse("* 1 FETCH (UID 9 BODYSTRUCTURE " + structure + " BODY[] " + Literal(Body) + ")");

            Assert.AreEqual(9, info.Uid);
            Assert.AreEqual("the real body", BodyOf(info));
        }

        [TestMethod]
        public void UnknownItemWithALiteral_ThenBody_TheBodyIsNotTheLiteral()
        {
            ImapMessageInfo info = Parse("* 1 FETCH (X-GM-LABELS (" + Literal("Work \"2026\"") + " \\Inbox) BODY[] " + Literal(Body) + ")");

            Assert.AreEqual("the real body", BodyOf(info));
        }

        [TestMethod]
        public void BraceInsideAQuotedString_IsNotALiteral()
        {
            ImapMessageInfo info = Parse("* 1 FETCH (ENVELOPE (NIL \"set {3} of\" " + Addresses + ") BODY[] " + Literal(Body) + ")");

            Assert.AreEqual("set {3} of", info.Envelope!.Subject);
        }
    }
}
