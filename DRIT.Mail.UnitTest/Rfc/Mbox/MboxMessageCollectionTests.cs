namespace DRIT.Mail.Rfc.Mbox.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MboxMessageCollectionTests
    {
        [TestMethod]
        public void Constructor_EmptyCollection_HasZeroCount()
        {
            var collection = new MboxMessageCollection();

            Assert.AreEqual(0, collection.Count);
        }

        [TestMethod]
        public void Add_Message_IncrementsCount()
        {
            var collection = new MboxMessageCollection();
            var message = BuildMessage("Test", "sender@example.com");

            collection.Add(message);

            Assert.AreEqual(1, collection.Count);
            Assert.AreSame(message, collection[0]);
        }

        [TestMethod]
        public void Add_NullMessage_Throws()
        {
            var collection = new MboxMessageCollection();

            Assert.ThrowsException<ArgumentNullException>(() => collection.Add(null!));
        }

        [TestMethod]
        public void Add_WithFromLine_RoundTripsFromLine()
        {
            var collection = new MboxMessageCollection();
            var message = BuildMessage("From line test", "sender@example.com");
            var fromLine = new MboxFromLine("custom@example.com", new DateTimeOffset(2020, 1, 2, 3, 4, 5, TimeSpan.Zero), "From custom@example.com 2020-01-02T03:04:05Z");

            collection.Add(message, fromLine);

            using var ms = new MemoryStream();
            collection.Save(ms);

            ms.Position = 0;
            using var reader = new MboxReader(ms);
            reader.ReadMessage();

            Assert.IsNotNull(reader.CurrentFromLine);
            Assert.AreEqual("custom@example.com", reader.CurrentFromLine!.EnvelopeSender);
            Assert.IsNotNull(reader.CurrentFromLine.Timestamp);
            Assert.AreEqual(2020, reader.CurrentFromLine.Timestamp!.Value.Year);
        }

        [TestMethod]
        public void Add_WithFromLine_NullMessage_Throws()
        {
            var collection = new MboxMessageCollection();
            var fromLine = new MboxFromLine("custom@example.com", null, "From custom@example.com");

            Assert.ThrowsException<ArgumentNullException>(() => collection.Add(null!, fromLine));
        }

        [TestMethod]
        public void Add_WithFromLine_NullFromLine_Throws()
        {
            var collection = new MboxMessageCollection();
            var message = BuildMessage("Test", "sender@example.com");

            Assert.ThrowsException<ArgumentNullException>(() => collection.Add(message, null!));
        }

        [TestMethod]
        public void AddRange_Messages_AddsAll()
        {
            var collection = new MboxMessageCollection();
            var messages = new List<MimeMessage>
            {
                BuildMessage("First", "a@example.com"),
                BuildMessage("Second", "b@example.com"),
                BuildMessage("Third", "c@example.com"),
            };

            collection.AddRange(messages);

            Assert.AreEqual(3, collection.Count);
            Assert.AreEqual("First", collection[0].Subject);
            Assert.AreEqual("Second", collection[1].Subject);
            Assert.AreEqual("Third", collection[2].Subject);
        }

        [TestMethod]
        public void AddRange_Null_Throws()
        {
            var collection = new MboxMessageCollection();

            Assert.ThrowsException<ArgumentNullException>(() => collection.AddRange(null!));
        }

        [TestMethod]
        public void AddRange_WithNullMessage_Throws()
        {
            var collection = new MboxMessageCollection();

            Assert.ThrowsException<ArgumentException>(() => collection.AddRange(new MimeMessage[] { null! }));
        }

        [TestMethod]
        public void Indexer_OutOfRange_Throws()
        {
            var collection = new MboxMessageCollection();

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => collection[0]);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => collection[-1]);
        }

        [TestMethod]
        public void GetEnumerator_IteratesAllMessages()
        {
            var collection = new MboxMessageCollection();
            collection.Add(BuildMessage("First", "a@example.com"));
            collection.Add(BuildMessage("Second", "b@example.com"));

            var subjects = new List<string>();
            foreach (MimeMessage message in collection)
            {
                subjects.Add(message.Subject!);
            }

            CollectionAssert.AreEqual(new[] { "First", "Second" }, subjects);
        }

        [TestMethod]
        public void GetEnumerator_NonGeneric_IteratesAllMessages()
        {
            var collection = new MboxMessageCollection();
            collection.Add(BuildMessage("First", "a@example.com"));
            collection.Add(BuildMessage("Second", "b@example.com"));

            var subjects = new List<string>();
            System.Collections.IEnumerable enumerable = collection;
            foreach (object obj in enumerable)
            {
                subjects.Add(((MimeMessage)obj).Subject!);
            }

            CollectionAssert.AreEqual(new[] { "First", "Second" }, subjects);
        }

        [TestMethod]
        public void Load_Stream_ReadsAllMessages()
        {
            string mbox = "From sender1@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender1@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: First\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "First body\r\n" +
                          "\r\n" +
                          "From sender2@example.com Thu Feb 22 17:40:00 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender2@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Second\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Second body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            var collection = MboxMessageCollection.Load(ms);

            Assert.AreEqual(2, collection.Count);
            Assert.AreEqual("First", collection[0].Subject);
            Assert.AreEqual("Second", collection[1].Subject);
        }

        [TestMethod]
        public void Load_EmptyStream_ReturnsEmptyCollection()
        {
            using var ms = new MemoryStream(Array.Empty<byte>());
            var collection = MboxMessageCollection.Load(ms);

            Assert.AreEqual(0, collection.Count);
        }

        [TestMethod]
        public void Load_NullStream_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => MboxMessageCollection.Load((Stream)null!));
        }

        [TestMethod]
        public void Load_NullFileName_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => MboxMessageCollection.Load((string)null!));
        }

        [TestMethod]
        public void Save_Stream_WritesAllMessages()
        {
            var collection = new MboxMessageCollection();
            collection.Add(BuildMessage("First", "a@example.com"));
            collection.Add(BuildMessage("Second", "b@example.com"));

            using var ms = new MemoryStream();
            collection.Save(ms);

            ms.Position = 0;
            var reloaded = MboxMessageCollection.Load(ms);

            Assert.AreEqual(2, reloaded.Count);
            Assert.AreEqual("First", reloaded[0].Subject);
            Assert.AreEqual("Second", reloaded[1].Subject);
        }

        [TestMethod]
        public void Save_NullStream_Throws()
        {
            var collection = new MboxMessageCollection();

            Assert.ThrowsException<ArgumentNullException>(() => collection.Save((Stream)null!));
        }

        [TestMethod]
        public void Save_NullFileName_Throws()
        {
            var collection = new MboxMessageCollection();

            Assert.ThrowsException<ArgumentNullException>(() => collection.Save((string)null!));
        }

        [TestMethod]
        public void LoadAddSave_RoundTrip_AddsOneMessage()
        {
            string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                          "Content-Type: text/plain; charset=utf-8\r\n" +
                          "From: sender@example.com\r\n" +
                          "To: receiver@example.com\r\n" +
                          "Subject: Original\r\n" +
                          "MIME-Version: 1.0\r\n" +
                          "\r\n" +
                          "Original body\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(mbox));
            var collection = MboxMessageCollection.Load(ms);
            Assert.AreEqual(1, collection.Count);

            collection.Add(BuildMessage("Added", "added@example.com"));

            using var outMs = new MemoryStream();
            collection.Save(outMs);

            outMs.Position = 0;
            var reloaded = MboxMessageCollection.Load(outMs);

            Assert.AreEqual(2, reloaded.Count);
            Assert.AreEqual("Original", reloaded[0].Subject);
            Assert.AreEqual("Added", reloaded[1].Subject);
        }

        [TestMethod]
        public void LoadAddSave_FileRoundTrip_AddsOneMessage()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), "drit_mbox_test_" + Guid.NewGuid().ToString("N") + ".mbox");
            string outFile = Path.Combine(Path.GetTempPath(), "drit_mbox_out_" + Guid.NewGuid().ToString("N") + ".mbox");
            try
            {
                string mbox = "From sender@example.com Thu Feb 22 17:39:32 2018\r\n" +
                              "Content-Type: text/plain; charset=utf-8\r\n" +
                              "From: sender@example.com\r\n" +
                              "To: receiver@example.com\r\n" +
                              "Subject: Original\r\n" +
                              "MIME-Version: 1.0\r\n" +
                              "\r\n" +
                              "Original body\r\n";
                File.WriteAllText(tempFile, mbox);

                var collection = MboxMessageCollection.Load(tempFile);
                collection.Add(BuildMessage("Added", "added@example.com"));
                collection.Save(outFile);

                var reloaded = MboxMessageCollection.Load(outFile);
                Assert.AreEqual(2, reloaded.Count);
                Assert.AreEqual("Original", reloaded[0].Subject);
                Assert.AreEqual("Added", reloaded[1].Subject);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
                if (File.Exists(outFile)) File.Delete(outFile);
            }
        }

        [TestMethod]
        public void Load_SampleCollectionMbox_LoadsTwoMessages()
        {
            byte[] mbox = LoadEmbeddedResource("DRIT.Mail.Rfc.Mbox.UnitTest.TestFiles.Collection.mbox");

            using var ms = new MemoryStream(mbox);
            var collection = MboxMessageCollection.Load(ms);

            Assert.AreEqual(2, collection.Count);
            Assert.AreEqual("Message collection example", collection[0].Subject);
            Assert.AreEqual("sender@example.com", collection[0].From.Mailboxes[0].Address);
            Assert.AreEqual("Second message collection example", collection[1].Subject);
            Assert.AreEqual("sender2@example.com", collection[1].From.Mailboxes[0].Address);
        }

        [TestMethod]
        public void LoadAddSave_SampleCollectionMbox_RoundTripsWithAddedMessage()
        {
            byte[] mbox = LoadEmbeddedResource("DRIT.Mail.Rfc.Mbox.UnitTest.TestFiles.Collection.mbox");

            using var ms = new MemoryStream(mbox);
            var collection = MboxMessageCollection.Load(ms);
            int originalCount = collection.Count;

            collection.Add(BuildMessage("Added message", "added@example.com"));

            using var outMs = new MemoryStream();
            collection.Save(outMs);

            outMs.Position = 0;
            var reloaded = MboxMessageCollection.Load(outMs);

            Assert.AreEqual(originalCount + 1, reloaded.Count);
            Assert.AreEqual("Message collection example", reloaded[0].Subject);
            Assert.AreEqual("Second message collection example", reloaded[1].Subject);
            Assert.AreEqual("Added message", reloaded[2].Subject);
        }

        [TestMethod]
        public void Save_PreservesFromLinesFromLoadedFile()
        {
            byte[] mbox = LoadEmbeddedResource("DRIT.Mail.Rfc.Mbox.UnitTest.TestFiles.Collection.mbox");

            using var ms = new MemoryStream(mbox);
            var collection = MboxMessageCollection.Load(ms);

            using var outMs = new MemoryStream();
            collection.Save(outMs);

            outMs.Position = 0;
            using var reader = new MboxReader(outMs);
            reader.ReadMessage();
            MboxFromLine? fromLine1 = reader.CurrentFromLine;
            reader.ReadMessage();
            MboxFromLine? fromLine2 = reader.CurrentFromLine;

            Assert.IsNotNull(fromLine1);
            Assert.AreEqual("sender@example.com", fromLine1!.EnvelopeSender);
            Assert.IsNotNull(fromLine2);
            Assert.AreEqual("sender2@example.com", fromLine2!.EnvelopeSender);
        }

        [TestMethod]
        public void Save_BodyWithFromLine_SurvivesRoundTrip()
        {
            var collection = new MboxMessageCollection();
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("From line in body")
                .TextBody("From someone in the body\r\nNormal line")
                .Build();
            collection.Add(message);

            using var ms = new MemoryStream();
            collection.Save(ms);

            ms.Position = 0;
            var reloaded = MboxMessageCollection.Load(ms);

            Assert.AreEqual(1, reloaded.Count);
            Assert.IsTrue(reloaded[0].TextBody!.Contains("From someone in the body"), "From line in body should survive round-trip");
            Assert.IsTrue(reloaded[0].TextBody.Contains("Normal line"), "Normal line should survive round-trip");
        }

        private static MimeMessage BuildMessage(string subject, string fromAddress)
        {
            return new MimeMessageBuilder()
                .From(new MailboxAddress(fromAddress))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject(subject)
                .TextBody("Body for " + subject)
                .Build();
        }

        private static byte[] LoadEmbeddedResource(string name)
        {
            var assembly = Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream(name);
            if (stream == null)
            {
                throw new InvalidOperationException("Embedded resource not found: " + name);
            }

            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }
    }
}