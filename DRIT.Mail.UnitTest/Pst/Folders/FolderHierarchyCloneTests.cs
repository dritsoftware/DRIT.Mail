namespace DRIT.Mail.Pst.UnitTest.Folders
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Copying the folders of one PST into another has to keep the structure of the source: the special folders
    ///     are merged by role, and folders that share a name stay under their own parent.
    /// </summary>
    [TestClass]
    public class FolderHierarchyCloneTests
    {
        private const long TopFolderNid = 0x8022;

        private static MapiMessage Message(string subject)
        {
            return new MapiMessage { Subject = subject, Body = subject, MessageClass = "IPM.Note" };
        }

        private static PstFile Clone(PstFile source)
        {
            var stream = new MemoryStream();
            var destination = PstFile.CreateBlank(stream);
            destination.From(source, new PstCloneOptions());
            destination.Write();
            return new PstFile(new MemoryStream(stream.ToArray()));
        }

        private static long Nid(CompositeFolder folder)
        {
            return folder.CompositeFolderNbtEntry.FolderNodeEntry.NidValue;
        }

        private static long ParentNid(CompositeFolder folder)
        {
            return folder.CompositeFolderNbtEntry.FolderNodeEntry.ParentNid.Value;
        }

        [TestMethod]
        public void From_SourceWithAnotherTopFolderName_MergesIntoTheTopFolderAndKeepsItsName()
        {
            PstFile source;
            using (var stream = new MemoryStream())
            {
                var created = new PstFile(stream);
                created.Folders.Top.DisplayName = "Archive 2015";
                created.Folders.Top.AddSubFolder(Class.Mail, "Inbox").AddMapiMessage(Message("one"));
                created.Write();
                source = new PstFile(new MemoryStream(stream.ToArray()));
            }

            var clone = Clone(source);

            var topFolders = clone.Folders.GetAllFoldersFlatDepthFirst().Where(f => Nid(f) == TopFolderNid).ToList();
            Assert.AreEqual(1, topFolders.Count, "There must be one top folder, not an extra empty one.");
            Assert.AreEqual("Archive 2015", topFolders[0].DisplayName);
            Assert.AreEqual("Archive 2015", clone.Folders.Top.DisplayName);

            var inbox = clone.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox");
            Assert.AreEqual(TopFolderNid, ParentNid(inbox), "The folder belongs under the top folder.");
            Assert.AreEqual("one", inbox.GetMapiMessages().Single().Subject);
        }

        [TestMethod]
        public void From_FoldersWithTheSameName_AreCopiedUnderTheirOwnParents()
        {
            PstFile source;
            using (var stream = new MemoryStream())
            {
                var created = new PstFile(stream);
                var top = created.Folders.Top;
                top.AddSubFolder(Class.Mail, "Inbox").AddMapiMessage(Message("in the top inbox"));
                var archive = top.AddSubFolder(Class.Mail, "Archive");
                archive.AddSubFolder(Class.Mail, "Inbox").AddMapiMessage(Message("in the archived inbox"));
                created.Write();
                source = new PstFile(new MemoryStream(stream.ToArray()));
            }

            var clone = Clone(source);

            var folders = clone.Folders.GetAllFoldersFlatDepthFirst().ToList();
            var archiveFolder = folders.Single(f => f.DisplayName == "Archive");
            var inboxes = folders.Where(f => f.DisplayName == "Inbox").ToList();
            Assert.AreEqual(2, inboxes.Count);

            var topInbox = inboxes.Single(f => ParentNid(f) == TopFolderNid);
            var nestedInbox = inboxes.Single(f => ParentNid(f) == Nid(archiveFolder));
            Assert.AreEqual("in the top inbox", topInbox.GetMapiMessages().Single().Subject);
            Assert.AreEqual("in the archived inbox", nestedInbox.GetMapiMessages().Single().Subject);
        }

        [TestMethod]
        public void From_SpecialFolders_AreNotDuplicated()
        {
            PstFile source;
            using (var stream = new MemoryStream())
            {
                var created = new PstFile(stream);
                created.Write();
                source = new PstFile(new MemoryStream(stream.ToArray()));
            }

            var clone = Clone(source);

            var names = clone.Folders.GetAllFoldersFlatDepthFirst().Select(f => f.DisplayName).ToList();
            Assert.AreEqual(1, names.Count(n => n == "Deleted Items"));
            Assert.AreEqual(1, names.Count(n => n == "Search Root"));
        }

        [TestMethod]
        public void MessageStore_OfAnOpenedFile_IsLoadedFromTheFile()
        {
            byte[] bytes;
            using (var stream = new MemoryStream())
            {
                var created = new PstFile(stream);
                created.MessageStore.DisplayName = "My data file";
                created.Write();
                bytes = stream.ToArray();
            }

            var opened = new PstFile(new MemoryStream(bytes));

            Assert.IsNotNull(opened.MessageStore, "An opened file used to report no message store.");
            Assert.AreEqual("My data file", opened.MessageStore.DisplayName);
            Assert.AreEqual(TopFolderNid, (long)opened.MessageStore.RootMailboxFolderNid.Value);
        }
    }
}
