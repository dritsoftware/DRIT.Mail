namespace DRIT.Mail.Mapi.UnitTest
{
    using System.Linq;

    using DRIT.Mail.Mapi.API;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MailHeaderCollectionTests
    {
        [TestMethod]
        public void Parse_SimpleHeaders()
        {
            var collection = MailHeaderCollection.Parse(
                "From: a@b.com\r\nTo: c@d.com\r\nSubject: Test\r\n");

            Assert.AreEqual(3, collection.Count);
            Assert.AreEqual("a@b.com", collection.GetValue("From"));
            Assert.AreEqual("c@d.com", collection.GetValue("To"));
            Assert.AreEqual("Test", collection.GetValue("Subject"));
        }

        [TestMethod]
        public void Parse_FoldedHeader_IsUnfolded()
        {
            var collection = MailHeaderCollection.Parse(
                "Subject: This is a\r\n very long\r\n subject\r\n");

            Assert.AreEqual(1, collection.Count);
            Assert.AreEqual("This is a very long subject", collection.GetValue("Subject"));
        }

        [TestMethod]
        public void Parse_EmptyBlock_ReturnsEmptyCollection()
        {
            var collection = MailHeaderCollection.Parse(string.Empty);

            Assert.AreEqual(0, collection.Count);
        }

        [TestMethod]
        public void Parse_NullBlock_ReturnsEmptyCollection()
        {
            var collection = MailHeaderCollection.Parse(null);

            Assert.AreEqual(0, collection.Count);
        }

        [TestMethod]
        public void IndexerByName_IsCaseInsensitive()
        {
            var collection = MailHeaderCollection.Parse("Content-Type: text/plain\r\n");

            Assert.IsNotNull(collection["content-type"]);
            Assert.IsNotNull(collection["CONTENT-TYPE"]);
            Assert.AreEqual("text/plain", collection["Content-Type"].Value);
        }

        [TestMethod]
        public void IndexerByName_NotFound_ReturnsNull()
        {
            var collection = MailHeaderCollection.Parse("Subject: Test\r\n");

            Assert.IsNull(collection["X-Missing"]);
        }

        [TestMethod]
        public void IndexerByIndex_ReturnsValue()
        {
            var collection = MailHeaderCollection.Parse("From: a@b.com\r\nTo: c@d.com\r\n");

            Assert.AreEqual("a@b.com", collection[0]);
            Assert.AreEqual("c@d.com", collection[1]);
        }

        [TestMethod]
        public void Contains_ReturnsTrueForExistingHeader()
        {
            var collection = MailHeaderCollection.Parse("X-Custom: yes\r\n");

            Assert.IsTrue(collection.Contains("X-Custom"));
            Assert.IsTrue(collection.Contains("x-custom"));
            Assert.IsFalse(collection.Contains("X-Missing"));
        }

        [TestMethod]
        public void Add_AddsHeaderAndRebuildsBlock()
        {
            string synced = null;
            var collection = new MailHeaderCollection(v => synced = v);

            collection.Add("X-Custom", "value");

            Assert.AreEqual(1, collection.Count);
            Assert.AreEqual("value", collection.GetValue("X-Custom"));
            Assert.AreEqual("X-Custom: value\r\n", synced);
        }

        [TestMethod]
        public void Remove_RemovesAllMatchingHeaders()
        {
            var collection = MailHeaderCollection.Parse(
                "X-Dup: one\r\nX-Dup: two\r\nSubject: Test\r\n");

            collection.Remove("X-Dup");

            Assert.AreEqual(1, collection.Count);
            Assert.IsFalse(collection.Contains("X-Dup"));
            Assert.AreEqual("Test", collection.GetValue("Subject"));
        }

        [TestMethod]
        public void Set_ReplacesExistingHeader()
        {
            var collection = MailHeaderCollection.Parse("Subject: Old\r\n");

            collection.Set("Subject", "New");

            Assert.AreEqual(1, collection.Count);
            Assert.AreEqual("New", collection.GetValue("Subject"));
        }

        [TestMethod]
        public void Clear_RemovesAllHeaders()
        {
            var collection = MailHeaderCollection.Parse("From: a@b.com\r\nTo: c@d.com\r\n");

            collection.Clear();

            Assert.AreEqual(0, collection.Count);
        }

        [TestMethod]
        public void DecodedValue_DecodesRfc2047EncodedWord()
        {
            var collection = MailHeaderCollection.Parse(
                "Subject: =?utf-8?B?SGVsbG8gV29ybGQ=?=\r\n");

            Assert.AreEqual("=?utf-8?B?SGVsbG8gV29ybGQ=?=", collection.GetValue("Subject"));
            Assert.AreEqual("Hello World", collection.GetDecodedValue("Subject"));
            Assert.AreEqual("Hello World", collection["Subject"].DecodedValue);
        }

        [TestMethod]
        public void ValueSetter_TriggersSyncCallback()
        {
            string synced = null;
            var collection = new MailHeaderCollection(v => synced = v);
            collection.Add("Subject", "Old");

            synced = null;
            collection["Subject"].Value = "New";

            Assert.AreEqual("Subject: New\r\n", synced);
            Assert.AreEqual("New", collection.GetValue("Subject"));
        }

        [TestMethod]
        public void ToHeaderString_RebuildsBlock()
        {
            var collection = new MailHeaderCollection();
            collection.Add("From", "a@b.com");
            collection.Add("Subject", "Test");

            Assert.AreEqual("From: a@b.com\r\nSubject: Test\r\n", collection.ToHeaderString());
        }

        [TestMethod]
        public void GetEnumerator_IteratesAllHeaders()
        {
            var collection = MailHeaderCollection.Parse("From: a@b.com\r\nTo: c@d.com\r\n");

            var names = collection.Select(h => h.Name).ToList();

            CollectionAssert.AreEqual(new[] { "From", "To" }, names);
        }

        [TestMethod]
        public void GetAll_ReturnsAllMatchingHeaders()
        {
            var collection = MailHeaderCollection.Parse(
                "Received: by server1\r\nReceived: from server2\r\nSubject: Test\r\n");

            var received = collection.GetAll("Received");

            Assert.AreEqual(2, received.Count);
            Assert.AreEqual("by server1", received[0].Value);
            Assert.AreEqual("from server2", received[1].Value);
        }

        [TestMethod]
        public void MapiEmailMessage_Headers_LazilyParsesTransportMessageHeaders()
        {
            var message = new MapiEmailMessage();
            message.TransportMessageHeaders = "From: a@b.com\r\nSubject: Test\r\n";

            var headers = message.Headers;

            Assert.AreEqual(2, headers.Count);
            Assert.AreEqual("a@b.com", headers.GetValue("From"));
            Assert.AreEqual("Test", headers.GetValue("Subject"));
        }

        [TestMethod]
        public void MapiEmailMessage_Headers_MutationWritesBackToTransportMessageHeaders()
        {
            var message = new MapiEmailMessage();
            message.TransportMessageHeaders = "From: a@b.com\r\n";

            message.Headers.Add("X-Custom", "yes");

            Assert.IsTrue(message.TransportMessageHeaders.Contains("X-Custom: yes"));
            Assert.IsTrue(message.TransportMessageHeaders.Contains("From: a@b.com"));
        }

        [TestMethod]
        public void MapiEmailMessage_Headers_ValueChangeWritesBack()
        {
            var message = new MapiEmailMessage();
            message.TransportMessageHeaders = "Subject: Old\r\n";

            message.Headers["Subject"].Value = "New";

            Assert.IsTrue(message.TransportMessageHeaders.Contains("Subject: New"));
            Assert.IsFalse(message.TransportMessageHeaders.Contains("Subject: Old"));
        }

        [TestMethod]
        public void MapiEmailMessage_Headers_SetTransportMessageHeadersInvalidatesCache()
        {
            var message = new MapiEmailMessage();
            message.TransportMessageHeaders = "Subject: First\r\n";

            Assert.AreEqual("First", message.Headers.GetValue("Subject"));

            message.TransportMessageHeaders = "Subject: Second\r\n";

            Assert.AreEqual("Second", message.Headers.GetValue("Subject"));
        }

        [TestMethod]
        public void MapiEmailMessage_Headers_NoTransportMessageHeaders_ReturnsEmpty()
        {
            var message = new MapiEmailMessage();

            Assert.AreEqual(0, message.Headers.Count);
        }

        [TestMethod]
        public void EmailMessage_Headers_DelegatesToMapiEmailMessage()
        {
            var mapiMessage = new MapiEmailMessage();
            mapiMessage.TransportMessageHeaders = "From: a@b.com\r\nSubject: Test\r\n";
            var emailMessage = new EmailMessage(mapiMessage);

            var headers = emailMessage.Headers;

            Assert.AreEqual(2, headers.Count);
            Assert.AreEqual("Test", headers.GetValue("Subject"));
        }
    }
}