namespace DRIT.Mail.Msg.UnitTest
{
    using System.IO;

    using DRIT.Mail.Msg.UnitTest.TestData;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MsgMapiContactTests
    {
        [TestMethod]
        public void CreateMsgMapiContact()
        {
            using (var stream = new MemoryStream())
            {
                var contact = MsgMapiContact.Create(stream);
                
                TestContact.SetTestProperties(contact);
                contact.Save();
                stream.Position = 0;

                //this.AssertHeader(compoundDocument.Header);
                //this.AssertRootStorage(compoundDocument.RootStorage);
                //this.AssertPropertyStreamEntry(compoundDocument.RootStorage.Members["__properties_version1.0"]);

                var loadedContact = MsgMapiContact.Load(stream);
                TestContact.AssertTestContact(loadedContact);
            }
        }
    }
}
