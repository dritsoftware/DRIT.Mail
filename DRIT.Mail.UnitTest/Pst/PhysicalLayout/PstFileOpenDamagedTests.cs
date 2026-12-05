namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A PST whose folder hierarchy cannot be read opens with no top folder. The reason has to be recorded.
    /// </summary>
    [TestClass]
    public class PstFileOpenDamagedTests
    {
        // Zeroing the 512 byte block at this offset of a freshly written default PST makes reading the folder
        // hierarchy fail with an exception (it used to be swallowed without a trace).
        private const int DamagedBlockOffset = 37 * 512;

        [TestMethod]
        public void Open_WhenFolderHierarchyThrows_RecordsAnError()
        {
            var data = CreateDefaultPst();
            for (int i = 0; i < 512; i++)
            {
                data[DamagedBlockOffset + i] = 0;
            }

            var file = new PstFile(new MemoryStream(data));

            Assert.IsNull(file.Folders.Top);
            Assert.IsTrue(
                file.ValidationResults.Issues.Any(i => i.Severity == ValidationSeverity.Error),
                "A damaged folder hierarchy must not open silently.");
        }

        [TestMethod]
        public void Open_ValidFile_HasTopFolderAndNoIssues()
        {
            var file = new PstFile(new MemoryStream(CreateDefaultPst()));

            Assert.IsNotNull(file.Folders.Top);
            Assert.AreEqual(0, file.ValidationResults.Issues.Count);
        }

        private static byte[] CreateDefaultPst()
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream);
                file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                file.Write();
                return stream.ToArray();
            }
        }
    }
}
