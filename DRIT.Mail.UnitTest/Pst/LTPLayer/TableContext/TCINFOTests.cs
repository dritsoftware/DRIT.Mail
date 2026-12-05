using System.IO;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.LTPLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DRIT.Mail.Pst.LTPLayer.TableContext;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer
{
    [TestClass]
    public class TCINFOTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var tcinfo = CreateHierarchyTableSample();
            
            var actual = new TCINFO();

            using (var stream = new MemoryStream())
            {
                tcinfo.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(0x7C, actual.bType);
            Assert.AreEqual(0x0D, actual.cCols);
            Assert.AreEqual(20U, actual.hidIndex.Value);
            Assert.AreEqual(32U, actual.hidRowIndex.Value);
            Assert.AreEqual(128U, actual.hnidRows.Value);

            CollectionAssert.AreEqual(new ushort[] { 52, 52, 53, 55 }, actual.rgib);

            SampleTCTests.AssertColumns(actual);
        }

        internal static TCINFO CreateHierarchyTableSample()
        {
            var tcinfo = new TCINFO();
            tcinfo.bType = 0x7C;
            tcinfo.cCols = 0x0D;
            tcinfo.hidIndex = 20;
            tcinfo.hidRowIndex = 32;
            tcinfo.hnidRows = 128;
            tcinfo.rgib = new ushort[] { 52, 52, 53, 55 };

            AddColumns(tcinfo);

            return tcinfo;
        }

        internal static void AddColumns(TCINFO tcinfo)
        {
            tcinfo.rgTCOLDESC.Add(Constants.PidTagReplItemid,
                new TCOLDESC
                    {
                        PropertyIdentifier = Constants.PidTagReplItemid,
                        PropertyType = PropertyType.PtypBinary,
                        ibData = 20,
                        cbData = 4,
                        iBit = 6
                    });

            tcinfo.rgTCOLDESC.Add(Constants.PidTagReplChangenum,
                new TCOLDESC
                    {
                        PropertyIdentifier = Constants.PidTagReplChangenum,
                        PropertyType = PropertyType.PtypInteger64,
                        ibData = 24,
                        cbData = 8,
                        iBit = 7
                    });

            tcinfo.rgTCOLDESC.Add(Constants.PidTagReplVersionHistory,
                new TCOLDESC
                    {
                        PropertyIdentifier = Constants.PidTagReplVersionHistory,
                        PropertyType = PropertyType.PtypBinary,
                        ibData = 32,
                        cbData = 4,
                        iBit = 8
                    });

            tcinfo.rgTCOLDESC.Add(Constants.PidTagReplFlags,
                new TCOLDESC
                    {
                        PropertyIdentifier = Constants.PidTagReplFlags,
                        PropertyType = PropertyType.PtypInteger32,
                        ibData = 36,
                        cbData = 4,
                        iBit = 9
                    });

            tcinfo.rgTCOLDESC.Add(Constants.PidTagDisplayName,
                new TCOLDESC
                    {
                        PropertyIdentifier = Constants.PidTagDisplayName,
                        PropertyType = PropertyType.PtypString,
                        ibData = 8,
                        cbData = 4,
                        iBit = 2
                    });

            tcinfo.rgTCOLDESC.Add(Constants.PidTagContentCount,
                new TCOLDESC
                    {
                        PropertyIdentifier = Constants.PidTagContentCount,
                        PropertyType = PropertyType.PtypInteger32,
                        ibData = 12,
                        cbData = 4,
                        iBit = 3
                    });

            tcinfo.rgTCOLDESC.Add(Constants.PidTagContentUnreadCount,
                new TCOLDESC
                    {
                        PropertyIdentifier = Constants.PidTagContentUnreadCount,
                        PropertyType = PropertyType.PtypInteger32,
                        ibData = 16,
                        cbData = 4,
                        iBit = 4
                    });

            tcinfo.rgTCOLDESC.Add(Constants.PidTagSubfolders,
                new TCOLDESC
                {
                    PropertyIdentifier = Constants.PidTagSubfolders,
                    PropertyType = PropertyType.PtypBoolean,
                    ibData = 52,
                    cbData = 1,
                    iBit = 5
                });

            tcinfo.rgTCOLDESC.Add(Constants.PidTagContainerClass,
                new TCOLDESC
                {
                    PropertyIdentifier = Constants.PidTagContainerClass,
                    PropertyType = PropertyType.PtypString,
                    ibData = 40,
                    cbData = 4,
                    iBit = 10
                });

            tcinfo.rgTCOLDESC.Add((ushort)PstPropertyTag.PidTagPstHiddenCount,
                new TCOLDESC
                {
                    PropertyIdentifier = (ushort)PstPropertyTag.PidTagPstHiddenCount,
                    PropertyType = PropertyType.PtypInteger32,
                    ibData = 44,
                    cbData = 4,
                    iBit = 11
                });

            tcinfo.rgTCOLDESC.Add((ushort)PstPropertyTag.PidTagPstHiddenUnread,
                new TCOLDESC
                {
                    PropertyIdentifier = (ushort)PstPropertyTag.PidTagPstHiddenUnread,
                    PropertyType = PropertyType.PtypInteger32,
                    ibData = 48,
                    cbData = 4,
                    iBit = 12
                });

            tcinfo.rgTCOLDESC.Add((ushort)PstPropertyTag.PidTagLtpRowId,
                new TCOLDESC
                {
                    PropertyIdentifier = (ushort)PstPropertyTag.PidTagLtpRowId,
                    PropertyType = PropertyType.PtypInteger32,
                    ibData = 0,
                    cbData = 4,
                    iBit = 0
                });

            tcinfo.rgTCOLDESC.Add((ushort)PstPropertyTag.PidTagLtpRowVer,
                new TCOLDESC
                {
                    PropertyIdentifier = (ushort)PstPropertyTag.PidTagLtpRowVer,
                    PropertyType = PropertyType.PtypInteger32,
                    ibData = 4,
                    cbData = 4,
                    iBit = 1
                });

            // The column list holds every column; the dictionary above holds the first one of each property ID.
            foreach (var column in tcinfo.rgTCOLDESC.Values)
            {
                tcinfo.Columns.Add(column);
            }
        }
    }
}
