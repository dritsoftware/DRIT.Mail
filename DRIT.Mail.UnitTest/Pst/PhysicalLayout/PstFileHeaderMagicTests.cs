namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A file is only a PST when it starts with "!BDN": any other start is reported as that, not as a bad version.
    /// </summary>
    [TestClass]
    public class PstFileHeaderMagicTests
    {
        private static byte[] ValidFile()
        {
            using (var stream = new MemoryStream())
            {
                new PstFile(stream).Write();
                return stream.ToArray();
            }
        }

        private static PstFormatException OpenFails(byte[] data)
        {
            try
            {
                new PstFile(new MemoryStream(data));
            }
            catch (PstFormatException exception)
            {
                return exception;
            }

            Assert.Fail("the file must not open");
            return null;
        }

        [TestMethod]
        public void Open_FileWithAZeroedHeader_SaysItIsNotAPst()
        {
            var data = ValidFile();
            Array.Clear(data, 0, 512);

            StringAssert.Contains(OpenFails(data).Message, "!BDN");
        }

        [TestMethod]
        public void Open_FileOfAnotherKind_SaysItIsNotAPst()
        {
            var data = new byte[4096];
            new System.Random(1).NextBytes(data);
            data[0] = (byte)'P';
            data[1] = (byte)'K';

            StringAssert.Contains(OpenFails(data).Message, "not a PST");
        }

        [TestMethod]
        public void Open_FileWithTheMagicButAnotherVersion_StillSaysTheVersionIsWrong()
        {
            var data = ValidFile();
            data[10] = 0x55;
            data[11] = 0;

            StringAssert.Contains(OpenFails(data).Message, "NdbVersion");
        }
    }
}
