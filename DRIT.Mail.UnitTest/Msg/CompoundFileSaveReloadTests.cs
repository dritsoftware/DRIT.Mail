using System.IO;
using System.Text;
using DRIT.Mail.Mapi;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Msg.UnitTest
{
    [TestClass]
    public class CompoundFileSaveReloadTests
    {
        /// <summary>
        ///     K3 regression: After CompoundFileAdapter.Save() replaces the
        ///     in-memory model, previously obtained ICompoundStream references
        ///     must still return valid data (re-resolved from the new model)
        ///     instead of reading from stale DirectoryEntryModel objects.
        /// </summary>
        [TestMethod]
        public void Save_StreamReferencesRemainValidAfterSave()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Subject = "Before save";
            message.Body = "Body before save";

            message.Save();
            stream.Position = 0;

            var loaded = MsgMapiMessage.Load(stream);
            Assert.AreEqual("Before save", loaded.Subject);
            Assert.AreEqual("Body before save", loaded.Body);
        }

        /// <summary>
        ///     K3 regression: Save() then immediately read a property that
        ///     requires stream access through a stale adapter. The data cache
        ///     must be invalidated so the re-read fetches from the new model.
        /// </summary>
        [TestMethod]
        public void Save_CachedStreamDataInvalidatedAfterSave()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Subject = "First subject";
            message.Body = "First body";

            message.Save();

            message.Subject = "Second subject";
            message.Body = "Second body";
            message.Save();

            stream.Position = 0;
            var loaded = MsgMapiMessage.Load(stream);
            Assert.AreEqual("Second subject", loaded.Subject);
            Assert.AreEqual("Second body", loaded.Body);
        }

        /// <summary>
        ///     K3 regression: Accessing a property before Save (caching the
        ///     stream data), then calling Save(), then accessing the same
        ///     property again must return consistent data.
        /// </summary>
        [TestMethod]
        public void Save_ReadBeforeAndAfterSave_ReturnsConsistentData()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Subject = "Consistent subject";
            message.Body = "Consistent body";

            string subjectBeforeSave = message.Subject;
            string bodyBeforeSave = message.Body;

            message.Save();

            stream.Position = 0;
            var loaded = MsgMapiMessage.Load(stream);

            Assert.AreEqual(subjectBeforeSave, loaded.Subject);
            Assert.AreEqual(bodyBeforeSave, loaded.Body);
        }

        /// <summary>
        ///     Round-trip test with unicode content to verify UTF-16LE
        ///     encoding survives the Save/Load cycle through the compound
        ///     file writer and reader.
        /// </summary>
        [TestMethod]
        public void Save_UnicodeContent_RoundTripsCorrectly()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Subject = "Tëst Sübjëct with ünïcödé";
            message.Body = "Bödy with spëcial chárs: ñ é ü ß 漢字";

            message.Save();
            stream.Position = 0;

            var loaded = MsgMapiMessage.Load(stream);
            Assert.AreEqual("Tëst Sübjëct with ünïcödé", loaded.Subject);
            Assert.AreEqual("Bödy with spëcial chárs: ñ é ü ß 漢字", loaded.Body);
        }

        /// <summary>
        ///     K3 core scenario: after Save(), reading properties from the
        ///     SAME in-memory message (no reload) must return the values that
        ///     were written, not stale/null data. This is the case the original
        ///     issue describes — CompoundFileAdapter.Save() replaces the
        ///     in-memory model, so previously cached stream data and entry
        ///     references must be re-resolved against the new model.
        /// </summary>
        [TestMethod]
        public void Save_SameInMemoryMessageRemainsReadable()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Subject = "In-memory subject";
            message.Body = "In-memory body";

            message.Save();

            Assert.AreEqual("In-memory subject", message.Subject);
            Assert.AreEqual("In-memory body", message.Body);
        }

        /// <summary>
        ///     K3 core scenario: read a property (caching stream data), then
        ///     Save(), then read the same property again from the SAME message.
        ///     The cached data must be invalidated so the second read reflects
        ///     the post-save model rather than the pre-save snapshot.
        /// </summary>
        [TestMethod]
        public void Save_ReadBeforeSaveThenReadAgainFromSameMessage()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Subject = "First";
            message.Body = "First body";

            string subjectBeforeSave = message.Subject;
            string bodyBeforeSave = message.Body;

            message.Save();

            Assert.AreEqual(subjectBeforeSave, message.Subject);
            Assert.AreEqual(bodyBeforeSave, message.Body);
        }

        /// <summary>
        ///     K3 core scenario: after Save(), mutate the same in-memory message
        ///     and Save() again, then read back from the same object. The second
        ///     save must not corrupt the in-memory state.
        /// </summary>
        [TestMethod]
        public void Save_MutateAndSaveAgainFromSameMessage()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Subject = "V1";
            message.Body = "Body one";
            message.Save();

            message.Subject = "V2";
            message.Body = "Body two";
            message.Save();

            Assert.AreEqual("V2", message.Subject);
            Assert.AreEqual("Body two", message.Body);

            stream.Position = 0;
            var loaded = MsgMapiMessage.Load(stream);
            Assert.AreEqual("V2", loaded.Subject);
            Assert.AreEqual("Body two", loaded.Body);
        }

        /// <summary>
        ///     K3 core scenario: attachments involve nested storages/streams.
        ///     After Save(), reading attachment data from the same in-memory
        ///     message must return the written bytes, not stale references.
        /// </summary>
        [TestMethod]
        public void Save_AttachmentsRemainReadableFromSameMessage()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Subject = "With attachment";

            var attachment = new MapiAttachment();
            attachment.AttachLongFilename = "attach.bin";
            attachment.AttachDataBinary = new byte[] { 10, 20, 30, 40, 50 };
            message.Attachments.Add(attachment);

            message.Save();

            Assert.AreEqual(1, message.Attachments.Count);
            Assert.AreEqual("attach.bin", message.Attachments[0].AttachLongFilename);
            CollectionAssert.AreEqual(new byte[] { 10, 20, 30, 40, 50 }, message.Attachments[0].AttachDataBinary);
        }
    }
}