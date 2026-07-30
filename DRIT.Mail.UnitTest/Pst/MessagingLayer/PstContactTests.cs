namespace DRIT.Mail.Pst.UnitTest.MessagingLayer
{
    using System.IO;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PstContactTests
    {
        [TestMethod]
        public void Construct_New()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(fileStream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);

                var propertyContext = PropertyContextReaderWriter.Create(file.NodeDatabase, node);
                var mapiPropertyReaderWriter = new PropertyContextMapiPropertyReaderWriter(propertyContext, file.NamePropertyLookupMap);
                var pstContact = new PstMapiContact(mapiPropertyReaderWriter);

                Assert.IsNotNull(pstContact);
            }
        }

        [TestMethod]
        public void CreateNew_ReturnsInitializedPstContact()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);

                var propertyContext = PropertyContextReaderWriter.Create(file.NodeDatabase, node);
                var mapiPropertyReaderWriter = new PropertyContextMapiPropertyReaderWriter(propertyContext, file.NamePropertyLookupMap);
                var pstMapiContact = new PstMapiContact(mapiPropertyReaderWriter);

                var contact = DRIT.Mail.Pst.API.PstContact.CreateNew(pstMapiContact);

                Assert.IsNotNull(contact);
                Assert.AreSame(pstMapiContact, contact.PstMapiContact);
            }
        }

        [TestMethod]
        public void CreateNew_MapsContactProperties()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);

                var propertyContext = PropertyContextReaderWriter.Create(file.NodeDatabase, node);
                var mapiPropertyReaderWriter = new PropertyContextMapiPropertyReaderWriter(propertyContext, file.NamePropertyLookupMap);
                var pstMapiContact = new PstMapiContact(mapiPropertyReaderWriter);

                var contact = DRIT.Mail.Pst.API.PstContact.CreateNew(pstMapiContact);

                Assert.AreEqual(DRIT.Mail.Mapi.API.Messages.Importance.Normal, contact.Importance);
                Assert.AreEqual(DRIT.Mail.Mapi.API.Messages.Sensitivity.Normal, contact.Sensitivity);
                Assert.AreEqual(DRIT.Mail.Mapi.API.Messages.Priority.Normal, contact.Priority);
                Assert.AreEqual(true, contact.AlternateRecipientAllowed);
            }
        }
    }
}
