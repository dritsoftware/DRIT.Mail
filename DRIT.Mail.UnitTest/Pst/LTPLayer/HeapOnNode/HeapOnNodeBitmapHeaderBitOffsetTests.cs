namespace DRIT.Mail.Pst.UnitTest.LTPLayer.HeapOnNode
{
    using System.IO;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Tests for HeapOnNodeBitmapHeader.GetHeapFillLevel / SetHeapFillLevel covering
    ///     index ranges that span across uint32 word boundaries (indices 8, 9, 15, 16 …).
    ///
    ///     Background (Bug 3):
    ///     The original formula used <c>relativeBlockIndex * 4</c> as the bit offset inside
    ///     the selected uint32 word.  The correct formula is <c>(relativeBlockIndex % 8) * 4</c>
    ///     because each uint32 holds exactly 8 fill levels (8 × 4 bits = 32 bits).
    ///     In .NET on x86/x64, integer shifts are implicitly mod 32, so
    ///     <c>relativeBlockIndex * 4 mod 32 == (relativeBlockIndex % 8) * 4</c> always holds
    ///     and the wrong formula happens to produce the right result at runtime.
    ///     These tests verify the externally observable behaviour (correct values stored and
    ///     retrieved) and also pin the raw uint32 bit layout so that any future refactor
    ///     preserves the spec-mandated encoding.
    /// </summary>
    [TestClass]
    public class HeapOnNodeBitmapHeaderBitOffsetTests
    {
        // ------------------------------------------------------------------ //
        //  Basic word-boundary tests: indices 7 (last of word[0]) and
        //  8 (first of word[1]).
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void SetHeapFillLevel_Index8_DoesNotCorruptWord0()
        {
            var header = new HeapOnNodeBitmapHeader();

            header.SetHeapFillLevel(HeapFillLevel.HeapFill1, 8);

            Assert.AreEqual(0u, header.rgbFillLevel[0],
                "Setting index 8 (first entry of word[1]) must not modify word[0].");
        }

        [TestMethod]
        public void SetHeapFillLevel_Index7_DoesNotCorruptWord1()
        {
            var header = new HeapOnNodeBitmapHeader();

            header.SetHeapFillLevel(HeapFillLevel.HeapFill1, 7);

            Assert.AreEqual(0u, header.rgbFillLevel[1],
                "Setting index 7 (last entry of word[0]) must not modify word[1].");
        }

        // ------------------------------------------------------------------ //
        //  Verify that the 4-bit nibble lands in the correct bit position
        //  inside the target word.  Each index i within a word stores its
        //  nibble at bit offset (i % 8) * 4.
        //
        //  word[0]: indices 0–7  → nibble at bits [(i%8)*4 + 3 : (i%8)*4]
        //  word[1]: indices 8–15 → nibble at bits [(i%8)*4 + 3 : (i%8)*4]
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void SetHeapFillLevel_Index0_StoresNibbleAtBits3to0()
        {
            var header = new HeapOnNodeBitmapHeader();
            header.SetHeapFillLevel(HeapFillLevel.HeapFill1, 0); // value=1

            // index 0 → bits [3:0] of word[0]  → expected word = 0x00000001
            Assert.AreEqual(0x00000001u, header.rgbFillLevel[0]);
        }

        [TestMethod]
        public void SetHeapFillLevel_Index1_StoresNibbleAtBits7to4()
        {
            var header = new HeapOnNodeBitmapHeader();
            header.SetHeapFillLevel(HeapFillLevel.HeapFill2, 1); // value=2

            // index 1 → bits [7:4] of word[0] → expected word = 0x00000020
            Assert.AreEqual(0x00000020u, header.rgbFillLevel[0]);
        }

        [TestMethod]
        public void SetHeapFillLevel_Index7_StoresNibbleAtBits31to28()
        {
            var header = new HeapOnNodeBitmapHeader();
            header.SetHeapFillLevel(HeapFillLevel.HeapFill1, 7); // value=1

            // index 7 → bits [31:28] of word[0] → expected word = 0x10000000
            Assert.AreEqual(0x10000000u, header.rgbFillLevel[0]);
        }

        [TestMethod]
        public void SetHeapFillLevel_Index8_StoresNibbleAtBits3to0OfWord1()
        {
            var header = new HeapOnNodeBitmapHeader();
            header.SetHeapFillLevel(HeapFillLevel.HeapFill1, 8); // value=1

            // index 8 → bits [3:0] of word[1] → expected word[1] = 0x00000001
            Assert.AreEqual(0x00000001u, header.rgbFillLevel[1]);
        }

        [TestMethod]
        public void SetHeapFillLevel_Index9_StoresNibbleAtBits7to4OfWord1()
        {
            var header = new HeapOnNodeBitmapHeader();
            header.SetHeapFillLevel(HeapFillLevel.HeapFill2, 9); // value=2

            // index 9 → bits [7:4] of word[1] → expected word[1] = 0x00000020
            Assert.AreEqual(0x00000020u, header.rgbFillLevel[1]);
        }

        // ------------------------------------------------------------------ //
        //  Indices 8 and 9 must coexist in word[1] without overwriting each
        //  other (tests for mask-preservation on adjacent nibbles).
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void SetHeapFillLevel_Index8And9_CoexistInWord1()
        {
            var header = new HeapOnNodeBitmapHeader();

            header.SetHeapFillLevel(HeapFillLevel.HeapFill1, 8); // bits [3:0]  = 1
            header.SetHeapFillLevel(HeapFillLevel.HeapFill2, 9); // bits [7:4]  = 2

            // word[1] = (2<<4) | (1<<0) = 0x21
            Assert.AreEqual(0x00000021u, header.rgbFillLevel[1],
                "Indices 8 and 9 must both be stored in word[1] without corrupting each other.");
        }

        // ------------------------------------------------------------------ //
        //  Cross-word-boundary get/set round-trip.
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void GetSetRoundTrip_AcrossWordBoundary_Index7And8()
        {
            var header = new HeapOnNodeBitmapHeader();

            header.SetHeapFillLevel(HeapFillLevel.HeapFill7, 7);  // last in word[0]
            header.SetHeapFillLevel(HeapFillLevel.HeapFill8, 8);  // first in word[1]

            Assert.AreEqual(HeapFillLevel.HeapFill7, header.GetHeapFillLevel(7),
                "Index 7 read-back must equal the value that was set.");
            Assert.AreEqual(HeapFillLevel.HeapFill8, header.GetHeapFillLevel(8),
                "Index 8 read-back must equal the value that was set.");
        }

        // ------------------------------------------------------------------ //
        //  All 128 indices packed with distinct values — full round-trip.
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void SetGet_AllIndices_RoundTrip()
        {
            var levels = new[]
            {
                HeapFillLevel.HeapFill1, HeapFillLevel.HeapFill2,
                HeapFillLevel.HeapFill3, HeapFillLevel.HeapFill4,
                HeapFillLevel.HeapFill5, HeapFillLevel.HeapFill6,
                HeapFillLevel.HeapFill7, HeapFillLevel.HeapFill8,
                HeapFillLevel.HeapFill9,
            };

            var header = new HeapOnNodeBitmapHeader();

            for (int i = 0; i < 128; i++)
            {
                var expected = levels[i % levels.Length];
                header.SetHeapFillLevel(expected, i);
                var actual = header.GetHeapFillLevel(i);
                Assert.AreEqual(expected, actual,
                    $"Round-trip failed for index {i}: expected {expected}, got {actual}.");
            }
        }

        // ------------------------------------------------------------------ //
        //  All 8 entries of word[0] set simultaneously — verify packed layout.
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void SetHeapFillLevel_Indices0To7_PackedIntoWord0()
        {
            var header = new HeapOnNodeBitmapHeader();

            for (int i = 0; i < 8; i++)
            {
                header.SetHeapFillLevel((HeapFillLevel)(i + 1), i);
            }

            // Nibble layout (LSB → MSB):
            // idx 0 → bits [3:0]   = 1
            // idx 1 → bits [7:4]   = 2
            // idx 2 → bits [11:8]  = 3
            // idx 3 → bits [15:12] = 4
            // idx 4 → bits [19:16] = 5
            // idx 5 → bits [23:20] = 6
            // idx 6 → bits [27:24] = 7
            // idx 7 → bits [31:28] = 8
            // → word[0] = 0x87654321
            Assert.AreEqual(0x87654321u, header.rgbFillLevel[0],
                "Indices 0-7 must pack into word[0] with each nibble at (idx%8)*4 bits.");
            Assert.AreEqual(0u, header.rgbFillLevel[1],
                "Indices 0-7 must not modify word[1].");
        }

        // ------------------------------------------------------------------ //
        //  Serialise → deserialise preserves all values across word boundaries.
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Write_Read_PreservesValuesAcrossWordBoundaries()
        {
            var original = new HeapOnNodeBitmapHeader();
            original.ibHnpm = 0x00EC;

            // Set a value in the last slot of word[0] and first slot of word[1].
            original.SetHeapFillLevel(HeapFillLevel.HeapFill7, 7);
            original.SetHeapFillLevel(HeapFillLevel.HeapFill8, 8);

            var restored = new HeapOnNodeBitmapHeader();
            using (var ms = new MemoryStream())
            {
                original.Write(new BinaryWriter(ms));
                ms.Position = 0;
                restored.Read(new BinaryReader(ms));
            }

            Assert.AreEqual(HeapFillLevel.HeapFill7, restored.GetHeapFillLevel(7),
                "Index 7 must survive a write/read round-trip.");
            Assert.AreEqual(HeapFillLevel.HeapFill8, restored.GetHeapFillLevel(8),
                "Index 8 must survive a write/read round-trip.");
        }
    }
}
