using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.LTPLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DRIT.Mail.Pst.LTPLayer.TableContext;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer
{
    [TestClass]
    public class TableContextColumnsTests
    {
        [TestMethod]
        public void Existing_Columns()
        {
            var tcinfo = new TCINFO();
            TCINFOTests.AddColumns(tcinfo);

            var tableContextColumns = new TableContextColumns(tcinfo);

            Assert.AreEqual(12, tableContextColumns.FourAndEightByteColumns.Count);
            Assert.AreEqual(0, tableContextColumns.TwoByteColumns.Count);
            Assert.AreEqual(1, tableContextColumns.OneByteColumns.Count);

            Assert.AreEqual((ushort)PstPropertyTag.PidTagLtpRowId, tableContextColumns.IbitOrderedColumns[0].PropertyIdentifier);
            Assert.AreEqual(Constants.PidTagSubfolders, tableContextColumns.IbitOrderedColumns[5].PropertyIdentifier);

            Assert.AreEqual(Constants.PidTagSubfolders, tableContextColumns.IbdataOrderedColumns[12].PropertyIdentifier);
        }

        [TestMethod]
        public void AddColumns_Sample()
        {
            var tcinfo = new TCINFO();
            var tableContextColumns = new TableContextColumns(tcinfo);

            tableContextColumns.AddColumn((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32);
            tableContextColumns.AddColumn((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32);
            tableContextColumns.AddColumn(Constants.PidTagDisplayName, PropertyType.PtypString);
            tableContextColumns.AddColumn(Constants.PidTagContentCount, PropertyType.PtypInteger32);
            tableContextColumns.AddColumn(Constants.PidTagContentUnreadCount, PropertyType.PtypInteger32);
            tableContextColumns.AddColumn(Constants.PidTagSubfolders, PropertyType.PtypBoolean);
            tableContextColumns.AddColumn(Constants.PidTagReplItemid, PropertyType.PtypBinary);
            tableContextColumns.AddColumn(Constants.PidTagReplChangenum, PropertyType.PtypInteger64);
            tableContextColumns.AddColumn(Constants.PidTagReplVersionHistory, PropertyType.PtypBinary);
            tableContextColumns.AddColumn(Constants.PidTagReplFlags, PropertyType.PtypInteger32);
            tableContextColumns.AddColumn(Constants.PidTagContainerClass, PropertyType.PtypString);
            tableContextColumns.AddColumn((ushort)PstPropertyTag.PidTagPstHiddenCount, PropertyType.PtypInteger32);
            tableContextColumns.AddColumn((ushort)PstPropertyTag.PidTagPstHiddenUnread, PropertyType.PtypInteger32);

            Assert.AreEqual(Constants.PidTagSubfolders, tableContextColumns.IbdataOrderedColumns[12].PropertyIdentifier);

            Assert.AreEqual(52, tcinfo.rgib[0]);
            Assert.AreEqual(52, tcinfo.rgib[1]);
            Assert.AreEqual(53, tcinfo.rgib[2]);
            Assert.AreEqual(55, tcinfo.rgib[3]);
        }
    }
}
