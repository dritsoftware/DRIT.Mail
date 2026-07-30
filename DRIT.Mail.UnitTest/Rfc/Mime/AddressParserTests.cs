namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AddressParserTests
    {
        [TestMethod]
        public void ParseBareAddress()
        {
            var list = Parsing.AddressParser.Parse("user@example.com");
            Assert.AreEqual(1, list.Count);
            var mailbox = list.Mailboxes[0];
            Assert.AreEqual("user@example.com", mailbox.Address);
            Assert.IsNull(mailbox.Name);
        }

        [TestMethod]
        public void ParseDisplayNameWithAngleBrackets()
        {
            var list = Parsing.AddressParser.Parse("John Doe <john@example.com>");
            Assert.AreEqual(1, list.Count);
            var mailbox = list.Mailboxes[0];
            Assert.AreEqual("john@example.com", mailbox.Address);
            Assert.AreEqual("John Doe", mailbox.Name);
        }

        [TestMethod]
        public void ParseMultipleAddresses()
        {
            var list = Parsing.AddressParser.Parse("alice@example.com, bob@example.com");
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual("alice@example.com", list.Mailboxes[0].Address);
            Assert.AreEqual("bob@example.com", list.Mailboxes[1].Address);
        }

        [TestMethod]
        public void ParseQuotedDisplayName()
        {
            var list = Parsing.AddressParser.Parse("\"Doe, John\" <john@example.com>");
            Assert.AreEqual(1, list.Count);
            var mailbox = list.Mailboxes[0];
            Assert.AreEqual("john@example.com", mailbox.Address);
            Assert.AreEqual("Doe, John", mailbox.Name);
        }

        [TestMethod]
        public void ParseEmptyString()
        {
            var list = Parsing.AddressParser.Parse(string.Empty);
            Assert.AreEqual(0, list.Count);
        }
    }
}