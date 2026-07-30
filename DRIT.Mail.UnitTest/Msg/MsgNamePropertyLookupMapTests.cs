using System;
using DRIT.Mail.Mapi.NamePropertyLookup;

namespace DRIT.Mail.Msg.UnitTest
{
    using System.IO;

    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Msg.Office.Compound;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MsgNamePropertyLookupMapTests
    {
        [TestMethod]
        public void GetStorageId()
        {
            var nameId1 = new NAMEID();
            nameId1.wGuid = 4;
            nameId1.wPropIdx = 3;
            nameId1.dwPropertyID = 0;
            var actual1 = MsgNamePropertyLookupMap.GetStringStreamId(nameId1);
            Assert.AreEqual(0x1009.ToString("X4"),actual1.ToString("X4"));

            var nameId2 = new NAMEID();
            nameId2.wGuid = 5;
            nameId2.wPropIdx = 4;
            nameId2.dwPropertyID = 28;
            var actual2 = MsgNamePropertyLookupMap.GetStringStreamId(nameId2);
            Assert.AreEqual(0x1017.ToString("X4"), actual2.ToString("X4"));

            //72398937
        }

        [TestMethod]
        public void GetStorageId_dwPropertyID_Crc32()
        {
            var nameId1 = new NAMEID();
            nameId1.wGuid = 4;
            nameId1.wPropIdx = 3;
            nameId1.dwPropertyID = 72398937;
            var actual1 = MsgNamePropertyLookupMap.GetStringStreamId(nameId1);
            Assert.AreEqual(0x1009.ToString("X4"), actual1.ToString("X4"));

            Assert.AreEqual(72398937U,BitConverter.ToUInt32(new byte[]{0x59,0xB8,0x50,0x04},0));

            var nameId2 = new NAMEID();
            nameId2.wGuid = 5;
            nameId2.wPropIdx = 4;
            nameId2.dwPropertyID = BitConverter.ToUInt32(new byte[] { 0x0F, 0x3B, 0x3A, 0x90 }, 0);
            var actual2 = MsgNamePropertyLookupMap.GetStringStreamId(nameId2);
            Assert.AreEqual(0x100D.ToString("X4"), actual2.ToString("X4"));
        }


        [TestMethod]
        public void Write()
        {
            using (var stream = new MemoryStream())
            {
                var compoundFile = MsgCompoundFileFactory.CreateCompoundFileFactory().Create(stream);

                var toWritewMsgCompoundDocument = new MsgFile(compoundFile);
                toWritewMsgCompoundDocument.CreateNamedPropertyMappingStorage();

                var toWritePropertyLookupMap =
                    new MsgNamePropertyLookupMap(compoundFile,
                        compoundFile.GetRootStorage().GetStorage(MsgConstants.NamedPropertyMappingStorageName));

                this.AddTestPropertyIdentifiers(toWritePropertyLookupMap);

                toWritePropertyLookupMap.Write();


                var msgCompoundDocument = new MsgFile(compoundFile);
                var propertyLookupMap =
                    new MsgNamePropertyLookupMap(compoundFile,
                        compoundFile.GetRootStorage().GetStorage(MsgConstants.NamedPropertyMappingStorageName));
                propertyLookupMap.ReadValues();
            }
            
        }

        private void AddTestPropertyIdentifiers(MsgNamePropertyLookupMap propertyLookupMap)
        {
            propertyLookupMap.CreateOrGetPropertyIdentifier(Constants.PidLidHomeAddressCountryCode,
                PropertySetIdentifier.Address);

            propertyLookupMap.CreateOrGetPropertyIdentifier(Constants.PidNameKeywords);

            propertyLookupMap.CreateOrGetPropertyIdentifier(Constants.PidLidAppointmentColor,
                PropertySetIdentifier.Appointment);
        }
    }
}
