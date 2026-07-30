using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Mapi.Structures
{
    /// <summary>
    /// Represents the PtypObjectStructure class.
    /// </summary>
    internal class PtypObjectStructure
    {
        /// <summary>
        /// The Nid method.
        /// </summary>
        public uint Nid;

        /// <summary>
        /// The Size method.
        /// </summary>
        public uint Size;

        /// <summary>
        /// Initializes a new instance of the <see cref="PtypObjectStructure"/> class.
        /// </summary>
        public PtypObjectStructure(uint nid, uint size)
        {
            this.Nid = nid;
            this.Size = size;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PtypObjectStructure"/> class.
        /// </summary>
        public PtypObjectStructure(byte[] value)
        {
            this.Read(value);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public byte[] GetBytes()
        {
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                this.Write(writer);
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                var reader = new BinaryReader(stream);
                this.Read(reader);
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(BinaryReader reader)
        {
            this.Nid = reader.ReadUInt32();
            this.Size = reader.ReadUInt32();
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Nid);
            writer.Write(this.Size);
        }
    }
}
