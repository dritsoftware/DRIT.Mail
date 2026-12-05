using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DRIT.Mail.Mapi;
using DRIT.Mail.Msg.Office.Compound;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Msg.UnitTest
{
    /// <summary>
    ///     The lists of attachments, recipients and embedded messages of an MSG message are complete lists: they can be copied,
    ///     inserted into, replaced in and cleared, and the numbers of the storages stay right.
    /// </summary>
    [TestClass]
    public class MsgListTests
    {
        private static MapiAttachment Attachment(string name)
        {
            return new MapiAttachment { AttachLongFilename = name, AttachDataBinary = System.Text.Encoding.ASCII.GetBytes("data of " + name) };
        }

        private static MsgMapiMessage Reload(MemoryStream stream, MsgMapiMessage message)
        {
            message.Save();
            stream.Position = 0;
            return MsgMapiMessage.Load(stream);
        }

        private static string[] Names(MsgMapiMessage message)
        {
            return message.Attachments.Select(a => a.AttachLongFilename).ToArray();
        }

        private static string[] StorageNames(MemoryStream stream, string prefix)
        {
            stream.Position = 0;
            var root = MsgCompoundFileFactory.CreateCompoundFileFactory().Load(stream).GetRootStorage();
            return root.GetStorageNames().Where(x => x.StartsWith(prefix)).ToArray();
        }

        [TestMethod]
        public void Lists_CanBeCopiedAndUsedWithLinq()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Attachments.Add(Attachment("b"));
                message.Attachments.Add(Attachment("a"));
                message.Recipients.Add(new MapiRecipient { DisplayName = "r1" });
                message.Recipients.Add(new MapiRecipient { DisplayName = "r2" });

                CollectionAssert.AreEqual(new[] { "a", "b" }, message.Attachments.OrderBy(x => x.AttachLongFilename).Select(x => x.AttachLongFilename).ToArray());
                Assert.AreEqual(2, message.Attachments.ToList().Count);
                Assert.AreEqual(2, message.Recipients.ToArray().Length);
                var array = new MapiAttachment[3];
                message.Attachments.CopyTo(array, 1);
                Assert.IsNull(array[0]);
                Assert.AreEqual("b", array[1].AttachLongFilename);
                Assert.ThrowsException<ArgumentException>(() => message.Attachments.CopyTo(new MapiAttachment[1], 0));
            }
        }

        [TestMethod]
        public void Remove_OfAnItemThatIsNotInTheList_ReturnsFalse()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Attachments.Add(Attachment("a"));

                Assert.IsFalse(message.Attachments.Remove(new MapiAttachment()));
                Assert.IsFalse(message.Recipients.Remove(new MapiRecipient()));
                Assert.IsTrue(message.Attachments.Remove(message.Attachments[0]));
                Assert.AreEqual(0, message.Attachments.Count);
            }
        }

        [TestMethod]
        public void Add_AfterARemoval_DoesNotUseTheNumberOfAnotherAttachment()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Attachments.Add(Attachment("f0"));
                message.Attachments.Add(Attachment("f1"));
                message.Attachments.Add(Attachment("f2"));
                message.Attachments.RemoveAt(0);
                message.Attachments.Add(Attachment("g"));

                var loaded = Reload(stream, message);

                CollectionAssert.AreEqual(new[] { "f1", "f2", "g" }, Names(loaded));
                CollectionAssert.AreEqual(
                    new[] { "__attach_version1.0_#00000001", "__attach_version1.0_#00000002", "__attach_version1.0_#00000003" },
                    StorageNames(stream, "__attach_version1.0_#"));
                Assert.AreEqual("data of g", System.Text.Encoding.ASCII.GetString(loaded.Attachments[2].AttachDataBinary));
            }
        }

        [TestMethod]
        public void Insert_PutsTheAttachmentAtThePlace_AlsoWhenNoNumberIsFree()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Attachments.Add(Attachment("a"));
                message.Attachments.Add(Attachment("b"));
                message.Attachments.Add(Attachment("c"));

                message.Attachments.Insert(1, Attachment("x"));
                message.Attachments.Insert(0, Attachment("first"));
                message.Attachments.Insert(message.Attachments.Count, Attachment("last"));

                var loaded = Reload(stream, message);
                CollectionAssert.AreEqual(new[] { "first", "a", "x", "b", "c", "last" }, Names(loaded));
                for (int i = 0; i < loaded.Attachments.Count; i++)
                {
                    Assert.AreEqual("data of " + loaded.Attachments[i].AttachLongFilename,
                        System.Text.Encoding.ASCII.GetString(loaded.Attachments[i].AttachDataBinary), "the data of the attachment at " + i);
                }
            }
        }

        [TestMethod]
        public void Insert_UsesAFreeNumberWhenThereIsOne()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                for (int i = 0; i < 3; i++)
                    message.Attachments.Add(Attachment("f" + i));
                message.Attachments.RemoveAt(1);

                message.Attachments.Insert(1, Attachment("x"));

                Reload(stream, message);
                CollectionAssert.AreEqual(
                    new[] { "__attach_version1.0_#00000000", "__attach_version1.0_#00000001", "__attach_version1.0_#00000002" },
                    StorageNames(stream, "__attach_version1.0_#"));
            }
        }

        [TestMethod]
        public void Insert_AtAWrongIndex_IsRefused()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);

                Assert.ThrowsException<ArgumentOutOfRangeException>(() => message.Attachments.Insert(1, Attachment("a")));
                Assert.ThrowsException<ArgumentOutOfRangeException>(() => message.Attachments.Insert(-1, Attachment("a")));
                Assert.ThrowsException<ArgumentOutOfRangeException>(() => message.Attachments.RemoveAt(0));
            }
        }

        [TestMethod]
        public void SettingAnItem_ReplacesIt_AndTheNewOneIsSaved()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Attachments.Add(Attachment("first"));
                message.Attachments.Add(Attachment("keep"));
                message.Recipients.Add(new MapiRecipient { DisplayName = "old" });

                message.Attachments[0] = Attachment("second");
                message.Recipients[0] = new MapiRecipient { DisplayName = "new" };

                var loaded = Reload(stream, message);
                CollectionAssert.AreEqual(new[] { "second", "keep" }, Names(loaded));
                Assert.AreEqual("new", loaded.Recipients[0].DisplayName);
                Assert.AreEqual(1, loaded.Recipients.Count);
            }
        }

        [TestMethod]
        public void Clear_RemovesEverything_AndTheNumbersStayHigh()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                for (int i = 0; i < 3; i++)
                {
                    message.Attachments.Add(Attachment("f" + i));
                    message.Recipients.Add(new MapiRecipient { DisplayName = "r" + i });
                }

                message.Attachments.Clear();
                message.Recipients.Clear();
                var loaded = Reload(stream, message);

                Assert.AreEqual(0, loaded.Attachments.Count);
                Assert.AreEqual(0, loaded.Recipients.Count);
                Assert.AreEqual(0, StorageNames(stream, "__attach_version1.0_#").Length);

                // The header has no recipients and attachments, and the next numbers are not given again.
                stream.Position = 0;
                var header = new TopLevelPropertyStreamHeader();
                header.Read(MsgCompoundFileFactory.CreateCompoundFileFactory().Load(stream).GetRootStorage().GetStream("__properties_version1.0").GetData());
                Assert.AreEqual(0u, header.AttachmentCount + header.RecipientCount);
                Assert.AreEqual(3u, header.NextAttachmentID);
                Assert.AreEqual(3u, header.NextRecipientID);
            }
        }

        [TestMethod]
        public void MoreThan2048Recipients_AreRefused()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                for (int i = 0; i < 2048; i++)
                    message.Recipients.Add(new MapiRecipient());

                Assert.ThrowsException<InvalidOperationException>(() => message.Recipients.Add(new MapiRecipient()));
                Assert.AreEqual(2048, message.Recipients.Count);
            }
        }

        [TestMethod]
        public void EmbeddedMessages_AreTheAttachmentsThatAreMessages()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Attachments.Add(Attachment("plain"));

                var inner = new MapiMessage { Subject = "inner one" };
                var other = new MapiMessage { Subject = "inner two" };
                message.EmbeddedMessages.Add(new MsgMapiMessageFor(inner).Message);
                message.EmbeddedMessages.Add(new MsgMapiMessageFor(other).Message);

                Assert.AreEqual(3, message.Attachments.Count, "the embedded messages are attachments");
                Assert.AreEqual(2, message.EmbeddedMessages.Count);

                var loaded = Reload(stream, message);
                Assert.AreEqual(2, loaded.EmbeddedMessages.Count);
                CollectionAssert.AreEqual(new[] { "inner one", "inner two" }, loaded.EmbeddedMessages.Select(x => x.Subject).ToArray());

                loaded.EmbeddedMessages.RemoveAt(0);
                Assert.AreEqual(2, loaded.Attachments.Count);
                Assert.AreEqual("inner two", loaded.EmbeddedMessages[0].Subject);

                loaded.EmbeddedMessages.Clear();
                Assert.AreEqual(1, loaded.Attachments.Count, "only the attachments that are messages are removed");
                Assert.AreEqual("plain", loaded.Attachments[0].AttachLongFilename);
            }
        }

        /// <summary>Makes an MSG message of a MAPI message, to be added as an embedded message.</summary>
        private sealed class MsgMapiMessageFor
        {
            internal MsgMapiMessageFor(MapiMessage source)
            {
                var stream = new MemoryStream();
                this.Message = MsgMapiMessage.Create(stream);
                this.Message.From(source);
            }

            internal MsgMapiMessage Message { get; private set; }
        }
    }
}
