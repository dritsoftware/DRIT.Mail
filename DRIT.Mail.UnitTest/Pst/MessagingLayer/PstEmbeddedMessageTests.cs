namespace DRIT.Mail.Pst.UnitTest.MessagingLayer
{
    using System;
    using System.IO;
    using System.Collections.Generic;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A message that is an attachment of another message is a subnode of the attachment (as in the files of Outlook),
    ///     with its own recipient table, attachment table and attachments.
    /// </summary>
    [TestClass]
    public class PstEmbeddedMessageTests
    {
        private static byte[] Bytes(int length, int seed)
        {
            var data = new byte[length];
            new Random(seed).NextBytes(data);
            return data;
        }

        private static MapiAttachment Embedded(string name, MapiMessage message)
        {
            return new MapiAttachment { AttachLongFilename = name, AttachMethod = 5, EmbeddedMessage = message };
        }

        private static MapiMessage Message(string subject, string body, int recipients, params MapiAttachment[] attachments)
        {
            var message = new MapiMessage { Subject = subject, Body = body, MessageClass = "IPM.Note" };
            for (int i = 0; i < recipients; i++)
            {
                message.Recipients.Add(new MapiRecipient { DisplayName = subject + " R" + i, EmailAddress = "r" + i + "@example.com", AddressType = "SMTP", RecipientType = 1 });
            }

            foreach (var attachment in attachments)
            {
                message.Attachments.Add(attachment);
            }

            return message;
        }

        private static byte[] Write(NdbVersion version, params MapiMessage[] messages)
        {
            var stream = new MemoryStream();
            using (var file = new PstFile(stream, new PstCreateArguments(ClientSignatureType.Pst, version)))
            {
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                foreach (var message in messages)
                {
                    inbox.AddMapiMessage(message);
                }

                file.Write();
            }

            return stream.ToArray();
        }

        private static MapiMessage[] Read(byte[] bytes, out int validationIssues)
        {
            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                var messages = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox").GetMapiMessages().ToArray();
                validationIssues = file.Validate().Issues.Count;
                return messages.Select(Detach).ToArray();
            }
        }

        /// <summary>Copies a message out of the file, with everything below it, so it can be examined after the file is closed.</summary>
        private static MapiMessage Detach(MapiMessage source)
        {
            var copy = new MapiMessage();
            copy.From(source);
            return copy;
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode)]
        [DataRow(NdbVersion.Ansi)]
        [DataRow(NdbVersion.Unicode4k)]
        public void Message_AttachedToAMessage_IsReadBackWithItsRecipientsAndAttachments(NdbVersion version)
        {
            var inner = Message("inner", "inner body", 3, new MapiAttachment { AttachLongFilename = "inner.bin", AttachDataBinary = Bytes(700, 1), AttachMethod = 1 });
            var bytes = Write(version, Message("outer", "outer body", 1, Embedded("inner.msg", inner)));

            int issues;
            var outer = Read(bytes, out issues).Single();

            Assert.AreEqual(0, issues);
            Assert.AreEqual(1, outer.Recipients.Count);
            var attachment = outer.Attachments.Single();
            Assert.IsTrue(attachment.IsEmbeddedMessage);
            var embedded = attachment.EmbeddedMessage;
            Assert.AreEqual("inner", embedded.Subject);
            Assert.AreEqual("inner body", embedded.Body);
            Assert.AreEqual(3, embedded.Recipients.Count);
            Assert.AreEqual("inner R2", embedded.Recipients[2].DisplayName);
            CollectionAssert.AreEqual(Bytes(700, 1), embedded.Attachments.Single().AttachDataBinary);
        }

        [TestMethod]
        public void Message_WithTwoEmbeddedMessages_KeepsBoth()
        {
            var bytes = Write(
                NdbVersion.Unicode,
                Message("outer", "b", 0, Embedded("one.msg", Message("one", "first", 1)), Embedded("two.msg", Message("two", "second", 2))));

            int issues;
            var outer = Read(bytes, out issues).Single();

            Assert.AreEqual(0, issues);
            Assert.AreEqual(2, outer.Attachments.Count);
            Assert.AreEqual("one", outer.Attachments[0].EmbeddedMessage.Subject);
            Assert.AreEqual("first", outer.Attachments[0].EmbeddedMessage.Body);
            Assert.AreEqual("two", outer.Attachments[1].EmbeddedMessage.Subject);
            Assert.AreEqual(2, outer.Attachments[1].EmbeddedMessage.Recipients.Count);
        }

        [TestMethod]
        public void EmbeddedMessage_ThatHoldsAnEmbeddedMessage_IsReadBackAtEveryLevel()
        {
            var deepest = Message("deepest", "the bottom", 1);
            var middle = Message("middle", "the middle", 1, Embedded("deepest.msg", deepest));
            var bytes = Write(NdbVersion.Unicode, Message("top", "the top", 1, Embedded("middle.msg", middle)));

            int issues;
            var top = Read(bytes, out issues).Single();

            Assert.AreEqual(0, issues);
            var readMiddle = top.Attachments.Single().EmbeddedMessage;
            Assert.AreEqual("middle", readMiddle.Subject);
            var readDeepest = readMiddle.Attachments.Single().EmbeddedMessage;
            Assert.AreEqual("deepest", readDeepest.Subject);
            Assert.AreEqual("the bottom", readDeepest.Body);
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode)]
        [DataRow(NdbVersion.Ansi)]
        public void EmbeddedMessage_WithABodyThatDoesNotFitTheHeap_IsReadBack(NdbVersion version)
        {
            // A value above about 3.5 KB is stored in a subnode of the embedded message, which is a subnode itself.
            string body = string.Concat(Enumerable.Repeat("0123456789", 1500));
            var bytes = Write(version, Message("outer", "b", 0, Embedded("big.msg", Message("big", body, 1))));

            int issues;
            var outer = Read(bytes, out issues).Single();

            Assert.AreEqual(0, issues);
            Assert.AreEqual(body, outer.Attachments.Single().EmbeddedMessage.Body);
        }

        /// <summary>A message that cannot be copied: reading its attachments fails.</summary>
        private class UnreadableMessage : MapiMessage
        {
            public override IList<MapiAttachment> Attachments
            {
                get { throw new InvalidOperationException("the attachments cannot be read"); }
            }
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode)]
        [DataRow(NdbVersion.Ansi)]
        public void AddMapiMessage_ThatFailsHalfWay_LeavesNoMessageBehind(NdbVersion version)
        {
            var stream = new MemoryStream();
            using (var file = new PstFile(stream, new PstCreateArguments(ClientSignatureType.Pst, version)))
            {
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                inbox.AddMapiMessage(Message("before", "b", 1));
                var failing = Message("failing", "b", 1);
                failing.Attachments.Add(Embedded("broken.msg", new UnreadableMessage { Subject = "x" }));
                try
                {
                    inbox.AddMapiMessage(failing);
                    Assert.Fail("the copy must fail");
                }
                catch (InvalidOperationException)
                {
                }

                inbox.AddMapiMessage(Message("after", "b", 1));
                file.Write();
            }

            int issues;
            var messages = Read(stream.ToArray(), out issues);

            Assert.AreEqual(0, issues, "no empty message is left in the file");
            CollectionAssert.AreEquivalent(new[] { "before", "after" }, messages.Select(m => m.Subject).ToArray());
        }

        [TestMethod]
        public void EmbeddedMessage_RemovedFromAMessageOfAFileOpenedForChange_LeavesAValidFile()
        {
            var bytes = Write(
                NdbVersion.Unicode,
                Message("outer", "b", 1, Embedded("one.msg", Message("one", "first", 2)), Embedded("two.msg", Message("two", "second", 1))));

            var stream = new MemoryStream();
            stream.Write(bytes, 0, bytes.Length);
            stream.Position = 0;
            using (var file = new PstFile(stream))
            {
                var outer = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox").GetMapiMessages().Single();
                outer.Attachments.RemoveAt(0);
                outer.Write();
                file.Write();
            }

            using (var file = new PstFile(new MemoryStream(stream.ToArray())))
            {
                var outer = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox").GetMapiMessages().Single();
                Assert.AreEqual(1, outer.Attachments.Count);
                Assert.AreEqual("two", outer.Attachments[0].EmbeddedMessage.Subject);
                Assert.AreEqual(0, file.Validate().Issues.Count);
                var references = file.NodeDatabase.GetBlockReferenceCounts();
                foreach (var entry in file.NodeDatabase.Blocks.Values)
                {
                    Assert.IsTrue(references.ContainsKey(entry.BlockReference.BlockIdValue), "no block is left that nothing refers to");
                }
            }
        }

        [TestMethod]
        public void File_WithEmbeddedMessages_KeepsThemWhenItIsChangedInPlace()
        {
            var bytes = Write(NdbVersion.Unicode, Message("outer", "b", 1, Embedded("inner.msg", Message("inner", "inner body", 2))));

            var stream = new MemoryStream();
            stream.Write(bytes, 0, bytes.Length);
            stream.Position = 0;
            using (var file = new PstFile(stream))
            {
                file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox").AddMapiMessage(Message("added", "later", 0));
                file.Write();
            }

            int issues;
            var messages = Read(stream.ToArray(), out issues);

            Assert.AreEqual(0, issues);
            Assert.AreEqual(2, messages.Length);
            var outer = messages.Single(m => m.Subject == "outer");
            Assert.AreEqual("inner body", outer.Attachments.Single().EmbeddedMessage.Body);
            Assert.AreEqual(2, outer.Attachments.Single().EmbeddedMessage.Recipients.Count);
        }
    }
}
