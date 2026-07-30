namespace DRIT.Mail.Pst.NDBLayer
{
    internal class NidTypeDataPair
    {
        public NidTypeDataPair(NidType nidType, byte[] data)
        {
            this.NidType = nidType;
            this.Data = data;
            
        }

        public NidType NidType { get; set; }

        public byte[] Data { get; set; }

    }
}
