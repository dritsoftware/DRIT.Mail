namespace DRIT.Mail.Pst.Tnef
{
    internal class AttachModifyDateAttribute : TnefDateAttribute 
    {
        internal AttachModifyDateAttribute():base()
        {
            this.AttributeType = TnefAttributeType.AttachModifyDate;
        }

        internal AttachModifyDateAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {
            
        }
    }
}
