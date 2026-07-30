namespace DRIT.Mail.Pst.UnitTest.API
{
    using System;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class EmailMessageTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiEmailMessage _mapiEmailMessage;

        private EmailMessage _emailMessage;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiEmailMessage = new MapiEmailMessage(this._propertyStorage, this._propertyStorage);
            this._emailMessage = new EmailMessage(this._mapiEmailMessage);
        }

        [TestMethod]
        public void ConversationId()
        {
            this._mapiEmailMessage.ConversationId = new byte[] { 1, 2 };
            Assert.AreEqual("0x0102", this._emailMessage.ConversationId);

            this._mapiEmailMessage.ConversationIndexTracking = false;
            Assert.AreEqual("0x0102", this._emailMessage.ConversationId);

            this._mapiEmailMessage.ConversationIndexTracking = true;
            Assert.AreEqual("0x0102", this._emailMessage.ConversationId);

            this._mapiEmailMessage.ConversationIndex = new byte[] { 3, 4 };
            Assert.AreEqual("0x0102", this._emailMessage.ConversationId);
        }

        [TestMethod]
        public void Sensitivity()
        {
            this._emailMessage.Sensitivity = Mapi.API.Messages.Sensitivity.Confidential;
            Assert.AreEqual(Mapi.API.Messages.Sensitivity.Confidential, this._emailMessage.Sensitivity);
            Assert.IsFalse(this._emailMessage.RecipientReassignmentProhibited.Value);

            this._emailMessage.Sensitivity = Mapi.API.Messages.Sensitivity.Personal;
            Assert.IsTrue(this._emailMessage.RecipientReassignmentProhibited.Value);

            this._emailMessage.Sensitivity = null;
            Assert.IsFalse(this._emailMessage.RecipientReassignmentProhibited.HasValue);
        }

        [TestMethod]
        public void Test()
        {
            this._mapiEmailMessage.DisplayCc = "TestDisplayCc";
            Assert.AreEqual("TestDisplayCc", this._emailMessage.Cc);

            this._mapiEmailMessage.DisplayBcc = "TestDisplayBcc";
            Assert.AreEqual("TestDisplayBcc", this._emailMessage.Bcc);

            this._mapiEmailMessage.ConversationTopic = "TestConversationTopic";
            Assert.AreEqual("TestConversationTopic", this._emailMessage.ConversationTopic);
            //this._mapiEmailMessage.RtfCompressed = CLZF.DecompressRTF(rtfCompressedBytes)

            this._emailMessage.DeferredDeliveryTime = new DateTime(2010,1,2);
            Assert.AreEqual(new DateTime(2010, 1, 2),this._emailMessage.DeferredDeliveryTime);

            this._emailMessage.DeleteAfterSubmit = true;
            Assert.IsTrue(this._emailMessage.DeleteAfterSubmit.Value);

            this._emailMessage.ExpiryTime = new DateTime(2010, 1, 3);
            Assert.AreEqual(new DateTime(2010, 1, 3), this._emailMessage.ExpiryTime);

            Assert.IsNotNull(this._emailMessage.OriginalSender);
            this._emailMessage.OriginalSender.DisplayName = "TestOriginalSenderDisplayName";
            Assert.AreEqual("TestOriginalSenderDisplayName", this._emailMessage.OriginalSender.DisplayName);
            this._emailMessage.OriginalSender.AddressType = "TestOriginalSenderAddressType";
            Assert.AreEqual("TestOriginalSenderAddressType", this._emailMessage.OriginalSender.AddressType);
            this._emailMessage.OriginalSender.EmailAddress = "TestOriginalSenderEmailAddress";
            Assert.AreEqual("TestOriginalSenderEmailAddress", this._emailMessage.OriginalSender.EmailAddress);
            Assert.AreEqual("TESTORIGINALSENDERADDRESSTYPE:TESTORIGINALSENDEREMAILADDRESS\0", this._emailMessage.OriginalSender.SearchKey);

            Assert.IsNotNull(this._emailMessage.OriginalSentRepresenting);
            this._emailMessage.OriginalSentRepresenting.DisplayName = "TestOriginalSentRepresentingDisplayName";
            Assert.AreEqual("TestOriginalSentRepresentingDisplayName", this._emailMessage.OriginalSentRepresenting.DisplayName);
            this._emailMessage.OriginalSentRepresenting.AddressType = "TestOriginalSentRepresentingAddressType";
            Assert.AreEqual("TestOriginalSentRepresentingAddressType", this._emailMessage.OriginalSentRepresenting.AddressType);
            this._emailMessage.OriginalSentRepresenting.EmailAddress = "TestOriginalSentRepresentingEmailAddress";
            Assert.AreEqual("TestOriginalSentRepresentingEmailAddress", this._emailMessage.OriginalSentRepresenting.EmailAddress);
            Assert.AreEqual("TESTORIGINALSENTREPRESENTINGADDRESSTYPE:TESTORIGINALSENTREPRESENTINGEMAILADDRESS\0", this._emailMessage.OriginalSentRepresenting.SearchKey);

            this._emailMessage.OriginatorDeliveryReportRequested = true;
            Assert.IsTrue(this._emailMessage.OriginatorDeliveryReportRequested.Value);

            this._emailMessage.ReadReceiptRequested = true;
            Assert.IsTrue(this._emailMessage.ReadReceiptRequested.Value);

            Assert.IsNotNull(this._emailMessage.ReceivedBy);
            this._emailMessage.ReceivedBy.DisplayName = "TestReceivedByDisplayName";
            Assert.AreEqual("TestReceivedByDisplayName", this._emailMessage.ReceivedBy.DisplayName);
            this._emailMessage.ReceivedBy.AddressType = "TestReceivedByAddressType";
            Assert.AreEqual("TestReceivedByAddressType", this._emailMessage.ReceivedBy.AddressType);
            this._emailMessage.ReceivedBy.EmailAddress = "TestReceivedByEmailAddress";
            Assert.AreEqual("TestReceivedByEmailAddress", this._emailMessage.ReceivedBy.EmailAddress);
            Assert.AreEqual("TESTRECEIVEDBYADDRESSTYPE:TESTRECEIVEDBYEMAILADDRESS\0", this._emailMessage.ReceivedBy.SearchKey);

            Assert.IsNotNull(this._emailMessage.ReceivedBy.EntryId);

            Assert.IsNotNull(this._emailMessage.ReceivedRepresenting);
            this._emailMessage.ReceivedRepresenting.DisplayName = "TestReceivedRepresentingDisplayName";
            Assert.AreEqual("TestReceivedRepresentingDisplayName", this._emailMessage.ReceivedRepresenting.DisplayName);
            this._emailMessage.ReceivedRepresenting.AddressType = "TestReceivedRepresentingAddressType";
            Assert.AreEqual("TestReceivedRepresentingAddressType", this._emailMessage.ReceivedRepresenting.AddressType);
            this._emailMessage.ReceivedRepresenting.EmailAddress = "TestReceivedRepresentingEmailAddress";
            Assert.AreEqual("TestReceivedRepresentingEmailAddress", this._emailMessage.ReceivedRepresenting.EmailAddress);
            Assert.AreEqual("TESTRECEIVEDREPRESENTINGADDRESSTYPE:TESTRECEIVEDREPRESENTINGEMAILADDRESS\0", this._emailMessage.ReceivedRepresenting.SearchKey);

            Assert.IsNotNull(this._emailMessage.ReceivedOnBehalfOfEntryID);

            this._mapiEmailMessage.ReceivedRepresentingName = "TestReceivedRepresentingName";
            Assert.AreEqual("TestReceivedRepresentingName",this._emailMessage.ReceivedOnBehalfOfName);

            this._mapiEmailMessage.MessageDeliveryTime = new DateTime(2010, 1, 4);
            Assert.AreEqual(new DateTime(2010, 1, 4), this._emailMessage.ReceivedTime);

            this._emailMessage.RecipientReassignmentProhibited = true;
            Assert.IsTrue(this._emailMessage.RecipientReassignmentProhibited.Value);

            this._mapiEmailMessage.ReplyRecipientNames = "TestReplyRecipientNames";
            Assert.AreEqual("TestReplyRecipientNames",this._emailMessage.ReplyRecipientNames);

            Assert.IsNotNull(this._emailMessage.Sender);
            this._emailMessage.Sender.DisplayName = "TestSenderDisplayName";
            Assert.AreEqual("TestSenderDisplayName", this._emailMessage.Sender.DisplayName);
            this._emailMessage.Sender.AddressType = "TestSenderAddressType";
            Assert.AreEqual("TestSenderAddressType", this._emailMessage.Sender.AddressType);
            this._emailMessage.Sender.EmailAddress = "TestSenderEmailAddress";
            Assert.AreEqual("TestSenderEmailAddress", this._emailMessage.Sender.EmailAddress);
            Assert.AreEqual("TESTSENDERADDRESSTYPE:TESTSENDEREMAILADDRESS\0", this._emailMessage.Sender.SearchKey);

            Assert.IsNotNull(this._emailMessage.SentRepresenting);
            this._emailMessage.SentRepresenting.DisplayName = "TestSentRepresentingDisplayName";
            Assert.AreEqual("TestSentRepresentingDisplayName", this._emailMessage.SentRepresenting.DisplayName);
            this._emailMessage.SentRepresenting.AddressType = "TestSentRepresentingAddressType";
            Assert.AreEqual("TestSentRepresentingAddressType", this._emailMessage.SentRepresenting.AddressType);
            this._emailMessage.SentRepresenting.EmailAddress = "TestSentRepresentingEmailAddress";
            Assert.AreEqual("TestSentRepresentingEmailAddress", this._emailMessage.SentRepresenting.EmailAddress);
            Assert.AreEqual("TESTSENTREPRESENTINGADDRESSTYPE:TESTSENTREPRESENTINGEMAILADDRESS\0", this._emailMessage.SentRepresenting.SearchKey);

            Assert.IsFalse(this._emailMessage.HasForwarded);
            Assert.IsFalse(this._emailMessage.HasReplied);

            this._mapiEmailMessage.ClientSubmitTime = new DateTime(2010, 1, 5);
            Assert.AreEqual(new DateTime(2010, 1, 5), this._emailMessage.SentOn);

            this._emailMessage.Subject = "TestSubject";
            Assert.AreEqual("TestSubject", this._emailMessage.Subject);

            this._mapiEmailMessage.DisplayTo = "TestDisplayTo";
            Assert.AreEqual("TestDisplayTo",this._emailMessage.To);

            this._mapiEmailMessage.VerbResponse = "TestVerbResponse";
            Assert.AreEqual("TestVerbResponse", this._mapiEmailMessage.VerbResponse);
        }

        [TestMethod]
        public void Body_Set_Get_RoundTrip()
        {
            this._emailMessage.Body = "Test email body text.";

            Assert.AreEqual("Test email body text.", this._emailMessage.Body);
        }

        [TestMethod]
        public void Body_SetNull_GetReturnsNull()
        {
            this._emailMessage.Body = null;

            Assert.IsNull(this._emailMessage.Body);
        }

        [TestMethod]
        public void Recipients_Get_ReturnsNonNullList()
        {
            Assert.IsNotNull(this._mapiEmailMessage.Recipients);
        }

        [TestMethod]
        public void Attachments_Get_ReturnsNonNullList()
        {
            Assert.IsNotNull(this._mapiEmailMessage.Attachments);
        }
    }
}
