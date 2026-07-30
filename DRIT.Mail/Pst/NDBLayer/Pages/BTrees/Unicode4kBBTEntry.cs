using DRIT.Mail.Pst.NDBLayer.Blocks;

namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;
    using DRIT.Mail.Pst.Algorithms;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Encodings;

    /// <summary>
    /// <para>BBT Leaf Entry</para>
    /// <para>An array of these are used on leaf BBT pages. It describes a block.</para>
    /// <para>[MS-PST] 2.2.2.7.7.3</para>
    /// </summary>
    internal class Unicode4kBBTEntry : IBBTEntry
    {
        public Unicode4kBBTEntry()
        {
            this.@ref = new UnicodeBlockReference();
        }

        public Unicode4kBBTEntry(long bid, int size)
            : this()
        {
            this.BlockReference.BlockIdValue = bid;
            this.Size = Convert.ToUInt16(size);
        }

        public Unicode4kBBTEntry(long bid, long ib, int size)
            : this(bid, size)
        {
            this.BlockReference.Position = ib;
        }

        public const int Unicode4kBBTEntrySize = 24;

        /// <summary>
        /// A reference to this block on Disk
        /// </summary>
        public UnicodeBlockReference @ref;

        /// <summary>
        /// The unaligned size of this block
        /// </summary>
        public ushort Size { get; set; }

        public IBlockReference BlockReference
        {
            get
            {
                return this.@ref;
            }
        }

        public int AlignedBlockSize
        {
            get
            {
                return BlockAllocationDefinition.CalculateBlockSize(this.Size + Unicode4kBlockTrailer.Unicode4kBlockTrailerSize);
            }
        }

        public int UnalignedBlockSize
        {
            get
            {
                return this.Size;
            }

            set
            {
                this.Size = Convert.ToUInt16(value);
            }
        }



        /// <summary>
        /// The reference count of this block
        /// </summary>
        public ushort ReferenceCount { get; set; }

        public int GetEntrySize()
        {
            return Unicode4kBBTEntrySize;
        }


        public long GetBlockSignature()
        {
            return BlockSignature.ComputeSignature(this.@ref);
        }

        public long GetBlockStartPosition()
        {
            return Convert.ToInt64(this.@ref.ib);
        }

        public string GetHexBlockSignature()
        {
            return this.GetBlockSignature().ToHexString0x();
        }

        public override string ToString()
        {
            return this.@ref.ToString();
        }
    }
}
