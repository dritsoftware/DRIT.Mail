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
            this.InflatedSize = this.Size;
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
                return BlockAllocationDefinition.CalculateBlockSize(this.Size + Unicode4kBlockTrailer.Unicode4kBlockTrailerSize, NdbConfiguration.Unicode4kBlockSizeIncrement);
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

                // Data that is written is stored as it is, not compressed.
                this.InflatedSize = this.Size;
                this.ExtraFlags = 0;
            }
        }

        /// <summary>
        ///     The size the data of the block has after inflating it (cbInflated), the same as <see cref="Size"/> when the
        ///     block is not compressed.
        /// </summary>
        public ushort InflatedSize { get; set; }

        /// <summary>
        ///     The 16 bit field after the reference count. Its meaning is not known. In the real file that was examined it is
        ///     1 on 234 of the 284 data blocks that hold a full 65,512 bytes (all in chains under an X block, compressed or
        ///     not, in no obvious pattern: some chains have it on all blocks, some on none, some on the middle ones) and 0 on
        ///     every other block. It is kept as it is read; new blocks get 0, a value the real file has on full blocks too and
        ///     the only one it has on all other blocks. libpff ignores it.
        /// </summary>
        public ushort ExtraFlags { get; set; }

        /// <summary>
        ///     Gets whether the data is stored compressed: it is when its size after inflating differs from the stored size.
        /// </summary>
        public bool IsCompressed
        {
            get
            {
                return this.InflatedBlockSize != this.Size;
            }
        }

        public int InflatedBlockSize
        {
            get
            {
                return this.InflatedSize == 0 ? this.Size : this.InflatedSize;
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
