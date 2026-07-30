using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.LTPLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DRIT.Mail.Pst.Shared.Bytes;
using DRIT.Mail.Pst.LTPLayer.TableContext;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer
{
    [TestClass]
    public class TableRowTests
    {
        [TestMethod]
        public void Construct_tcInfo()
        {
            var tcInfo = TCINFOTests.CreateHierarchyTableSample();
            var tableRow = new TableRow(tcInfo);

            Assert.IsNotNull(tableRow.RowValues);
            Assert.IsNotNull(tableRow.HeapOrSubnodeValues);

            Assert.AreEqual(2,tableRow.rgbCEB.Length);

            var rgbCEBBits = new BitInfoList(tableRow.rgbCEB).ToString();
            Assert.IsNotNull(rgbCEBBits);
            Assert.IsTrue(tableRow.GetCellExists((ushort)PstPropertyTag.PidTagLtpRowId));
            Assert.IsTrue(tableRow.GetCellExists((ushort)PstPropertyTag.PidTagLtpRowVer));
        }
    }
}
