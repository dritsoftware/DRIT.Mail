using System.Reflection;

namespace DRIT.Mail.Pst.UnitTest
{
    using System.Linq;
    using System.IO;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Pst.Shared.Reflection;

    [TestClass]
    public class DataTreeTests
    {
        [TestMethod]
        public void SampleDataTree()
        {
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Pst.UnitTest.TestFiles.SampleDataTree.txt",Assembly.GetExecutingAssembly()).ToList();
            var bytes = new HexTextDisplayByteArrayReader(testFileLines).ReadBytes();
            using (var stream = new MemoryStream(bytes))
            {
               
            }
        }

        [TestMethod]
        public void SampleSLBLOCK()
        {
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Pst.UnitTest.TestFiles.SampleSLBLOCK.txt", Assembly.GetExecutingAssembly()).ToList();
            var bytes = new HexTextDisplayByteArrayReader(testFileLines).ReadBytes();
            using (var stream = new MemoryStream(bytes))
            {

            }
        }
    }
}
