namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System.IO;

    internal interface ISLEntry : INodeEntry
    {

       
        int Size { get; }

        void Read(BinaryReader reader);

        void Write(BinaryWriter writer);
    }
}
