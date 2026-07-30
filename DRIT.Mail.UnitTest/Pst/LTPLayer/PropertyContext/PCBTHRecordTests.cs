using System;
using System.IO;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.LTPLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DRIT.Mail.Pst.LTPLayer.PropertyContext;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer
{
    [TestClass]
    public class PCBTHRecordTests
    {
        [TestMethod]
        public void PropertyIdentifier_Type()
        {
            var record = new PCBTHRecord();

            record.PropIdValue = PropertyIdentifier.PidTagBody;
            record.PropTypeValue = PropertyType.PtypString;

            Assert.AreEqual(PropertyIdentifier.PidTagBody, record.PropIdValue);
            Assert.AreEqual(PropertyType.PtypString, record.PropTypeValue);
        }

        [TestMethod]
        public void Write_Read()
        {
            var record = new PCBTHRecord();
            record.wPropId = 0x0001;
            record.wPropType = 2;
            record.dwValueHnid = BitConverter.GetBytes(3);


            var actual = new PCBTHRecord();

            using (var stream = new MemoryStream())
            {
                record.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(0x0001, actual.wPropId);
            Assert.AreEqual(2, actual.wPropType);
            Assert.AreEqual(3, BitConverter.ToInt32(actual.dwValueHnid, 0));          
        }
    }
}
