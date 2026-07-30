using System.IO;
using System.Linq;
using System.Text;
using DRIT.Mail.Mapi;
using DRIT.Mail.Mapi.Property;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Msg.UnitTest
{
    [TestClass]
    public class MsgStringEncodingTests
    {
        /// <summary>
        ///     PtypString properties MUST be stored as UTF-16LE and decoded as
        ///     UTF-16LE on read, regardless of the message's DefaultStringEncoding
        ///     (which is ASCII for a freshly created MSG without STORE_UNICODE_OK).
        ///     Regression test for the bug where GetString decoded PtypString with
        ///     DefaultStringEncoding (ASCII), producing "d\0m\0o\0..." garbage.
        /// </summary>
        [TestMethod]
        public void MsgString_PtypString_RoundTripsAsUtf16Le()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Subject = "démo subject";

            message.Save();
            stream.Position = 0;

            var loaded = MsgMapiMessage.Load(stream);

            Assert.AreEqual("démo subject", loaded.Subject);
        }

        /// <summary>
        ///     A PtypString value written through the API must be persisted as
        ///     UTF-16LE bytes in the underlying stream storage.
        /// </summary>
        [TestMethod]
        public void MsgString_PtypString_StoredAsUtf16LeBytes()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Subject = "ABC";

            var root = message.MsgFile.RootEntry;
            Assert.IsTrue(root.PropertyStream.ContainsProperty(Constants.PidTagSubject));
            Assert.AreEqual(PropertyType.PtypString, root.GetPropertyType(Constants.PidTagSubject));

            byte[] raw = root.GetMapiProperty(Constants.PidTagSubject);
            byte[] expected = Encoding.Unicode.GetBytes("ABC");
            CollectionAssert.AreEqual(expected, raw);
        }

        /// <summary>
        ///     Round-trip of a plain ASCII subject through a freshly created MSG
        ///     (DefaultStringEncoding == ASCII) must return the exact same string
        ///     with no trailing null terminator and no interleaved null bytes.
        /// </summary>
        [TestMethod]
        public void MsgString_AsciiSubject_RoundTripsCleanly()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Subject = "test mail";
            message.Save();
            stream.Position = 0;

            var loaded = MsgMapiMessage.Load(stream);

            Assert.AreEqual("test mail", loaded.Subject);
            Assert.IsFalse(loaded.Subject.Any(c => c == '\0'),
                "Subject must not contain null characters, got: " +
                string.Join(",", loaded.Subject.Select(c => (int)c)));
        }

        /// <summary>
        ///     SenderEmailAddress (PtypString) must round-trip through MSG save/load.
        /// </summary>
        [TestMethod]
        public void MsgString_SenderEmail_RoundTripsAsUtf16Le()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.SenderEmailAddress = "sender@sender.com";
            message.Save();
            stream.Position = 0;

            var loaded = MsgMapiMessage.Load(stream);

            Assert.AreEqual("sender@sender.com", loaded.SenderEmailAddress);
        }

        /// <summary>
        ///     Body (PidTagBody, PtypString) must round-trip through MSG save/load.
        /// </summary>
        [TestMethod]
        public void MsgString_Body_RoundTripsAsUtf16Le()
        {
            using var stream = new MemoryStream();
            var message = MsgMapiMessage.Create(stream);
            message.Body = "This is the plain text body";
            message.Save();
            stream.Position = 0;

            var loaded = MsgMapiMessage.Load(stream);

            Assert.AreEqual("This is the plain text body", loaded.Body);
        }
    }
}