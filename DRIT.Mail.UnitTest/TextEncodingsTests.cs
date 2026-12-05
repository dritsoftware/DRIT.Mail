namespace DRIT.Mail.UnitTest
{
    using System.Text;

    using DRIT.Mail.Rfc.Mime.Encodings;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class TextEncodingsTests
    {
        [DataTestMethod]
        [DataRow("windows-1250", 1250)]
        [DataRow("windows-1252", 1252)]
        [DataRow("iso-8859-2", 28592)]
        [DataRow("shift_jis", 932)]
        [DataRow("koi8-r", 20866)]
        public void Get_WindowsAndLegacyCharsets_AreAvailable(string name, int codePage)
        {
            Assert.AreEqual(codePage, TextEncodings.Get(name).CodePage);
            Assert.AreEqual(codePage, TextEncodings.Get(codePage).CodePage);
        }

        [TestMethod]
        public void Get_CentralEuropeanText_DecodesWithItsCodePage()
        {
            // 0xF5 is the letter o with double acute (Hungarian) in windows-1250 and in iso-8859-2.
            Assert.AreEqual("\u0151", TextEncodings.Get("windows-1250").GetString(new byte[] { 0xF5 }));
            Assert.AreEqual("\u0151", TextEncodings.Get("iso-8859-2").GetString(new byte[] { 0xF5 }));
        }

        [TestMethod]
        public void Get_UnknownName_Throws()
        {
            Assert.ThrowsException<System.ArgumentException>(() => TextEncodings.Get("no-such-charset"));
        }
    }
}
