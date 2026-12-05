using System;

namespace DRIT.Mail.Pst.UnitTest.API
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Messages;

    [TestClass]
    public class MessageTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiMessage _mapiMessage;

        private Message _message;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiMessage = new MapiMessage(this._propertyStorage, this._propertyStorage);
            this._message = new Message(this._mapiMessage);
        }

        [TestMethod]
        public void Test()
        {
            this._message.AlternateRecipientAllowed = true;
            Assert.IsTrue(this._message.AlternateRecipientAllowed.Value);

            this._message.AutoForwarded = true;
            Assert.IsTrue(this._message.AutoForwarded.Value);

            this._message.Body = "TestBody";
            Assert.AreEqual("TestBody", this._message.Body);

            this._message.BodyFormat.PlainText = true;
            Assert.IsTrue(this._message.BodyFormat.PlainText);

            this._message.Categories = new[] { "Category1", "Category2" };
            Assert.AreEqual("Category1", this._message.Categories[0]);

            this._message.Codepage = 1250;
            Assert.AreEqual(1250, this._message.Codepage);
            Assert.AreEqual("windows-1250", this._message.Encoding.WebName);

            this._message.Companies = new[] { "Company1", "Company2" };
            Assert.AreEqual("Company1", this._message.Companies[0]);

            this._mapiMessage.CreationTime = new DateTime(2010, 2, 3, 2, 1, 7);
            Assert.AreEqual(new DateTime(2010, 2, 3, 2, 1, 7), this._message.CreationTime);

            this._message.LocaleId = 0x0409;
            Assert.AreEqual(0x0409, this._message.LocaleId);
            Assert.AreEqual("en-US", this._message.CultureInfo.Name);

            var recordKeyGuid = Guid.NewGuid();
            this._mapiMessage.RecordKey = recordKeyGuid.ToByteArray();

            Assert.AreEqual(recordKeyGuid.ToString(), this._message.EntryID);

            this._message.HtmlBody = "TestHtmlBody";
            Assert.AreEqual("TestHtmlBody",this._message.HtmlBody);

            this._message.Importance = Importance.High;
            Assert.AreEqual(Importance.High,this._message.Importance);

            this._message.InternetCodepage = 1252;
            Assert.AreEqual(1252, this._message.InternetCodepage);

            this._message.NoAging = true;
            Assert.IsTrue(this._message.NoAging.Value);

            this._message.Priority = Priority.Urgent;
            Assert.AreEqual(Priority.Urgent,this._message.Priority);

            this._message.Private = true;
            Assert.IsTrue(this._message.Private.Value);

            Assert.IsNotNull(this._message.Reminder);
            this._message.RetentionExpirationDate = new DateTime(2010, 2, 4, 2, 1, 7);
            Assert.AreEqual(new DateTime(2010, 2, 4, 2, 1, 7), this._message.RetentionExpirationDate);

            this._message.Sensitivity = Sensitivity.Private;
            Assert.AreEqual(Sensitivity.Private, this._message.Sensitivity);

            this._message.Size = 100;
            Assert.AreEqual(100, this._message.Size);

            Assert.IsNull(this._message.SideEffects);
            this._message.SideEffects = SideEffects.CannotUndoCopy;
            Assert.AreEqual(SideEffects.CannotUndoCopy, this._message.SideEffects);
            this._message.SideEffects = null;
            Assert.IsNull(this._message.SideEffects);
        }

        [TestMethod]
        public void TestMessageFlags()
        {
            this._mapiMessage.MessageFlags = 0;
            Assert.IsFalse(this._message.Flags.HasAttachments);
            Assert.IsFalse(this._message.Flags.IsRead);
            Assert.IsFalse(this._message.Flags.IsUnmodified);
            Assert.IsFalse(this._message.Flags.IsSubmitted);
            Assert.IsFalse(this._message.Flags.IsUnsent);
            Assert.IsFalse(this._message.Flags.IsFromMe);
            Assert.IsFalse(this._message.Flags.IsAssociated);
            Assert.IsFalse(this._message.Flags.IncludesRequestForResend);
            Assert.IsFalse(this._message.Flags.NotifyRead);
            Assert.IsFalse(this._message.Flags.NotifyUnread);
            Assert.IsFalse(this._message.Flags.IsFromInternet);
            Assert.IsFalse(this._message.Flags.IsUntrusted);

            this._message.Flags.HasAttachments = true;
            Assert.IsTrue(this._message.Flags.HasAttachments);

            this._message.Flags.IsRead = true;
            Assert.IsTrue(this._message.Flags.IsRead);
            Assert.IsFalse(this._message.UnRead);

            this._message.Flags.IsUnmodified = true;
            Assert.IsTrue(this._message.Flags.IsUnmodified);

            this._message.Flags.IsSubmitted = true;
            Assert.IsTrue(this._message.Flags.IsSubmitted);

            this._message.Flags.IsUnsent = true;
            Assert.IsTrue(this._message.Flags.IsUnsent);

            this._message.Flags.IsFromMe = true;
            Assert.IsTrue(this._message.Flags.IsFromMe);

            this._message.Flags.IsAssociated = true;
            Assert.IsTrue(this._message.Flags.IsAssociated);

            this._message.Flags.IncludesRequestForResend = true;
            Assert.IsTrue(this._message.Flags.IncludesRequestForResend);

            this._message.Flags.NotifyRead = true;
            Assert.IsTrue(this._message.Flags.NotifyRead);

            this._message.Flags.NotifyUnread = true;
            Assert.IsTrue(this._message.Flags.NotifyUnread);

            this._message.Flags.EverRead = true;
            Assert.IsTrue(this._message.Flags.EverRead);

            this._message.Flags.IsFromInternet = true;
            Assert.IsTrue(this._message.Flags.IsFromInternet);

            this._message.Flags.IsUntrusted = true;
            Assert.IsTrue(this._message.Flags.IsUntrusted);

            this._message.Flags.HasAttachments = false;
            Assert.IsFalse(this._message.Flags.HasAttachments);

            this._message.MessageClass = "TestMessageClass";
            Assert.AreEqual("TestMessageClass", this._message.MessageClass);

            this._message.Mileage = "TestMileage";
            Assert.AreEqual("TestMileage", this._message.Mileage);
        }

        [TestMethod]
        public void TestMessageStatus()
        {
            this._mapiMessage.MessageStatus = 0;
            Assert.IsFalse(this._message.IsConflict);
            Assert.IsFalse(this._message.MarkForDownload);
            Assert.IsFalse(this._message.IsRemoteDeletionMarked);

            this._message.IsConflict = true;
            Assert.IsTrue(this._message.IsConflict);

            this._message.MarkForDownload = true;
            Assert.IsTrue(this._message.MarkForDownload);

            this._message.IsRemoteDeletionMarked = true;
            Assert.IsTrue(this._message.IsRemoteDeletionMarked);

            this._message.MarkForDownload = false;
            Assert.IsFalse(this._message.MarkForDownload);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Set_Empty_MessageClass()
        {
            this._message.MessageClass = string.Empty;
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Set_MessageClass_larger_than_256()
        {
            this._message.MessageClass = new string('A',257);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Set_MessageClass_non_ASCII()
        {
            this._message.MessageClass = "íő";
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Set_MessageClass_ending_with_period()
        {
            this._message.MessageClass = "A.";
        }

        [TestMethod]
        public void Subject_Set_Get_RoundTrip()
        {
            this._message.Subject = "Test Subject";

            Assert.AreEqual("Test Subject", this._message.Subject);
        }

        [TestMethod]
        public void Subject_SetNull_RemovesTheSubject()
        {
            this._message.Subject = "Test Subject";

            this._message.Subject = null;

            Assert.IsNull(this._message.Subject);
        }

        [TestMethod]
        public void LastModificationTime_Set_Get_RoundTrip()
        {
            var expectedTime = new DateTime(2024, 5, 20, 14, 30, 0);
            this._mapiMessage.LastModificationTime = expectedTime;

            Assert.AreEqual(expectedTime, this._message.LastModificationTime);
        }

        [TestMethod]
        public void LastModificationTime_SetViaMessage_Get_RoundTrip()
        {
            var expectedTime = new DateTime(2024, 5, 20, 14, 30, 0);
            this._message.LastModificationTime = expectedTime;

            Assert.AreEqual(expectedTime, this._message.LastModificationTime);
        }
    }
}
