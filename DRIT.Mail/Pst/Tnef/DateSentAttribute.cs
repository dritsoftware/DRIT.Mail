namespace DRIT.Mail.Pst.Tnef
{
    internal class DateSentAttribute : TnefDateAttribute
    {
        internal DateSentAttribute()
            : base()
        {
            this.AttributeType = TnefAttributeType.DateSent;
        }

        internal DateSentAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {

        }
    }
}
