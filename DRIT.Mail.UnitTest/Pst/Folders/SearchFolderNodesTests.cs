namespace DRIT.Mail.Pst.UnitTest.Folders
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.LTPLayer.PropertyContext;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The search folder that every new file has is the one Outlook writes: the same nodes with the same properties
    ///     (read from files written by Outlook).
    /// </summary>
    [TestClass]
    public class SearchFolderNodesTests
    {
        private static ushort[] PropertyIds(PstFile file, uint nid)
        {
            var node = file.NodeDatabase.GetNode(nid).Value;
            var context = new PropertyContextReaderWriter(file.NodeDatabase, node);
            context.Read();
            return context.PropertyContextStorage.Records.Keys.OrderBy(k => k).ToArray();
        }

        [TestMethod]
        public void NewFile_HasTheSpamSearchFolderNodesOfAFileOfOutlook()
        {
            var stream = new MemoryStream();
            using (var file = new PstFile(stream))
            {
                file.Write();
            }

            using (var file = new PstFile(new MemoryStream(stream.ToArray())))
            {
                CollectionAssert.AreEqual(new ushort[] { 0x3001, 0x3602, 0x3603, 0x360A }, PropertyIds(file, 0x2223), "the search folder");
                CollectionAssert.AreEqual(new ushort[] { 0x660B }, PropertyIds(file, 0x2227), "its search criteria object");
                Assert.IsTrue(file.NodeDatabase.GetNode(0x2226).IsFound, "its update queue");
                Assert.IsTrue(file.NodeDatabase.GetNode(0x2230).IsFound, "its contents table");
            }
        }
    }
}
