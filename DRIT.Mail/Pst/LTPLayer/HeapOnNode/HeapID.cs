namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    using DRIT.Mail.Pst.Shared.Bytes;
    using DRIT.Mail.Pst.Shared.Encodings;
    using System;

    /// <summary>
    ///     An HID is a 4-byte value that identifies an item allocated from the heap. 
    ///     The value is unique only within the heap itself. The following is the structure of an HID.
    /// </summary>
    /// <remarks>
    ///     2.3.1.1 HID Page 52
    /// </remarks>
    internal struct HeapID
    {
        internal HeapID(uint hidIndex, uint hidBlockIndex)
            : this(0, hidIndex,hidBlockIndex)
        {
        }

        internal HeapID(uint hidType, uint hidIndex, uint hidBlockIndex)
        {
            uint value = 0;
            value = SetType(value, hidType);
            value = SetHeapIndex(value, hidIndex);
            value = SetHeapBlockIndex(value, hidBlockIndex);
            this = value;
        }

        public uint Value { get; set; }

        public static implicit operator HeapID(uint value)
        {
            return new HeapID { Value = value };
        }

        public static implicit operator uint(HeapID value)
        {
            return value.Value;
        }

        public uint Type
        {
            get
            {
                return GetType(Value);
            }
            set
            {
                Value = SetType(Value, value);
            }
        }

        public uint Index
        {
            get
            {
                return GetHeapIndex(Value);
            }
            set
            {
                Value = SetHeapIndex(Value, value);
            }
        }

        public uint BlockIndex
        {
            get
            {
                return GetHeapBlockIndex(Value);
            }
            set
            {
                Value = SetHeapBlockIndex(Value, value);
            }
        }

        /// <summary>
        /// HID Type; MUST be set to 0 (NID_TYPE_HID) to indicate a valid HID. 
        /// </summary>
        /// <param name="id">The heap id</param>
        /// <returns>The index</returns>
        public static uint GetType(HeapID id)
        {
            return BitManipulation.GetBits(id, 0, 5);
        }

        public static uint SetType(HeapID id, uint type)
        {
            return BitManipulation.SetBits(id, type, 0, 5);
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <remarks>
        ///     (id &amp; 0xFFFF) &gt;&gt; 5
        ///     First AND with a value maximum placeable to the right of the value. In this case 2 Pow 16-1.
        ///     Second shift with the length of the bits we want to retrieve.
        /// </remarks>
        public static uint GetHeapIndex(HeapID id)
        {
            return BitManipulation.GetBits(id, 5, 11);
        }

        public static uint SetHeapIndex(HeapID id, uint heapIndex)
        {
            return BitManipulation.SetBits(id, heapIndex, 5, 11);
        }

        /// <summary>
        /// Get the heap page from the heap id, [MS-PST] 2.3.1.1/hidBlockIndex
        /// </summary>
        /// <param name="id">The heap id</param>
        /// <returns>The heap page</returns>
        public static uint GetHeapBlockIndex(HeapID id)
        {
            return BitManipulation.GetBits(id, 16, 16);
        }

        public static uint SetHeapBlockIndex(HeapID id, uint heapBlockIndex)
        {
            return BitManipulation.SetBits(id, heapBlockIndex, 16, 16);
        }

        public override string ToString()
        {
            return Value.ToHexString0x();
        }
    }
}
