namespace DRIT.Mail.Pst.UnitTest.Folders
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.Folders;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Pst.PhysicalLayout;

    [TestClass]
    public class FolderHierarchyTests
    {
        [TestMethod]
        public void CreateMinimal()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);
                
                var folders = file.Folders.GetAllFoldersFlatDepthFirst().ToArray();

                Assert.AreEqual(4,folders.Length);

                file.Folders.Write();

                var otherFolderHierarchy = new FolderHierarchy(file);
                otherFolderHierarchy.SetExistingRoot();
                var otherFolders = otherFolderHierarchy.GetAllFoldersFlatDepthFirst().ToArray();
                Assert.AreEqual(4, otherFolders.Length);

                Assert.AreEqual("Top of Personal Folders", otherFolders[1].DisplayName);
            }
        }

        [TestMethod]
        public void CreateMinimal_Write_Read()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);
                
                var folders = file.Folders.GetAllFoldersFlatDepthFirst().ToArray();

                Assert.AreEqual(4, folders.Length);

                file.Write();

                fileStream.Position = 0;
                var otherFile = new PstFile(fileStream);

                var otherFolders = otherFile.Folders.GetAllFoldersFlatDepthFirst().ToArray();
                Assert.AreEqual(4, otherFolders.Length);

                Assert.AreEqual("Top of Personal Folders", otherFolders[1].DisplayName);
            }
        }

        [TestMethod]
        public void CreateMinimal_AddNew_Write_Read()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);
                

                var folders = file.Folders.GetAllFoldersFlatDepthFirst().ToArray();
                Assert.AreEqual(4, folders.Length);
                var topFolder = file.Folders.GetFolderByDisplayName("Top of Personal Folders");

                topFolder.AddSubFolder(Class.Mail, "Inbox");
                file.Write();

                fileStream.Position = 0;
                var otherFile = new PstFile(fileStream);

                var otherFolders = otherFile.Folders.GetAllFoldersFlatDepthFirst().ToArray();
                Assert.AreEqual(5, otherFolders.Length);

                Assert.AreEqual("Top of Personal Folders", otherFolders[1].DisplayName);
            }
        }
    }
}
