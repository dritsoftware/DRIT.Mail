namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Mime.Parsing;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MultipartParserTests
    {
        [TestMethod]
        public void SplitTwoParts()
        {
            string boundary = "boundary123";
            string body = "preamble\r\n--boundary123\r\nPart1\r\n--boundary123\r\nPart2\r\n--boundary123--\r\nepilogue";
            byte[] bodyBytes = Encoding.ASCII.GetBytes(body);

            var parts = MultipartParser.Split(bodyBytes, boundary);
            Assert.AreEqual(2, parts.Count);
            Assert.AreEqual("Part1", Encoding.ASCII.GetString(parts[0]).Trim());
            Assert.AreEqual("Part2", Encoding.ASCII.GetString(parts[1]).Trim());
        }

        [TestMethod]
        public void SplitSinglePart()
        {
            string boundary = "b";
            string body = "--b\r\nContent\r\n--b--\r\n";
            byte[] bodyBytes = Encoding.ASCII.GetBytes(body);

            var parts = MultipartParser.Split(bodyBytes, boundary);
            Assert.AreEqual(1, parts.Count);
            Assert.AreEqual("Content", Encoding.ASCII.GetString(parts[0]).Trim());
        }

        [TestMethod]
        public void SplitNoBoundary()
        {
            string boundary = "nonexistent";
            string body = "just some text without boundaries";
            byte[] bodyBytes = Encoding.ASCII.GetBytes(body);

            var parts = MultipartParser.Split(bodyBytes, boundary);
            Assert.AreEqual(0, parts.Count);
        }
    }
}