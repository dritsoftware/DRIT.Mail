namespace DRIT.Mail.Pst.UnitTest.MessagingLayer
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A recipient is not always a <see cref="MapiRecipient"/>: the recipients of a message read from a PST are table
    ///     rows, and a caller can bring its own type. Copying a message must work for all of them.
    /// </summary>
    [TestClass]
    public class RecipientCopyTests
    {
        private static byte[] CreatePstWithRecipients()
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream);
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                var message = new MapiMessage { Subject = "with recipients", Body = "body", MessageClass = "IPM.Note" };
                message.Recipients.Add(new MapiRecipient { DisplayName = "Alice", EmailAddress = "alice@example.org", AddressType = "SMTP", RecipientType = 1 });
                message.Recipients.Add(new MapiRecipient { DisplayName = "Bob", EmailAddress = "bob@example.org", AddressType = "SMTP", RecipientType = 2 });
                inbox.AddMapiMessage(message);
                file.Write();
                return stream.ToArray();
            }
        }

        private static CompositeFolder Inbox(PstFile file)
        {
            return file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox");
        }

        [TestMethod]
        public void MapiRecipient_From_AcceptsARecipientThatIsNotAMapiItem()
        {
            var source = new ForeignRecipient
            {
                DisplayName = "Carol",
                EmailAddress = "carol@example.org",
                AddressType = "SMTP",
                RecipientType = 3,
                EntryID = new byte[] { 1, 2, 3 },
                Responsibility = true,
            };

            var copy = new MapiRecipient();
            copy.From(source);

            Assert.AreEqual("Carol", copy.DisplayName);
            Assert.AreEqual("carol@example.org", copy.EmailAddress);
            Assert.AreEqual("SMTP", copy.AddressType);
            Assert.AreEqual(3, copy.RecipientType);
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, copy.EntryID);
            Assert.AreEqual(true, copy.Responsibility);
        }

        [TestMethod]
        public void PstMessage_CopiedToAnotherPst_KeepsItsRecipients()
        {
            var sourceFile = new PstFile(new MemoryStream(CreatePstWithRecipients()));

            // The same steps as PstFile.CloneFrom, in memory.
            byte[] clone;
            using (var destinationStream = new MemoryStream())
            {
                var destination = PstFile.CreateBlank(destinationStream);
                destination.From(sourceFile, new PstCloneOptions());
                destination.Write();
                clone = destinationStream.ToArray();
            }

            var copied = Inbox(new PstFile(new MemoryStream(clone))).GetMapiMessages().Single();
            var recipients = copied.Recipients.ToList();

            Assert.AreEqual("with recipients", copied.Subject);
            CollectionAssert.AreEqual(new[] { "Alice", "Bob" }, recipients.Select(r => r.DisplayName).ToArray());
            CollectionAssert.AreEqual(new[] { "alice@example.org", "bob@example.org" }, recipients.Select(r => r.EmailAddress).ToArray());
            CollectionAssert.AreEqual(new int?[] { 1, 2 }, recipients.Select(r => r.RecipientType).ToArray());
        }

        [TestMethod]
        public void PstRecipient_AddedToAnMsgMessage_KeepsItsProperties()
        {
            var message = Inbox(new PstFile(new MemoryStream(CreatePstWithRecipients()))).GetMapiMessages().Single();
            var pstRecipient = message.Recipients.First();

            using (var stream = new MemoryStream())
            {
                var msg = MsgMapiMessage.Create(stream);
                msg.Recipients.Add(pstRecipient);

                Assert.AreEqual(1, msg.Recipients.Count);
                Assert.AreEqual("Alice", msg.Recipients[0].DisplayName);
                Assert.AreEqual("alice@example.org", msg.Recipients[0].EmailAddress);
            }
        }

        [TestMethod]
        public void MapiMessage_From_CopiesRecipientsOfEveryKind()
        {
            var message = Inbox(new PstFile(new MemoryStream(CreatePstWithRecipients()))).GetMapiMessages().Single();

            var copy = new MapiMessage();
            copy.From(message);

            CollectionAssert.AreEqual(new[] { "Alice", "Bob" }, copy.Recipients.Select(r => r.DisplayName).ToArray());
        }

        private class ForeignRecipient : IMapiRecipient
        {
            public string AddressType { get; set; }

            public string DisplayName { get; set; }

            public int? DisplayType { get; set; }

            public string EmailAddress { get; set; }

            public byte[] EntryID { get; set; }

            public int? ObjectType { get; set; }

            public int? RecipientType { get; set; }

            public bool? Responsibility { get; set; }

            public byte[] SearchKey { get; set; }

            public bool? SendRichInfo { get; set; }

            public bool? ResponseRequested { get; set; }

            public int? ResponseStatus { get; set; }

            public int? RecipientFlags { get; set; }

            public int? RecipientTrackStatus { get; set; }

            public DateTime? RecipientTrackStatusTime { get; set; }

            public bool? RecipientProposed { get; set; }

            public DateTime? RecipientProposedStartTime { get; set; }

            public DateTime? RecipientProposedEndTime { get; set; }
        }
    }
}
