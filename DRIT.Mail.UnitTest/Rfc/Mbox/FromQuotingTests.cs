namespace DRIT.Mail.Rfc.Mbox.UnitTest
{
    using System;
    using System.Text;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class FromQuotingTests
    {
        [TestMethod]
        public void Quote_FromSpaceLine_GetsGreaterThanPrepended()
        {
            byte[] input = Encoding.ASCII.GetBytes("From sender@example.com\r\n");

            byte[] result = FromQuoting.Quote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual(">From sender@example.com\r\n", resultText);
        }

        [TestMethod]
        public void Quote_GreaterThanFromSpaceLine_GetsAdditionalGreaterThanPrepended()
        {
            byte[] input = Encoding.ASCII.GetBytes(">From quoted\r\n");

            byte[] result = FromQuoting.Quote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual(">>From quoted\r\n", resultText);
        }

        [TestMethod]
        public void Quote_DoubleGreaterThanFromSpaceLine_GetsAdditionalGreaterThanPrepended()
        {
            byte[] input = Encoding.ASCII.GetBytes(">>From double-quoted\r\n");

            byte[] result = FromQuoting.Quote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual(">>>From double-quoted\r\n", resultText);
        }

        [TestMethod]
        public void Quote_NormalLine_NotModified()
        {
            byte[] input = Encoding.ASCII.GetBytes("Hello, World!\r\n");

            byte[] result = FromQuoting.Quote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual("Hello, World!\r\n", resultText);
        }

        [TestMethod]
        public void Quote_GreaterThanNotFollowedByFrom_NotModified()
        {
            byte[] input = Encoding.ASCII.GetBytes(">Hello\r\n");

            byte[] result = FromQuoting.Quote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual(">Hello\r\n", resultText);
        }

        [TestMethod]
        public void Quote_EmptyLine_NotModified()
        {
            byte[] input = Encoding.ASCII.GetBytes("\r\n");

            byte[] result = FromQuoting.Quote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual("\r\n", resultText);
        }

        [TestMethod]
        public void Quote_MultiLine_OnlyFromLinesQuoted()
        {
            byte[] input = Encoding.ASCII.GetBytes("Line 1\r\nFrom line\r\nLine 3\r\n>From line\r\n");

            byte[] result = FromQuoting.Quote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual("Line 1\r\n>From line\r\nLine 3\r\n>>From line\r\n", resultText);
        }

        [TestMethod]
        public void Quote_EmptyInput_ReturnsEmpty()
        {
            byte[] input = Array.Empty<byte>();

            byte[] result = FromQuoting.Quote(input);

            Assert.AreEqual(0, result.Length);
        }

        [TestMethod]
        public void Quote_NullInput_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => FromQuoting.Quote(null!));
        }

        [TestMethod]
        public void Unquote_GreaterThanFromSpaceLine_StripsOneGreaterThan()
        {
            byte[] input = Encoding.ASCII.GetBytes(">From sender@example.com\r\n");

            byte[] result = FromQuoting.Unquote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual("From sender@example.com\r\n", resultText);
        }

        [TestMethod]
        public void Unquote_DoubleGreaterThanFromSpaceLine_StripsOneGreaterThan()
        {
            byte[] input = Encoding.ASCII.GetBytes(">>From quoted\r\n");

            byte[] result = FromQuoting.Unquote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual(">From quoted\r\n", resultText);
        }

        [TestMethod]
        public void Unquote_TripleGreaterThanFromSpaceLine_StripsOneGreaterThan()
        {
            byte[] input = Encoding.ASCII.GetBytes(">>>From double-quoted\r\n");

            byte[] result = FromQuoting.Unquote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual(">>From double-quoted\r\n", resultText);
        }

        [TestMethod]
        public void Unquote_FromSpaceLine_NotModified()
        {
            byte[] input = Encoding.ASCII.GetBytes("From sender@example.com\r\n");

            byte[] result = FromQuoting.Unquote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual("From sender@example.com\r\n", resultText);
        }

        [TestMethod]
        public void Unquote_NormalLine_NotModified()
        {
            byte[] input = Encoding.ASCII.GetBytes("Hello, World!\r\n");

            byte[] result = FromQuoting.Unquote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual("Hello, World!\r\n", resultText);
        }

        [TestMethod]
        public void Unquote_GreaterThanNotFollowedByFrom_NotModified()
        {
            byte[] input = Encoding.ASCII.GetBytes(">Hello\r\n");

            byte[] result = FromQuoting.Unquote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual(">Hello\r\n", resultText);
        }

        [TestMethod]
        public void Unquote_EmptyLine_NotModified()
        {
            byte[] input = Encoding.ASCII.GetBytes("\r\n");

            byte[] result = FromQuoting.Unquote(input);

            string resultText = Encoding.ASCII.GetString(result);
            Assert.AreEqual("\r\n", resultText);
        }

        [TestMethod]
        public void Unquote_EmptyInput_ReturnsEmpty()
        {
            byte[] input = Array.Empty<byte>();

            byte[] result = FromQuoting.Unquote(input);

            Assert.AreEqual(0, result.Length);
        }

        [TestMethod]
        public void Unquote_NullInput_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => FromQuoting.Unquote(null!));
        }

        [TestMethod]
        public void RoundTrip_FromSpaceLine_Lossless()
        {
            byte[] original = Encoding.ASCII.GetBytes("From sender@example.com\r\nBody line\r\n");

            byte[] quoted = FromQuoting.Quote(original);
            byte[] unquoted = FromQuoting.Unquote(quoted);

            string originalText = Encoding.ASCII.GetString(original);
            string unquotedText = Encoding.ASCII.GetString(unquoted);
            Assert.AreEqual(originalText, unquotedText);
        }

        [TestMethod]
        public void RoundTrip_GreaterThanFromSpaceLine_Lossless()
        {
            byte[] original = Encoding.ASCII.GetBytes(">From quoted\r\nBody line\r\n");

            byte[] quoted = FromQuoting.Quote(original);
            byte[] unquoted = FromQuoting.Unquote(quoted);

            string originalText = Encoding.ASCII.GetString(original);
            string unquotedText = Encoding.ASCII.GetString(unquoted);
            Assert.AreEqual(originalText, unquotedText);
        }

        [TestMethod]
        public void RoundTrip_DoubleGreaterThanFromSpaceLine_Lossless()
        {
            byte[] original = Encoding.ASCII.GetBytes(">>From double-quoted\r\nBody line\r\n");

            byte[] quoted = FromQuoting.Quote(original);
            byte[] unquoted = FromQuoting.Unquote(quoted);

            string originalText = Encoding.ASCII.GetString(original);
            string unquotedText = Encoding.ASCII.GetString(unquoted);
            Assert.AreEqual(originalText, unquotedText);
        }

        [TestMethod]
        public void RoundTrip_MultipleFromLines_Lossless()
        {
            byte[] original = Encoding.ASCII.GetBytes("From line 1\r\n>From line 2\r\n>>From line 3\r\nNormal line\r\n");

            byte[] quoted = FromQuoting.Quote(original);
            byte[] unquoted = FromQuoting.Unquote(quoted);

            string originalText = Encoding.ASCII.GetString(original);
            string unquotedText = Encoding.ASCII.GetString(unquoted);
            Assert.AreEqual(originalText, unquotedText);
        }

        [TestMethod]
        public void MatchesFromStarSpace_FromSpace_ReturnsTrue()
        {
            byte[] line = Encoding.ASCII.GetBytes("From sender@example.com");

            Assert.IsTrue(FromQuoting.MatchesFromStarSpace(line));
        }

        [TestMethod]
        public void MatchesFromStarSpace_GreaterThanFromSpace_ReturnsTrue()
        {
            byte[] line = Encoding.ASCII.GetBytes(">From sender@example.com");

            Assert.IsTrue(FromQuoting.MatchesFromStarSpace(line));
        }

        [TestMethod]
        public void MatchesFromStarSpace_NormalLine_ReturnsFalse()
        {
            byte[] line = Encoding.ASCII.GetBytes("Hello, World!");

            Assert.IsFalse(FromQuoting.MatchesFromStarSpace(line));
        }

        [TestMethod]
        public void MatchesFromStarSpace_GreaterThanNotFrom_ReturnsFalse()
        {
            byte[] line = Encoding.ASCII.GetBytes(">Hello");

            Assert.IsFalse(FromQuoting.MatchesFromStarSpace(line));
        }

        [TestMethod]
        public void MatchesFromStarSpace_EmptyLine_ReturnsFalse()
        {
            byte[] line = Array.Empty<byte>();

            Assert.IsFalse(FromQuoting.MatchesFromStarSpace(line));
        }

        [TestMethod]
        public void IsMboxrdQuoted_GreaterThanFromSpace_ReturnsTrue()
        {
            byte[] line = Encoding.ASCII.GetBytes(">From sender@example.com");

            Assert.IsTrue(FromQuoting.IsMboxrdQuoted(line));
        }

        [TestMethod]
        public void IsMboxrdQuoted_FromSpace_ReturnsFalse()
        {
            byte[] line = Encoding.ASCII.GetBytes("From sender@example.com");

            Assert.IsFalse(FromQuoting.IsMboxrdQuoted(line));
        }

        [TestMethod]
        public void IsMboxrdQuoted_GreaterThanNotFrom_ReturnsFalse()
        {
            byte[] line = Encoding.ASCII.GetBytes(">Hello");

            Assert.IsFalse(FromQuoting.IsMboxrdQuoted(line));
        }
    }
}