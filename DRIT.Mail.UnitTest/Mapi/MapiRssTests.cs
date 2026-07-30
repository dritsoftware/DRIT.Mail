namespace DRIT.Mail.Mapi.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MapiRssTests
    {
        private MapiRss _mapiRss;

        [TestInitialize]
        public void TestInitialize()
        {

            this._mapiRss = new MapiRss();
        }

        [TestMethod]
        public void Properties()
        {
            var guid = Guid.NewGuid();
            this._mapiRss.PostRssChannelLink = "TestPostRssChannelLink";
            this._mapiRss.PostRssItemLink = "TestPostRssItemLink";
            this._mapiRss.PostRssItemHash = 2;
            this._mapiRss.PostRssItemGuid = guid.ToString();
            this._mapiRss.PostRssChannel = "TestPostRssChannel";
            this._mapiRss.PostRssItemXml = "TestPostRssItemXml";
            this._mapiRss.PostRssSubscription = "TestPostRssSubscription";
            this._mapiRss.MessageDeliveryTime = new DateTime(2010,1,2);
            this._mapiRss.SenderName = "TestSenderName";
            this._mapiRss.SenderEmailAddress = "TestSenderEmailAddress";
            this._mapiRss.SentRepresentingName = "TestSentRepresentingName";
            this._mapiRss.SentRepresentingEmailAddress = "TestSentRepresentingEmailAddress";

            Assert.AreEqual("TestPostRssChannelLink", this._mapiRss.PostRssChannelLink);
            Assert.AreEqual("TestPostRssItemLink", this._mapiRss.PostRssItemLink);
            Assert.AreEqual(2, this._mapiRss.PostRssItemHash);
            Assert.AreEqual(guid.ToString(), this._mapiRss.PostRssItemGuid);
            Assert.AreEqual("TestPostRssChannel", this._mapiRss.PostRssChannel);
            Assert.AreEqual("TestPostRssSubscription", this._mapiRss.PostRssSubscription);
            Assert.AreEqual(new DateTime(2010, 1, 2), this._mapiRss.MessageDeliveryTime);
            Assert.AreEqual("TestSenderName", this._mapiRss.SenderName);
            Assert.AreEqual("TestSenderEmailAddress", this._mapiRss.SenderEmailAddress);
            Assert.AreEqual("TestSentRepresentingName", this._mapiRss.SentRepresentingName);
            Assert.AreEqual("TestSentRepresentingEmailAddress", this._mapiRss.SentRepresentingEmailAddress);
        }
    }
}
