namespace DRIT.Mail.Pst.Tnef
{
    using System.IO;

    internal class AttachRendDataAttribute : AbstractTnefAttribute
    {

        internal AttachRendDataAttribute()
        {
            this.AttributeType = TnefAttributeType.Body;
            //TODO this.DataType = TnefDataType.atpString;
        }

        internal AttachRendDataAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {
            
        }

        public int AttachPosition { get; set;}

        public short AttachType { get; set; }

        public short RenderWidth { get; set; }

        public short RenderHeight { get; set; }

        public int DataFlags { get; set; }


        internal override void ReadDataAndChecksum(byte[] bytes)
        {
            using (var stream = new MemoryStream(bytes))
            {
                var reader = new BinaryReader(stream);
                this.AttachType = reader.ReadInt16();
                this.AttachPosition = reader.ReadInt32();
                this.RenderWidth = reader.ReadInt16();
                this.RenderHeight = reader.ReadInt16();
                this.DataFlags = reader.ReadInt32();
            }
        }
    }
}
