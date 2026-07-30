namespace DRIT.Mail.Pst.Tnef
{
    internal class DateEndAttribute : TnefDateAttribute
    {
        internal DateEndAttribute()
            : base()
        {
            this.AttributeType = TnefAttributeType.DateEnd;
        }

        internal DateEndAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {

        }
    }
}
