namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Shared;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class HeaderParserTests
    {
        [TestMethod]
        public void ParseSimpleHeader()
        {
            var bytes = Encoding.ASCII.GetBytes("Subject: Test\r\n\r\n");
            using var ms = new MemoryStream(bytes);
            using var reader = new LineReader(ms, Encoding.ASCII, LineFoldingMode.Mime);
            var headers = Parsing.HeaderParser.Parse(reader);
            Assert.AreEqual("Test", headers.GetValue("Subject"));
        }

        [TestMethod]
        public void ParseFoldedHeader()
        {
            var bytes = Encoding.ASCII.GetBytes("Subject: This is a\r\n very long\r\n subject\r\n\r\n");
            using var ms = new MemoryStream(bytes);
            using var reader = new LineReader(ms, Encoding.ASCII, LineFoldingMode.Mime);
            var headers = Parsing.HeaderParser.Parse(reader);
            Assert.AreEqual("This is a very long subject", headers.GetValue("Subject"));
        }

        [TestMethod]
        public void ParseMultipleHeaders()
        {
            var bytes = Encoding.ASCII.GetBytes("From: a@b.com\r\nTo: c@d.com\r\nSubject: Test\r\n\r\n");
            using var ms = new MemoryStream(bytes);
            using var reader = new LineReader(ms, Encoding.ASCII, LineFoldingMode.Mime);
            var headers = Parsing.HeaderParser.Parse(reader);
            Assert.AreEqual("a@b.com", headers.GetValue("From"));
            Assert.AreEqual("c@d.com", headers.GetValue("To"));
            Assert.AreEqual("Test", headers.GetValue("Subject"));
        }

        [TestMethod]
        public void ParseContentTypeWithParameters()
        {
            var bytes = Encoding.ASCII.GetBytes("Content-Type: text/plain; charset=utf-8\r\n\r\n");
            using var ms = new MemoryStream(bytes);
            using var reader = new LineReader(ms, Encoding.ASCII, LineFoldingMode.Mime);
            var headers = Parsing.HeaderParser.Parse(reader);
            var ct = headers["Content-Type"];
            Assert.IsNotNull(ct);
            Assert.AreEqual("text/plain", ct!.Value);
            Assert.AreEqual("utf-8", ct.Parameters["charset"]);
        }

        [TestMethod]
        public void ParseEmptyHeaderBlock()
        {
            var bytes = Encoding.ASCII.GetBytes("\r\n");
            using var ms = new MemoryStream(bytes);
            using var reader = new LineReader(ms, Encoding.ASCII, LineFoldingMode.Mime);
            var headers = Parsing.HeaderParser.Parse(reader);
            Assert.AreEqual(0, headers.Count());
        }
    }
}