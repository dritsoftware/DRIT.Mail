namespace DRIT.Mail.Mapi.NamePropertyLookup
{
    internal class StubNamePropertyLookupMap : AbstractNamePropertyLookupMap
    {
        protected override byte[] GetEntryStreamValue()
        {
            return this.EntryStreamValue;
        }

        protected override byte[] GetGuidStreamValue()
        {
            return this.GuidStreamValue;
        }

        protected override byte[] GetStringStreamValue()
        {
            return this.StringStreamValue;
        }

        protected override void SetEntryStreamValue(byte[] value)
        {
            this.EntryStreamValue = value;
        }

        protected override void SetGuidStreamValue(byte[] value)
        {
            this.GuidStreamValue = value;
        }

        protected override void SetStringStreamValue(byte[] value)
        {
            this.StringStreamValue = value;
        }

        public byte[] EntryStreamValue { get; set; }

        public byte[] GuidStreamValue { get; set; }

        public byte[] StringStreamValue { get; set; }
    }
}
