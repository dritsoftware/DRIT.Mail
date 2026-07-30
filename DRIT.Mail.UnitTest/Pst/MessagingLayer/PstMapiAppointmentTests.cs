namespace DRIT.Mail.Pst.UnitTest.MessagingLayer
{
    using System.IO;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PstMapiAppointmentTests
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
                var pstContact = new PstMapiAppointment(mapiPropertyReaderWriter);

                Assert.IsNotNull(pstContact);
            }
        }
    }
}
