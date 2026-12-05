namespace DRIT.Mail.Mapi.UnitTest
{
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Mapi.Property;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The HTML body is property 0x1013: Outlook stores it as bytes in the code page of the message
    ///     (PidTagInternetCodepage), and the string form is the other one that is allowed.
    /// </summary>
    [TestClass]
    public class BodyHtmlTests
    {
        private const string Html = "<html><body><p>Árvíztűrő tükörfúrógép</p></body></html>";

        private StubMapiPropertyReaderWriter _storage;

        private MapiMessage _message;

        [TestInitialize]
        public void TestInitialize()
        {
            this._storage = new StubMapiPropertyReaderWriter();
            this._message = new MapiMessage(this._storage, this._storage);
        }

        [TestMethod]
        public void BodyHtml_StoredAsBytesInUtf8_IsReadAsText()
        {
            this._storage.SetValue(Constants.PidTagBodyHtml, PropertyType.PtypBinary, new UTF8Encoding(false).GetBytes(Html));
            this._message.InternetCodepage = 65001;

            Assert.AreEqual(Html, this._message.BodyHtml);
        }

        [TestMethod]
        public void BodyHtml_StoredAsBytesInAnotherCodePage_IsReadWithThatCodePage()
        {
            // Latin-2 (28592) has the letters of Hungarian that Latin-1 does not have.
            this._storage.SetValue(Constants.PidTagBodyHtml, PropertyType.PtypBinary, Encoding.GetEncoding(28592).GetBytes(Html));
            this._message.InternetCodepage = 28592;

            Assert.AreEqual(Html, this._message.BodyHtml);
        }

        [TestMethod]
        public void BodyHtml_StoredAsBytesWithoutACodePage_IsReadAsUtf8()
        {
            this._storage.SetValue(Constants.PidTagBodyHtml, PropertyType.PtypBinary, new UTF8Encoding(false).GetBytes(Html));

            Assert.AreEqual(Html, this._message.BodyHtml);
        }

        [TestMethod]
        public void BodyHtml_StoredWithAByteOrderMark_DoesNotHaveItInTheText()
        {
            var withMark = new byte[] { 0xEF, 0xBB, 0xBF }.Concat(new UTF8Encoding(false).GetBytes(Html)).ToArray();
            this._storage.SetValue(Constants.PidTagBodyHtml, PropertyType.PtypBinary, withMark);
            this._message.InternetCodepage = 65001;

            Assert.AreEqual(Html, this._message.BodyHtml);
        }

        [TestMethod]
        public void BodyHtml_StoredAsAString_IsReadAsText()
        {
            this._storage.SetValue(Constants.PidTagBodyHtml, PropertyType.PtypString, Encoding.Unicode.GetBytes(Html));

            Assert.AreEqual(Html, this._message.BodyHtml);
        }

        [TestMethod]
        public void BodyHtml_WhenThereIsNone_IsNull()
        {
            Assert.IsNull(this._message.BodyHtml);
        }

        [TestMethod]
        public void BodyHtml_Set_IsStoredAsUtf8BytesWithTheCodePage()
        {
            this._message.InternetCodepage = 28591;

            this._message.BodyHtml = Html;

            Assert.AreEqual(PropertyType.PtypBinary, this._storage.GetPropertyType(Constants.PidTagBodyHtml));
            CollectionAssert.AreEqual(new UTF8Encoding(false).GetBytes(Html), this._message.Html);
            Assert.AreEqual(65001, this._message.InternetCodepage);
            Assert.AreEqual(Html, this._message.BodyHtml);
        }

        [TestMethod]
        public void BodyHtml_SetToNull_RemovesIt()
        {
            this._message.BodyHtml = Html;

            this._message.BodyHtml = null;

            Assert.IsNull(this._message.BodyHtml);
            Assert.IsNull(this._message.Html);
        }
    }
}
