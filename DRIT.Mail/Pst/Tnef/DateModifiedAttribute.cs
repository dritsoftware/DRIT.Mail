namespace DRIT.Mail.Pst.Tnef
{
    internal class DateModifiedAttribute : TnefDateAttribute
    {
        internal DateModifiedAttribute()
            : base()
        {
            this.AttributeType = TnefAttributeType.DateModified;
        }

        internal DateModifiedAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {

        }
    }
}
