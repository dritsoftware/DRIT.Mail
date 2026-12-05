namespace DRIT.Mail.Pst.UnitTest.LTPLayer.TableContext
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.LTPLayer.TableContext;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A table column is identified by its property ID and its type. A real Outlook file has a folder contents table
    ///     in which the same named property appears twice, as an integer and as a boolean; reading it used to fail with
    ///     "an item with the same key has already been added", which left the whole mailbox without folders.
    /// </summary>
    [TestClass]
    public class TcinfoDuplicatePropertyIdTests
    {
        private const ushort PtypInteger32 = 0x0003;

        private const ushort PtypBoolean = 0x000B;

        private const ushort PtypString = 0x001F;

        private static byte[] TcinfoBytes()
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write((byte)0x7C);          // bType
                writer.Write((byte)3);             // cCols
                writer.Write((ushort)8);           // rgib[0]: end of the 4 and 8 byte columns
                writer.Write((ushort)8);           // rgib[1]: end of the 2 byte columns
                writer.Write((ushort)9);           // rgib[2]: end of the 1 byte columns
                writer.Write((ushort)10);          // rgib[3]: end of the cell existence bitmap
                writer.Write(0x20U);               // hidRowIndex
                writer.Write(0x40U);               // hnidRows
                writer.Write(0U);                  // hidIndex

                Column(writer, 0x3001, PtypString, 0, 4, 0);
                Column(writer, 0x8015, PtypInteger32, 4, 4, 1);
                Column(writer, 0x8015, PtypBoolean, 8, 1, 2);
                writer.Flush();
                return stream.ToArray();
            }
        }

        private static void Column(BinaryWriter writer, ushort id, ushort type, ushort ibData, byte cbData, byte iBit)
        {
            writer.Write((ushort)type);
            writer.Write(id);
            writer.Write(ibData);
            writer.Write(cbData);
            writer.Write(iBit);
        }

        private static TCINFO Read(byte[] bytes)
        {
            var tcinfo = new TCINFO();
            tcinfo.Read(new BinaryReader(new MemoryStream(bytes)));
            return tcinfo;
        }

        [TestMethod]
        public void Read_SamePropertyIdWithTwoTypes_KeepsBothColumns()
        {
            var tcinfo = Read(TcinfoBytes());

            Assert.AreEqual(3, tcinfo.Columns.Count);
            CollectionAssert.AreEqual(
                new[] { PtypString, PtypInteger32, PtypBoolean },
                tcinfo.Columns.Select(c => (ushort)c.PropertyType).ToArray());
        }

        [TestMethod]
        public void Read_SamePropertyIdWithTwoTypes_LookupByIdFindsTheFirstColumn()
        {
            var tcinfo = Read(TcinfoBytes());

            Assert.AreEqual(2, tcinfo.rgTCOLDESC.Count);
            Assert.AreEqual((PropertyType)PtypInteger32, tcinfo.rgTCOLDESC[0x8015].PropertyType);
            Assert.AreEqual((byte)4, tcinfo.rgTCOLDESC[0x8015].cbData);
        }

        [TestMethod]
        public void Write_AfterRead_ReproducesTheColumnDescriptors()
        {
            var original = TcinfoBytes();

            var written = Read(original).ToBytes();

            CollectionAssert.AreEqual(original, written, "A column must not be dropped when the table is written back.");
        }

        [TestMethod]
        public void ColumnLayout_IncludesEveryColumn()
        {
            var tcinfo = Read(TcinfoBytes());

            var columns = new TableContextColumns(tcinfo);

            Assert.AreEqual(3, columns.IbdataOrderedColumns.Count);
            Assert.AreEqual(3, columns.IbitOrderedColumns.Count);
            Assert.AreEqual(2, columns.FourAndEightByteColumns.Count);
            Assert.AreEqual(1, columns.OneByteColumns.Count);
        }

        [TestMethod]
        public void AddColumn_UpdatesTheColumnCountFromAllColumns()
        {
            var tcinfo = Read(TcinfoBytes());
            var columns = new TableContextColumns(tcinfo);

            columns.AddColumn(0x3002, (PropertyType)PtypString);

            Assert.AreEqual(4, tcinfo.cCols);
            Assert.AreEqual(4, tcinfo.Columns.Count);
        }
    }
}
