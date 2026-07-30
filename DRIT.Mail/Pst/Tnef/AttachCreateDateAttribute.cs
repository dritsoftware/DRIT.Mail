namespace DRIT.Mail.Pst.Tnef
{
    internal class AttachCreateDateAttribute : TnefDateAttribute
    {
        internal AttachCreateDateAttribute()
            : base()
        {
            this.AttributeType = TnefAttributeType.AttachCreateDate;
        }

        internal AttachCreateDateAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {
            
        }
    }
}
