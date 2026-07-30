namespace DRIT.Mail.Mapi.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MapiMessageTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiMessage _mapiMessage;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiMessage = new MapiMessage(this._propertyStorage, this._propertyStorage);
        }

        [TestMethod]
        public void MessageObjectProperties()
        {
            this._mapiMessage.HasAttachments = true;
            Assert.AreEqual(true, this._mapiMessage.HasAttachments);
            this._mapiMessage.HasAttachments = null;

            this._mapiMessage.MessageClass = "TestMessageClass";
            Assert.AreEqual("TestMessageClass", this._mapiMessage.MessageClass);
            this._mapiMessage.MessageClass = null;

            this._mapiMessage.MessageCodepage = 1;
            Assert.AreEqual(1, this._mapiMessage.MessageCodepage);
            this._mapiMessage.MessageCodepage = null;

            this._mapiMessage.MessageLocaleId = 2;
            Assert.AreEqual(2, this._mapiMessage.MessageLocaleId);
            this._mapiMessage.MessageLocaleId = null;

            this._mapiMessage.MessageFlags = 3;
            Assert.AreEqual(3, this._mapiMessage.MessageFlags);
            this._mapiMessage.MessageFlags = null;

            this._mapiMessage.MessageSize = 4;
            Assert.AreEqual(4, this._mapiMessage.MessageSize);
            this._mapiMessage.MessageSize = null;

            this._mapiMessage.MessageStatus = 5;
            Assert.AreEqual(5, this._mapiMessage.MessageStatus);
            this._mapiMessage.MessageStatus = null;

            this._mapiMessage.SubjectPrefix = "TestSubjectPrefix";
            Assert.AreEqual("TestSubjectPrefix", this._mapiMessage.SubjectPrefix);
            this._mapiMessage.SubjectPrefix = null;

            this._mapiMessage.NormalizedSubject = "TestNormalizedSubject";
            Assert.AreEqual("TestNormalizedSubject", this._mapiMessage.NormalizedSubject);
            this._mapiMessage.NormalizedSubject = null;

            this._mapiMessage.Importance = 6;
            Assert.AreEqual(6,this._mapiMessage.Importance);

            this._mapiMessage.Priority = 7;
            Assert.AreEqual(7, this._mapiMessage.Priority);

            this._mapiMessage.Sensitivity = 8;
            Assert.AreEqual(8, this._mapiMessage.Sensitivity);

            this._mapiMessage.SmartNoAttach = true;
            Assert.IsTrue(this._mapiMessage.SmartNoAttach.Value);

            this._mapiMessage.Private = true;
            Assert.IsTrue(this._mapiMessage.Private.Value);

            this._mapiMessage.SideEffects = 9;
            Assert.AreEqual(9, this._mapiMessage.SideEffects);

            this._mapiMessage.Keywords = new string[] { "TestKeyword1", "TestKeyword2" };
            CollectionAssert.AreEqual(new string[] { "TestKeyword1", "TestKeyword2" }, this._mapiMessage.Keywords);

            this._mapiMessage.CommonStart = new DateTime(2010,1,2);
            Assert.AreEqual(new DateTime(2010, 1, 2), this._mapiMessage.CommonStart);

            this._mapiMessage.CommonEnd = new DateTime(2010, 1, 3);
            Assert.AreEqual(new DateTime(2010, 1, 3), this._mapiMessage.CommonEnd);

            this._mapiMessage.AutoForwarded = true;
            Assert.IsTrue(this._mapiMessage.AutoForwarded.Value);

            this._mapiMessage.AutoForwardComment = "TestAutoForwardComment";
            Assert.AreEqual("TestAutoForwardComment", this._mapiMessage.AutoForwardComment);

            this._mapiMessage.Categories = new string[] { "TestCategory1", "TestCategory2" };
            CollectionAssert.AreEqual(new string[] { "TestCategory1", "TestCategory2" }, this._mapiMessage.Categories);

            this._mapiMessage.Classification = "TestClassification";
            Assert.AreEqual("TestClassification", this._mapiMessage.Classification);

            this._mapiMessage.ClassificationDescription = "TestClassificationDescription";
            Assert.AreEqual("TestClassificationDescription", this._mapiMessage.ClassificationDescription);

            this._mapiMessage.Classified = true;
            Assert.IsTrue(this._mapiMessage.Classified.Value);

            this._mapiMessage.InternetReferences = "TestInternetReferences";
            Assert.AreEqual("TestInternetReferences", this._mapiMessage.InternetReferences);

            this._mapiMessage.InfoPathFormName = "TestInfoPathFormName";
            Assert.AreEqual("TestInfoPathFormName", this._mapiMessage.InfoPathFormName);

            this._mapiMessage.MimeSkeleton = new byte[]{1,2};
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiMessage.MimeSkeleton);

            this._mapiMessage.TnefCorrelationKey = new byte[] { 3, 4 };
            CollectionAssert.AreEqual(new byte[] { 3, 4 }, this._mapiMessage.TnefCorrelationKey);

            this._mapiMessage.AddressBookDisplayNamePrintable = "TestAddressBookDisplayNamePrintable";
            Assert.AreEqual("TestAddressBookDisplayNamePrintable", this._mapiMessage.AddressBookDisplayNamePrintable);

            this._mapiMessage.CreatorEntryId = new byte[] { 5, 6 };
            CollectionAssert.AreEqual(new byte[] { 5, 6 }, this._mapiMessage.CreatorEntryId);

            this._mapiMessage.LastModifierEntryId = new byte[] { 7, 8 };
            CollectionAssert.AreEqual(new byte[] { 7, 8 }, this._mapiMessage.LastModifierEntryId);

            this._mapiMessage.AgingDontAgeMe = true;
            Assert.IsTrue(this._mapiMessage.AgingDontAgeMe.Value);

            this._mapiMessage.CurrentVersion = 10;
            Assert.AreEqual(10, this._mapiMessage.CurrentVersion);

            this._mapiMessage.CurrentVersionName = "TestCurrentVersionName";
            Assert.AreEqual("TestCurrentVersionName", this._mapiMessage.CurrentVersionName);

            this._mapiMessage.AlternateRecipientAllowed = true;
            Assert.IsTrue(this._mapiMessage.AlternateRecipientAllowed.Value);

            this._mapiMessage.Responsibility = true;
            Assert.IsTrue(this._mapiMessage.Responsibility.Value);

            this._mapiMessage.Rowid = 11;
            Assert.AreEqual(11, this._mapiMessage.Rowid);

            this._mapiMessage.HasNamedProperties = true;
            Assert.IsTrue(this._mapiMessage.HasNamedProperties.Value);

            this._mapiMessage.RecipientOrder = 12;
            Assert.AreEqual(12, this._mapiMessage.RecipientOrder);

            this._mapiMessage.ContentBase = "TestContentBase";
            Assert.AreEqual("TestContentBase", this._mapiMessage.ContentBase);

            this._mapiMessage.AcceptLanguage = "TestAcceptLanguage";
            Assert.AreEqual("TestAcceptLanguage", this._mapiMessage.AcceptLanguage);

            this._mapiMessage.PurportedSenderDomain = "TestPurportedSenderDomain";
            Assert.AreEqual("TestPurportedSenderDomain", this._mapiMessage.PurportedSenderDomain);

            this._mapiMessage.StoreEntryId = new byte[] { 9, 10 };
            CollectionAssert.AreEqual(new byte[] { 9, 10 }, this._mapiMessage.StoreEntryId);

            this._mapiMessage.TrustSender = 13;
            Assert.AreEqual(13, this._mapiMessage.TrustSender);

            this._mapiMessage.Subject = "TestSubject";
            Assert.AreEqual("TestSubject", this._mapiMessage.Subject);

            this._mapiMessage.MessageRecipients = new byte[] { 11, 12 };
            CollectionAssert.AreEqual(new byte[] { 11, 12 }, this._mapiMessage.MessageRecipients);

            this._mapiMessage.ContentClass = "TestContentClass";
            Assert.AreEqual("TestContentClass", this._mapiMessage.ContentClass);

            this._mapiMessage.LocalCommitTime = new DateTime(2010, 1, 4);
            Assert.AreEqual(new DateTime(2010, 1, 4), this._mapiMessage.LocalCommitTime);

            this._mapiMessage.ContentType = "TestContentType";
            Assert.AreEqual("TestContentType", this._mapiMessage.ContentType);

            this._mapiMessage.CreatorName = "TestCreatorName";
            Assert.AreEqual("TestCreatorName", this._mapiMessage.CreatorName);

            this._mapiMessage.MessageAttachments = new byte[] { 13, 14 };
            CollectionAssert.AreEqual(new byte[] { 13, 14 }, this._mapiMessage.MessageAttachments);

            this._mapiMessage.Read = true;
            Assert.IsTrue(this._mapiMessage.Read.Value);

            this._mapiMessage.RecipientDisplayName = "TestRecipientDisplayName";
            Assert.AreEqual("TestRecipientDisplayName", this._mapiMessage.RecipientDisplayName);

            this._mapiMessage.RecipientEntryId = new byte[] { 15, 16 };
            CollectionAssert.AreEqual(new byte[] { 15, 16 }, this._mapiMessage.RecipientEntryId);
        }

    }
}
