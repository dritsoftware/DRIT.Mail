namespace DRIT.Mail.Pst.Structures
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    internal class PstEntryId
    {
        public uint Flags;

        public Guid Uid;

        public NodeID Nid;

        public PstEntryId(Guid uid, NodeID nid)
        {
            this.Flags = 0;
            this.Uid = uid;
            this.Nid = nid;
        }

        public PstEntryId(byte[] value)
        {
            this.Read(value);
        }

        public void Read(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                this.Read(new BinaryReader(stream));
            }
        }

        public void Read(BinaryReader reader)
        {
            this.Flags = reader.ReadUInt32();
            this.Uid = new Guid(reader.ReadBytes(16));
            this.Nid = reader.ReadUInt32();
        }

        public byte[] ToByteArray()
        {
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                this.Write(writer);
                return stream.ToArray();
            }
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Flags);
            writer.Write(this.Uid.ToByteArray());
            writer.Write(this.Nid);
        }
    }
}
