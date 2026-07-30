namespace DRIT.Mail.Pst.PhysicalLayout
{
    using DRIT.Mail.Pst.Shared.Bytes;
    using System;

    internal class DensityListPageEntry
    {
        public  DensityListPageEntry(uint value)
        {
            Value = value;
        }

        public DensityListPageEntry(int freeSlots, int pageNumber):this(Convert.ToUInt32(freeSlots),Convert.ToUInt32(pageNumber))
        {
            
        }

        public DensityListPageEntry(uint freeSlots, uint pageNumber)
        {
            FreeSlots = freeSlots;
            PageNumber = pageNumber;
        }

        public uint FreeSlots
        {
            get
            {
                return GetFreeSlots(Value);
            }

            set
            {
                Value = SetFreeSlots(Value, value);
            }
        }

        public uint PageNumber
        {
            get
            {
                return GetPageNumber(Value);
            }

            set
            {
                Value = SetPageNumber(Value, value);
            }
        }

        public uint Value { get; set; }

        public static uint GetPageNumber(uint value)
        {
            return BitManipulation.GetBits(value, 0, 20);
        }

        public static uint SetPageNumber(uint value, uint pageNumber)
        {
            return BitManipulation.SetBits(value, pageNumber, 0, 20);
        }

        public static uint GetFreeSlots(uint value)
        {
            return BitManipulation.GetBits(value, 20, 12);
        }

        public static uint SetFreeSlots(uint value, uint freeSlots)
        {
            return BitManipulation.SetBits(value, freeSlots, 20, 12);
        }
    }
}
