using System.Reflection;

namespace DRIT.Mail.Pst.UnitTest
{
    using System.Linq;
    using System.IO;
    using DRIT.Mail.Pst.NDBLayer.Blocks;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Pst.Shared.Reflection;

    [TestClass]
    public class SLBlockTests
    {
        [TestMethod]
        public void SampleSLBlock()
        {
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Pst.UnitTest.TestFiles.SampleSLBLOCK.txt", Assembly.GetExecutingAssembly()).ToList();
            var bytes = new HexTextDisplayByteArrayReader(testFileLines).ReadBytes();
            using (var stream = new MemoryStream(bytes))
            {
                var block = new UnicodeSLBlock();
                block.Read(new BinaryReader(stream));
            }
        }
    }
}
