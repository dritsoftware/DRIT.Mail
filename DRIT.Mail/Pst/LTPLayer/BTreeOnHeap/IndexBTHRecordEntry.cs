namespace DRIT.Mail.Pst.LTPLayer.BTreeOnHeap
{
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.Shared.Collections;
    using System;

    internal class IndexBTHRecordEntry
    {
        public byte[] Key;
        public HeapID HID;

        public IndexBTHRecordEntry()
        {
            
        }

        public IndexBTHRecordEntry(byte[] bytes, int offset, BTHHeader header)
        {
            Key = bytes.BlockCopy(offset, (int)header.cbKey);
            var temp = offset + (int)header.cbKey;

            byte[] hidBytes = bytes.BlockCopy(temp, 4);
            HID = BitConverter.ToUInt32(hidBytes,0);
        }
    }
}
