namespace DRIT.Mail.Rfc.VCard.UnitTest
{
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.VCard.Parsing;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class VCardLineReaderTests
    {
        [TestMethod]
        public void ReadSimpleLines()
        {
            string data = "BEGIN:VCARD\r\nVERSION:3.0\r\nEND:VCARD\r\n";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(data));
            using var reader = new VCardLineReader(ms);
            Assert.AreEqual("BEGIN:VCARD", reader.ReadLine());
            Assert.AreEqual("VERSION:3.0", reader.ReadLine());
            Assert.AreEqual("END:VCARD", reader.ReadLine());
            Assert.IsNull(reader.ReadLine());
        }

        [TestMethod]
        public void UnfoldSpaceContinuation()
        {
            // A folded line: the continuation starts with a single space which is removed.
            string data = "NOTE:This is a\r\n folded line\r\nVERSION:3.0\r\n";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(data));
            using var reader = new VCardLineReader(ms);
            Assert.AreEqual("NOTE:This is afolded line", reader.ReadLine());
            Assert.AreEqual("VERSION:3.0", reader.ReadLine());
        }

        [TestMethod]
        public void UnfoldTabContinuation()
        {
            string data = "NOTE:Line one\r\n\tcontinued\r\n";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(data));
            using var reader = new VCardLineReader(ms);
            Assert.AreEqual("NOTE:Line onecontinued", reader.ReadLine());
        }

        [TestMethod]
        public void UnfoldMultipleContinuations()
        {
            string data = "NOTE:A\r\n B\r\n C\r\n";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(data));
            using var reader = new VCardLineReader(ms);
            Assert.AreEqual("NOTE:ABC", reader.ReadLine());
        }

        [TestMethod]
        public void HandlesLfOnlyLineEndings()
        {
            string data = "BEGIN:VCARD\nVERSION:3.0\nEND:VCARD\n";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(data));
            using var reader = new VCardLineReader(ms);
            Assert.AreEqual("BEGIN:VCARD", reader.ReadLine());
            Assert.AreEqual("VERSION:3.0", reader.ReadLine());
            Assert.AreEqual("END:VCARD", reader.ReadLine());
        }

        [TestMethod]
        public void ReadLinesReturnsAll()
        {
            string data = "A:1\r\nB:2\r\nC:3\r\n";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(data));
            using var reader = new VCardLineReader(ms);
            var lines = reader.ReadLines();
            Assert.AreEqual(3, lines.Count);
            Assert.AreEqual("A:1", lines[0]);
            Assert.AreEqual("C:3", lines[2]);
        }
    }
}