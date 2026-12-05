namespace DRIT.Mail.Pst.UnitTest.NDBLayer
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A folder with thousands of messages has thousands of nodes. The node tree and the folder's contents table
    ///     have to hold all of them, whatever the count is relative to the page capacities.
    /// </summary>
    [TestClass]
    public class LargeFolderTests
    {
        private static void AssertEveryMessageSurvives(int count)
        {
            byte[] bytes;
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream);
                var folder = file.Folders.Top.AddSubFolder(Class.Mail, "Large");
                for (int i = 0; i < count; i++)
                {
                    folder.AddMapiMessage(new MapiMessage { Subject = "m" + i, MessageClass = "IPM.Note" });
                }

                file.Write();
                bytes = stream.ToArray();
            }

            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                var folder = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Large");
                var subjects = folder.GetMapiMessages().Select(m => m.Subject).ToList();

                Assert.AreEqual(count, subjects.Count, "messages read back");
                Assert.AreEqual(count, subjects.Distinct().Count(), "distinct messages");
                Assert.AreEqual(0, file.ValidationResults.Issues.Count, string.Join("; ", file.ValidationResults.Issues.Take(3).Select(i => i.Message)));
            }
        }

        [TestMethod]
        public void Write_FolderWithAFullNodeTreeLevel_KeepsEveryMessage()
        {
            // 15 nodes per leaf page, 20 pages per index page: 4,500 nodes used to be the limit of two levels.
            AssertEveryMessageSurvives(4500);
        }

        [TestMethod]
        public void Write_FolderBeyondTheOldNodeTreeLimit_KeepsEveryMessage()
        {
            AssertEveryMessageSurvives(5000);
        }

        [TestMethod]
        public void Write_FolderWithAnExactMultipleOfTheRowIndexLeafCapacity_Writes()
        {
            // The contents table row index holds 8 byte entries, 375 to an allocation: 1,500 is 4 full leaves.
            AssertEveryMessageSurvives(1500);
        }

        [TestMethod]
        public void RequiredPageLevels_FollowTheNumberOfLeafPages()
        {
            var unicode = NdbConfiguration.CreateUnicodeNdbConfiguration();

            // A node page holds 15 entries and an index page 20: 300 leaf pages are 15 index pages and a root.
            Assert.AreEqual(0, BtPagesManager.CalculateRequiredBTPageLevelsForNodes(15 * 20, unicode));
            Assert.AreEqual(2, BtPagesManager.CalculateRequiredBTPageLevelsForNodes(15 * 21, unicode));
            Assert.AreEqual(2, BtPagesManager.CalculateRequiredBTPageLevelsForNodes(15 * 400, unicode));
            Assert.AreEqual(3, BtPagesManager.CalculateRequiredBTPageLevelsForNodes(15 * 400 + 1, unicode));
            Assert.AreEqual(3, BtPagesManager.CalculateRequiredBTPageLevelsForNodes(15 * 8000, unicode));
            Assert.AreEqual(4, BtPagesManager.CalculateRequiredBTPageLevelsForNodes(15 * 8000 + 1, unicode));

            // A block page holds 20 entries.
            Assert.AreEqual(0, BtPagesManager.CalculateRequiredBTPageLevelsForBlocks(20 * 20, unicode));
            Assert.AreEqual(2, BtPagesManager.CalculateRequiredBTPageLevelsForBlocks(20 * 21, unicode));
            Assert.AreEqual(3, BtPagesManager.CalculateRequiredBTPageLevelsForBlocks(20 * 400 + 1, unicode));
        }
    }
}
