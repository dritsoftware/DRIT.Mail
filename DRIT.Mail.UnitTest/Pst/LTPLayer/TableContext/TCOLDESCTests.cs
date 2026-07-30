using System.IO;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.LTPLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DRIT.Mail.Pst.LTPLayer.TableContext;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer
{
    [TestClass]
    public class TCOLDESCTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var tableColumn = new TCOLDESC();
            tableColumn.PropertyIdentifier = Constants.PidTagReplItemid;
            tableColumn.PropertyType = PropertyType.PtypBinary;
            tableColumn.ibData = 20;
            tableColumn.cbData = 4;
            tableColumn.iBit = 6;

            var actual = new TCOLDESC();

            using (var stream = new MemoryStream())
            {
                tableColumn.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(Constants.PidTagReplItemid, actual.PropertyIdentifier);
            Assert.AreEqual(PropertyType.PtypBinary, actual.PropertyType);
            Assert.AreEqual(20, actual.ibData);
            Assert.AreEqual(4, actual.cbData);
            Assert.AreEqual(6, actual.iBit);
        }
    }
}
