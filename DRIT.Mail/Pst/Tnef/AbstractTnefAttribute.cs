namespace DRIT.Mail.Pst.Tnef
{
    internal abstract class AbstractTnefAttribute
    {
        protected AbstractTnefAttribute()
        {
            
        }
        protected AbstractTnefAttribute(int size, byte[] bytes)
        {
            this.Size = size;
            this.ReadDataAndChecksum(bytes);
        }
        internal TnefLevel Level { get; set; }

        internal TnefAttributeType AttributeType { get; set; }

        internal TnefDataType DataType { get; set; }

        internal int Size { get; set; }

        internal ushort Checksum { get; set; }

        internal abstract void ReadDataAndChecksum(byte[] bytes);

    }

}
