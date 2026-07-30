namespace DRIT.Mail.Pst.PhysicalLayout.Header
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    internal interface IHeader
    {
        CommonHeader CommonHeader { get; }

        byte CryptMethod { get; set; }

        int FileFormatVersion { get; }

        long NextBlockId { get; set; }

        long NextPageId { get; set; }

        uint[] NodeIdCounters { get; set; }

        ClientSignatureType? ClientSignatureType { get; set; }

        NdbVersion? NdbVersion { get; set; }

        byte[] FreeMapEntries { get; }

        byte[] FreePageMapEntries { get; }

        uint[] NodeIDCounters { get; }

        #region Root


        Root Root { get; }

        IBlockReference RootNbtLocation { get; }

        IBlockReference RootBbtLocation { get; }

        #endregion

        uint CalculateCRCPartial(Stream stream);

        //uint CalculateCRCFull(Stream stream);

        void Read(BinaryReader reader);

        void WriteWithCalculatingCrc(BinaryWriter writer);

        void Write(BinaryWriter writer);
    }
}
