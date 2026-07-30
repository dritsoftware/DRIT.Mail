namespace DRIT.Mail.Rfc.VCard.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.VCard;
    using DRIT.Mail.Rfc.VCard.Parsing;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class VCardPropertyParserTests
    {
        [TestMethod]
        public void ParseSimpleProperty()
        {
            var prop = VCardPropertyParser.Parse("FN:John Doe");
            Assert.AreEqual("FN", prop.Name);
            Assert.AreEqual("John Doe", prop.Value);
            Assert.AreEqual(0, prop.Parameters.Count);
        }

        [TestMethod]
        public void ParsePropertyWithSingleParameter()
        {
            var prop = VCardPropertyParser.Parse("TEL;TYPE=work:+1-555-1234");
            Assert.AreEqual("TEL", prop.Name);
            Assert.AreEqual("+1-555-1234", prop.Value);
            Assert.AreEqual(1, prop.Parameters.Count);
            Assert.AreEqual("TYPE", prop.Parameters[0].Name);
            Assert.AreEqual("work", prop.Parameters[0].Value);
        }

        [TestMethod]
        public void ParsePropertyWithMultipleParameters()
        {
            var prop = VCardPropertyParser.Parse("ADR;TYPE=work;PREF=1:;;123 Main St;Springfield;IL;62701;USA");
            Assert.AreEqual("ADR", prop.Name);
            Assert.AreEqual(2, prop.Parameters.Count);
            Assert.AreEqual("work", prop.Parameters[0].Value);
            Assert.AreEqual("1", prop.Parameters[1].Value);
        }

        [TestMethod]
        public void ParsePropertyWithQuotedParameterValue()
        {
            var prop = VCardPropertyParser.Parse("ADR;LABEL=\"123 Main St\\nSpringfield\":;;123 Main St;Springfield;;;");
            Assert.AreEqual("ADR", prop.Name);
            Assert.AreEqual(1, prop.Parameters.Count);
            Assert.AreEqual("LABEL", prop.Parameters[0].Name);
            Assert.AreEqual("123 Main St\\nSpringfield", prop.Parameters[0].Value);
        }

        [TestMethod]
        public void ParsePropertyWithCommaSeparatedTypeValues()
        {
            var prop = VCardPropertyParser.Parse("TEL;TYPE=work,voice:+1-555-1234");
            Assert.AreEqual(2, prop.Parameters.Count);
            Assert.AreEqual("work", prop.Parameters[0].Value);
            Assert.AreEqual("voice", prop.Parameters[1].Value);
        }

        [TestMethod]
        public void ParseVCard21BareTypeParameters()
        {
            var prop = VCardPropertyParser.Parse("TEL;WORK;VOICE:+1-555-1234");
            Assert.AreEqual("TEL", prop.Name);
            Assert.AreEqual(2, prop.Parameters.Count);
            Assert.AreEqual("WORK", prop.Parameters[0].Name);
            Assert.AreEqual(string.Empty, prop.Parameters[0].Value);
            Assert.AreEqual("VOICE", prop.Parameters[1].Name);
        }

        [TestMethod]
        public void ParsePropertyWithNoValue()
        {
            var prop = VCardPropertyParser.Parse("VERSION");
            Assert.AreEqual("VERSION", prop.Name);
            Assert.AreEqual(string.Empty, prop.Value);
        }

        [TestMethod]
        public void ParsePropertyWithColonInValue()
        {
            var prop = VCardPropertyParser.Parse("URL:http://example.com:8080/path");
            Assert.AreEqual("URL", prop.Name);
            Assert.AreEqual("http://example.com:8080/path", prop.Value);
        }

        [TestMethod]
        public void ParsePropertyWithSemicolonInQuotedParameter()
        {
            var prop = VCardPropertyParser.Parse("ADR;LABEL=\"a;b;c\":value");
            Assert.AreEqual("ADR", prop.Name);
            Assert.AreEqual(1, prop.Parameters.Count);
            Assert.AreEqual("a;b;c", prop.Parameters[0].Value);
            Assert.AreEqual("value", prop.Value);
        }

        [TestMethod]
        public void GetTypeValuesFromExplicitTypeParameter()
        {
            var prop = VCardPropertyParser.Parse("TEL;TYPE=work,voice:+1-555-1234");
            var types = VCardPropertyParser.GetTypeValues(prop.Parameters);
            CollectionAssert.AreEqual(new[] { "work", "voice" }, System.Linq.Enumerable.ToList(types));
        }

        [TestMethod]
        public void GetTypeValuesFromVCard21BareTypes()
        {
            var prop = VCardPropertyParser.Parse("TEL;WORK;VOICE:+1-555-1234");
            var types = VCardPropertyParser.GetTypeValues(prop.Parameters);
            CollectionAssert.AreEqual(new[] { "WORK", "VOICE" }, System.Linq.Enumerable.ToList(types));
        }

        [TestMethod]
        public void SplitStructuredRespectsEscapedDelimiters()
        {
            string[] parts = VCardPropertyParser.SplitStructured("a\\;b;c", ';');
            Assert.AreEqual(2, parts.Length);
            Assert.AreEqual("a\\;b", parts[0]);
            Assert.AreEqual("c", parts[1]);
        }

        [TestMethod]
        public void SplitStructuredHandlesEmptyComponents()
        {
            string[] parts = VCardPropertyParser.SplitStructured("a;;c", ';');
            Assert.AreEqual(3, parts.Length);
            Assert.AreEqual("a", parts[0]);
            Assert.AreEqual(string.Empty, parts[1]);
            Assert.AreEqual("c", parts[2]);
        }
    }
}