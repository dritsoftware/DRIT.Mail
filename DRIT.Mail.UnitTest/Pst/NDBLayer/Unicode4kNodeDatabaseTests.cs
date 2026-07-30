namespace DRIT.Mail.Pst.UnitTest.NDBLayer
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Unicode4kNodeDatabaseTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var value = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
            using (var stream = new MemoryStream())
            {
                var expectedFile = PstFile.CreateBlank(stream,new PstCreateArguments(ClientSignatureType.Ost,NdbVersion.Unicode4k));

                var node1 = expectedFile.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                var node2 = expectedFile.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                expectedFile.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_FOLDER);

                expectedFile.NodeDatabase.SetNodeData(node1,value);
                expectedFile.NodeDatabase.SetNodeData(node2,value);
                
                expectedFile.Write();
                
                var actualFile = new PstFile(stream);

                Assert.AreEqual(expectedFile.NodeDatabase.Blocks.Count, actualFile.NodeDatabase.Blocks.Count);
                Assert.AreEqual(expectedFile.NodeDatabase.Nodes.Count, actualFile.NodeDatabase.Nodes.Count);
            }
        }
    }
}
