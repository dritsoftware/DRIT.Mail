namespace DRIT.Mail.Rfc.Dkim.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Dkim;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DkimCanonicalizerTests
    {
        // ===== Header canonicalization (RFC 6376 §3.4.1, §3.4.2) =====

        [TestMethod]
        public void Header_Simple_PreservesValueAndTerminatesWithCrlf()
        {
            byte[] header = Encoding.ASCII.GetBytes("A: X\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeHeader(header, DkimCanonicalizationMode.Simple);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("A: X\r\n"), result);
        }

        [TestMethod]
        public void Header_Simple_AddsCrlfIfMissing()
        {
            byte[] header = Encoding.ASCII.GetBytes("A: X");

            byte[] result = DkimCanonicalizer.CanonicalizeHeader(header, DkimCanonicalizationMode.Simple);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("A: X\r\n"), result);
        }

        [TestMethod]
        public void Header_Relaxed_LowercasesName_RemovesTrailingWhitespace()
        {
            // RFC 6376 §3.4.2 example: "A: X \r\n" → "a:X\r\n"
            byte[] header = Encoding.ASCII.GetBytes("A: X \r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeHeader(header, DkimCanonicalizationMode.Relaxed);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("a:X\r\n"), result);
        }

        [TestMethod]
        public void Header_Relaxed_RemovesWhitespaceAroundColon()
        {
            // RFC 6376 §3.4.2 example: "A : X\r\n" → "a:X\r\n"
            byte[] header = Encoding.ASCII.GetBytes("A : X\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeHeader(header, DkimCanonicalizationMode.Relaxed);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("a:X\r\n"), result);
        }

        [TestMethod]
        public void Header_Relaxed_ReducesInternalWhitespace()
        {
            // RFC 6376 §3.4.2 example: "A:X \t Y\r\n" → "a:X Y\r\n"
            byte[] header = Encoding.ASCII.GetBytes("A:X \t Y\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeHeader(header, DkimCanonicalizationMode.Relaxed);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("a:X Y\r\n"), result);
        }

        [TestMethod]
        public void Header_Relaxed_UnfoldsFoldingWhitespace()
        {
            // Folded header: "A: X\r\n\tY\r\n" → "a:X Y\r\n"
            byte[] header = Encoding.ASCII.GetBytes("A: X\r\n\tY\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeHeader(header, DkimCanonicalizationMode.Relaxed);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("a:X Y\r\n"), result);
        }

        [TestMethod]
        public void Header_Relaxed_BasicExample()
        {
            // RFC 6376 §3.4.2 example: "A: X\r\n" → "a:X\r\n"
            byte[] header = Encoding.ASCII.GetBytes("A: X\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeHeader(header, DkimCanonicalizationMode.Relaxed);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("a:X\r\n"), result);
        }

        // ===== Body canonicalization (RFC 6376 §3.4.3, §3.4.4) =====

        [TestMethod]
        public void Body_Simple_RemovesTrailingEmptyLines()
        {
            // RFC 6376 §3.4.3: the empty lines at the end go, and an empty body is one CRLF
            byte[] body = Encoding.ASCII.GetBytes("\r\n\r\n\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Simple, null);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("\r\n"), result);
        }

        [TestMethod]
        public void Body_Simple_EnsuresSingleTrailingCrlf()
        {
            // "Line 1 CRLF CRLF CRLF" → "Line 1 CRLF"
            byte[] body = Encoding.ASCII.GetBytes("Line 1\r\n\r\n\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Simple, null);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("Line 1\r\n"), result);
        }

        [TestMethod]
        public void Body_Simple_EmptyBodyIsOneCrlf()
        {
            byte[] body = Array.Empty<byte>();

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Simple, null);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("\r\n"), result);
        }

        [TestMethod]
        public void Body_Simple_NoTrailingCrlf_AddsOne()
        {
            // "Line 1" → "Line 1 CRLF"
            byte[] body = Encoding.ASCII.GetBytes("Line 1");

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Simple, null);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("Line 1\r\n"), result);
        }

        [TestMethod]
        public void Body_Relaxed_RemovesTrailingEmptyLines()
        {
            // RFC 6376 §3.4.4: "CRLF CRLF CRLF" → (empty)
            byte[] body = Encoding.ASCII.GetBytes("\r\n\r\n\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Relaxed, null);

            CollectionAssert.AreEqual(Array.Empty<byte>(), result);
        }

        [TestMethod]
        public void Body_Relaxed_ReducesInternalWhitespace()
        {
            // RFC 6376 §3.4.4 example: "  Hello  World  CRLF" → " Hello WorldCRLF"
            byte[] body = Encoding.ASCII.GetBytes("  Hello  World  \r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Relaxed, null);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes(" Hello World\r\n"), result);
        }

        [TestMethod]
        public void Body_Relaxed_RemovesTrailingWhitespacePerLine()
        {
            // "Line 1 CRLF CRLF CRLF" → "Line 1CRLF"
            byte[] body = Encoding.ASCII.GetBytes("Line 1 \r\n\r\n\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Relaxed, null);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("Line 1\r\n"), result);
        }

        [TestMethod]
        public void Body_Relaxed_MultipleLines()
        {
            // "Line 1 CRLF Line 2" → "Line 1CRLFLine 2CRLF"
            byte[] body = Encoding.ASCII.GetBytes("Line 1\r\nLine 2");

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Relaxed, null);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("Line 1\r\nLine 2\r\n"), result);
        }

        [TestMethod]
        public void Body_Relaxed_EmptyBodyStaysEmpty()
        {
            byte[] body = Array.Empty<byte>();

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Relaxed, null);

            CollectionAssert.AreEqual(Array.Empty<byte>(), result);
        }

        // ===== Body length (l= tag) =====

        [TestMethod]
        public void Body_BodyLength_TruncatesCanonicalizedBody()
        {
            byte[] body = Encoding.ASCII.GetBytes("Hello World\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Simple, 5);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("Hello"), result);
        }

        [TestMethod]
        public void Body_BodyLength_LargerThanBody_ReturnsFullBody()
        {
            byte[] body = Encoding.ASCII.GetBytes("Hello\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Simple, 100);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("Hello\r\n"), result);
        }

        [TestMethod]
        public void Body_BodyLength_Null_ReturnsFullBody()
        {
            byte[] body = Encoding.ASCII.GetBytes("Hello\r\n\r\n");

            byte[] result = DkimCanonicalizer.CanonicalizeBody(body, DkimCanonicalizationMode.Simple, null);

            CollectionAssert.AreEqual(Encoding.ASCII.GetBytes("Hello\r\n"), result);
        }
    }
}