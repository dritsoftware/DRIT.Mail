namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.Collections;
    using System.IO;
    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    /// <para>The authoritative source of free space in the file</para>
    /// </summary>
    internal class Unicode4kAMapPage : AbstractAMapPage
    {
        public Unicode4kPageTrailer Trailer;


        public Unicode4kAMapPage()
            : base(new AMapPageConfiguration(4072, 512))
        {

            Trailer = new Unicode4kPageTrailer();
            Trailer.ptype = PageType.ptypeAMap;
            Trailer.ptypeRepeat = PageType.ptypeAMap;
        }

        public override IPageTrailer PageTrailer
        {
            get
            {
                return Trailer;
            }
        }

        public override void Read(BinaryReader reader)
        {
            var value = reader.ReadBytes(_aMapPageConfiguration.PageDataSize);
            Reverse(value);
            rgbAMapBits = new BitArray(value);
            Trailer.Read(reader);
            base.Read(reader);
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="writer"></param>
        public override void Write(BinaryWriter writer)
        {
            var value = GetPageDataToWrite();
            writer.Write(value);
            Trailer.Write(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     The bits in a byte should be reversed before writing and reading. 
        /// </remarks>
        public byte[] GetPageDataToWrite()
        {
            var value = rgbAMapBits.GetByteArray();
            Reverse(value);
            return value;
        }

        private void Reverse(byte[] value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                value[i] = BitManipulation.ReverseBits(value[i]);
            }
        }
    }
}
