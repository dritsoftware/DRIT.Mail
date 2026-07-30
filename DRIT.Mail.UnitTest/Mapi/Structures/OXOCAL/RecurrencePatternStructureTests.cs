using System.Linq;
using System.Reflection;
using DRIT.Mail.Pst.Shared.IO;
using DRIT.Mail.Mapi.Structures.OXOCAL;
using DRIT.Mail.Pst.Shared.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Mapi.UnitTest.Structures.OXOCAL
{
    [TestClass]
    public class RecurrencePatternStructureTests
    {
        [TestMethod]
        public void Read()
        {
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Mapi.UnitTest.TestFiles.RecurrencePatternStructure.txt",Assembly.GetExecutingAssembly()).ToList();
            var hexReader = new HexTextDisplayByteArrayReader(testFileLines);
            hexReader.PositionInfoLength = 8;
            var bytes = hexReader.ReadBytes();

            var recurrencePattern = new RecurrencePatternStructure();
            recurrencePattern.Read(bytes);

        }
    }
}
