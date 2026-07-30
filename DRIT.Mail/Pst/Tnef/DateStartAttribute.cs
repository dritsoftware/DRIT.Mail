namespace DRIT.Mail.Pst.Tnef
{
    internal class DateStartAttribute : TnefDateAttribute
    {
        internal DateStartAttribute()
            : base()
        {
            this.AttributeType = TnefAttributeType.DateStart;
        }

        internal DateStartAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {

        }
    }
}
