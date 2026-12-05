using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Mapi.Structures
{
    /// <summary>
    /// Provides object structure functionality.
    /// </summary>
    internal class PtypObjectStructure
    {
        /// <summary>
        /// Stores the nid value used by this type.
        /// </summary>
        public uint Nid;

        /// <summary>
        /// Stores the size value used by this type.
        /// </summary>
        public uint Size;

        /// <summary>
        /// Initializes a new instance of the <see cref="PtypObjectStructure"/> class.
        /// </summary>
        /// <param name="nid">The nid identifier.</param>
        /// <param name="size">The size value.</param>
        public PtypObjectStructure(uint nid, uint size)
        {
            this.Nid = nid;
            this.Size = size;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PtypObjectStructure"/> class.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public PtypObjectStructure(byte[] value)
        {
            this.Read(value);
        }

        /// <summary>
        /// Gets the bytes.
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
        /// <param name="value">The value to process.</param>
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
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.Nid = reader.ReadUInt32();
            this.Size = reader.ReadUInt32();
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Nid);
            writer.Write(this.Size);
        }
    }
}
