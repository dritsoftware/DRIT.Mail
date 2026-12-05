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
    internal class UnicodeBBTEntry : IBBTEntry
    {
        public UnicodeBBTEntry()
        {
            this.@ref = new UnicodeBlockReference();
        }

        public UnicodeBBTEntry(long bid, int size):this()
        {
            this.BlockReference.BlockIdValue = bid;
            this.Size = Convert.ToUInt16(size);
        }

        public UnicodeBBTEntry(long bid, long ib, int size):this(bid, size)
        {
            this.BlockReference.Position = ib;   
        }

        public const int UnicodeBBTEntrySize = 24;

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
                return BlockAllocationDefinition.CalculateBlockSize(this.Size + UnicodeBlockTrailer.UnicodeBlockTrailerSize);
            }
        }

        public int InflatedBlockSize
        {
            get
            {
                return this.Size;
            }
        }

        public bool IsCompressed
        {
            get
            {
                return false;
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
            return UnicodeBBTEntrySize;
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
