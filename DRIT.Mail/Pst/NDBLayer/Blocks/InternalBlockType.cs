using System.IO;

namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    /// <summary>
    ///     Represents a class that holds only the first two bytes of an internal block to be able to determine its type.
    /// </summary>
    internal class InternalBlockType
    {
        public byte btype;

        public byte cLevel;

        public void Read(BinaryReader reader)
        {
            this.btype = reader.ReadByte();
            this.cLevel = reader.ReadByte();
        }
    }
}
