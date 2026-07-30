namespace DRIT.Mail.Pst.Tnef
{
    internal class DateRecdAttribute : TnefDateAttribute
    {
        internal DateRecdAttribute()
            : base()
        {
            this.AttributeType = TnefAttributeType.DateRecd;
        }

        internal DateRecdAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {

        }
    }
}
