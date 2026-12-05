namespace DRIT.Mail.Pst.UnitTest.NDBLayer
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DataBlockBidsTests
    {
        [DataTestMethod]
        [DataRow(1, 1)]
        [DataRow(1, 2)]
        public void GetDataBlockBids_OfADataBlockWhoseContentLooksLikeAnXBlockHeader_IsTheBlockItself(int first, int second)
        {
            // Without encoding the stored bytes are the content: this one starts like the header of an X or XX block.
            using (var file = PstFile.CreateBlank(new MemoryStream(), new PstCreateArguments { Encryption = PstEncryption.None }))
            {
                var content = new byte[200];
                content[0] = (byte)first;
                content[1] = (byte)second;
                var entry = file.NodeDatabase.WriteBlockData(content, true);

                var bids = file.NodeDatabase.GetDataBlockBids(entry.BlockReference.BlockIdValue).ToArray();

                CollectionAssert.AreEqual(new[] { entry.BlockReference.BlockIdValue }, bids);
            }
        }
    }
}
