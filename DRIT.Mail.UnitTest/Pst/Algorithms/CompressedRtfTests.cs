namespace DRIT.Mail.Pst.UnitTest.Algorithms
{
    using System;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Algorithms;
    using DRIT.Mail.Mapi.API;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Compressed RTF ([MS-OXRTFCP]): what is compressed is decompressed to the same bytes, in the format that other
    ///     programs read.
    /// </summary>
    [TestClass]
    public class CompressedRtfTests
    {
        // The text that the dictionary starts with, from [MS-OXRTFCP] 2.1.3.1.1 (the line break is carriage return and line feed).
        private const string Prebuffer = "{\\rtf1\\ansi\\mac\\deff0\\deftab720{\\fonttbl;}{\\f0\\fnil \\froman \\fswiss \\fmodern \\fscript "
                                         + "\\fdecor MS Sans SerifSymbolArialTimes New RomanCourier{\\colortbl\\red0\\green0\\blue0\r\n\\par "
                                         + "\\pard\\plain\\f0\\fs20\\b\\i\\u\\tab\\tx";

        private static byte[] Bytes(string text)
        {
            return Encoding.ASCII.GetBytes(text);
        }

        private static void AssertRoundTrip(byte[] rtf)
        {
            var compressed = CLZF.CompressRTF(rtf);

            CollectionAssert.AreEqual(rtf, CLZF.DecompressRTF(compressed));
        }

        [TestMethod]
        public void CompressRTF_Empty_RoundTrips()
        {
            AssertRoundTrip(new byte[0]);
        }

        [TestMethod]
        public void CompressRTF_Header_HasTheSizesTheMagicAndTheChecksum()
        {
            var rtf = Bytes("{\\rtf1\\ansi Hello, world!\\par}");

            var compressed = CLZF.CompressRTF(rtf);

            Assert.AreEqual((uint)compressed.Length - 4, BitConverter.ToUInt32(compressed, 0), "size without the size field");
            Assert.AreEqual((uint)rtf.Length, BitConverter.ToUInt32(compressed, 4), "size of the RTF");
            Assert.AreEqual("LZFu", Encoding.ASCII.GetString(compressed, 8, 4));
            Assert.AreEqual((uint)CLZF.CalculateCrc32(compressed, 16, compressed.Length - 16), BitConverter.ToUInt32(compressed, 12));
        }

        [TestMethod]
        public void CompressRTF_Text_RoundTripsAndIsSmaller()
        {
            var text = new StringBuilder("{\\rtf1\\ansi\\deff0{\\fonttbl{\\f0\\fswiss Arial;}}\r\n");
            for (int i = 0; i < 300; i++)
            {
                text.Append("\\pard\\plain\\f0\\fs20 Line number " + i + " of the message body.\\par\r\n");
            }

            text.Append("}");
            var rtf = Bytes(text.ToString());

            AssertRoundTrip(rtf);
            Assert.IsTrue(CLZF.CompressRTF(rtf).Length < rtf.Length / 2, "repeated text is compressed");
        }

        [TestMethod]
        public void CompressRTF_LongerThanTheDictionary_RoundTrips()
        {
            // More than 4096 bytes, so that the dictionary is written over, with text that comes back after a long way.
            var rnd = new Random(1);
            var words = Enumerable.Range(0, 200).Select(i => "word" + rnd.Next(100000)).ToArray();
            var text = new StringBuilder();
            for (int i = 0; i < 20000; i++)
            {
                text.Append(words[rnd.Next(words.Length)]).Append(' ');
            }

            AssertRoundTrip(Bytes(text.ToString()));
        }

        [TestMethod]
        public void CompressRTF_Runs_RoundTrip()
        {
            AssertRoundTrip(Bytes(new string(' ', 5000) + "x" + new string('a', 3) + new string('b', 40)));
            AssertRoundTrip(new byte[10000]);
        }

        [TestMethod]
        public void CompressRTF_AllByteValues_RoundTrip()
        {
            var rnd = new Random(2);
            var data = new byte[20000];
            rnd.NextBytes(data);
            AssertRoundTrip(data);
            AssertRoundTrip(Enumerable.Range(0, 256).Select(i => (byte)i).ToArray());
        }

        [DataTestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(7)]
        [DataRow(8)]
        [DataRow(9)]
        [DataRow(16)]
        [DataRow(17)]
        [DataRow(4095)]
        [DataRow(4096)]
        [DataRow(4097)]
        public void CompressRTF_AtTheBoundaries_RoundTrips(int length)
        {
            // A length where the groups of eight tokens or the dictionary end.
            var rnd = new Random(length);
            var data = Enumerable.Range(0, length).Select(i => (byte)('a' + rnd.Next(4))).ToArray();

            AssertRoundTrip(data);
        }

        [TestMethod]
        public void CompressRTF_Null_IsRefused()
        {
            Assert.ThrowsException<ArgumentNullException>(() => CLZF.CompressRTF(null));
        }

        [TestMethod]
        public void CompressRTF_StartsWithTheDictionaryOfTheFormat()
        {
            // Text that is in the dictionary at the start is written as references of 2 bytes, so the compressed data of
            // the prebuffered text itself is far smaller than the text.
            var rtf = Bytes(Prebuffer);

            var compressed = CLZF.CompressRTF(rtf);

            // 207 bytes in references of at most 17 bytes: 13 of 2 bytes, 2 flag bytes and the end of the data.
            Assert.IsTrue(compressed.Length <= 16 + 13 * 2 + 2 + 2 + 3, "the whole text is references (it was " + compressed.Length + " bytes)");
            CollectionAssert.AreEqual(rtf, CLZF.DecompressRTF(compressed));
        }

        [TestMethod]
        public void DecompressRTF_AReferenceToTheLineBreakOfTheDictionary_IsCarriageReturnAndLineFeed()
        {
            // One reference to the line break of the initial dictionary, which the format has as CR LF.
            int offset = Prebuffer.IndexOf("\r\n", StringComparison.Ordinal);
            var data = new byte[] { 0x01, (byte)(offset >> 4), (byte)((offset & 0xF) << 4) };
            var blob = new byte[16 + data.Length];
            BitConverter.GetBytes((uint)(blob.Length - 4)).CopyTo(blob, 0);
            BitConverter.GetBytes(2u).CopyTo(blob, 4);
            BitConverter.GetBytes(0x75465a4cu).CopyTo(blob, 8);
            data.CopyTo(blob, 16);
            BitConverter.GetBytes((uint)CLZF.CalculateCrc32(blob, 16, data.Length)).CopyTo(blob, 12);

            CollectionAssert.AreEqual(new byte[] { 13, 10 }, CLZF.DecompressRTF(blob));
        }

        [TestMethod]
        public void BodyRtf_Set_IsStoredCompressedAndReadBack()
        {
            var storage = new StubMapiPropertyReaderWriter();
            var mapi = new MapiMessage(storage, storage);
            var message = new Message(mapi);
            const string rtf = "{\\rtf1\\ansi{\\fonttbl{\\f0 Arial;}}\\f0 Caf\\'e9 au lait\\par}";

            message.BodyRtf = rtf;

            Assert.AreEqual(rtf, message.BodyRtf);
            CollectionAssert.AreEqual(Bytes(rtf), CLZF.DecompressRTF(mapi.RtfCompressed));
        }

        [TestMethod]
        public void BodyRtf_SetToNullOrEmpty_RemovesIt()
        {
            var storage = new StubMapiPropertyReaderWriter();
            var mapi = new MapiMessage(storage, storage);
            var message = new Message(mapi);
            message.BodyRtf = "{\\rtf1 x}";

            message.BodyRtf = null;

            Assert.IsNull(message.BodyRtf);
            Assert.IsNull(mapi.RtfCompressed);
        }

        [TestMethod]
        public void BodyRtf_WithACharacterBeyondLatin1_IsRefused()
        {
            var message = new Message(new MapiMessage(new StubMapiPropertyReaderWriter(), new StubMapiPropertyReaderWriter()));

            Assert.ThrowsException<ArgumentException>(() => message.BodyRtf = "{\\rtf1 中}");
        }

        [TestMethod]
        public void BodyRtf_WithAByteAbove127_IsKept()
        {
            var storage = new StubMapiPropertyReaderWriter();
            var message = new Message(new MapiMessage(storage, storage));

            message.BodyRtf = "{\\rtf1 é}";

            Assert.AreEqual("{\\rtf1 é}", message.BodyRtf);
        }
    }
}
