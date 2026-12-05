using System.IO;

namespace DRIT.Mail.Pst.PhysicalLayout.Header
{
    using System;
    using DRIT.Mail.Pst.Shared.Algorithms;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Structures;

    /// <summary>
    /// <para>The ANSI commonHeader structure</para>
    /// <para>See the documentation for Unicode commonHeader. Note that some fields
    /// in the ANSI commonHeader are in a different order (most notably \a bidNextB).
    /// </para>
    /// <para>[MS-PST] 2.2.2.6</para>
    /// </summary>
    internal class AnsiHeader : CommonHeader, IHeader
    {
        public const int size_of = 512;

        public AnsiHeader()
        {
            bidNextB = new AnsiBlockID();
            bidNextP = new AnsiBlockID();
            root_info = new Root();
            root_info.brefBBT = new AnsiBlockReference();
            root_info.brefNBT = new AnsiBlockReference();

            wVer = 0x0F;
            dwUnique = 0;
            rgnid = BuildRgnid();


            root_info.cOrphans = 0;

            root_info.bARVec = 0;
            root_info.cARVec = 0;

            for (int i = 0; i < rgbFM.Length; i++)
            {
                rgbFM[i] = 0xFF;
            }

            for (int i = 0; i < rgbFP.Length; i++)
            {
                rgbFP[i] = 0xFF;
            }

            bSentinel = 0x80;
            bCryptMethod = 0x01;
        }


        /// <summary>
        /// Unused
        /// </summary>
        public AnsiBlockID bidNextB;

        /// <summary>
        /// The page id counter
        /// </summary>
        public AnsiBlockID bidNextP;

        /// <summary>
        /// 
        /// </summary>
        public uint dwUnique;

        /// <summary>
        /// Array of node_id counters, one per node type
        /// </summary>
        public uint[] rgnid;

        /// <summary>
        /// The Root info for this database
        /// </summary>
        public Root root_info;

        /// <summary>
        /// deprecated The commonHeader's FMap entries
        /// </summary>
        public byte[] rgbFM = new byte[128];

        /// <summary>
        /// deprecated The commonHeader's FPMap entries
        /// </summary>
        public byte[] rgbFP = new byte[128];

        /// <summary>
        /// deprecated Sentinel byte indicating the end of the headers FPMap
        /// </summary>
        public byte bSentinel;

        /// <summary>
        /// The CryptMethod used in this file
        /// </summary>
        public byte bCryptMethod;

        /// <summary>
        /// Unused
        /// </summary>
        public byte[] rgbReserved = new byte[2];

        /// <summary>
        /// The block id counter
        /// </summary>
        public ulong ullReserved;

        public uint dwReserved;

        public byte[] rgbVersionEncoded = new byte[3];

        /// <summary>
        /// Implementation specific
        /// </summary>
        public byte bLockSemaphore;

        /// <summary>
        /// Implementation specific
        /// </summary>
        public byte[] rgbLock = new byte[32];

        public const int offset_of_bLockSemaphore = size_of - 32 - 1;

        

        internal void CalculateCRCs()
        {
            var buffer = new byte[size_of];
            using (var stream = new MemoryStream(buffer, 0, buffer.Length, true))
            {
                Write(new BinaryWriter(stream));
            }
            dwCRCPartial = Crc32.Compute(buffer, 8, CrcPartialLength);
        }

        public uint CalculateCRCPartial(Stream stream)
        {
            stream.Position = 8;
            var buffer = new byte[CrcPartialLength];
            int totalRead = 0;
            while (totalRead < buffer.Length)
            {
                int read = stream.Read(buffer, totalRead, buffer.Length - totalRead);
                if (read == 0) break;
                totalRead += read;
            }
            return Crc32.Compute(buffer, 0, totalRead);
        }

       

        public override void Read(BinaryReader reader)
        {
            base.Read(reader);
            bidNextB.Value = reader.ReadUInt32();
            bidNextP.Value = reader.ReadUInt32();
            dwUnique = reader.ReadUInt32();
            Readrgnid(reader);
            ReadRoot(reader);
            rgbFM = reader.ReadBytes(rgbFM.Length);
            rgbFP = reader.ReadBytes(rgbFP.Length);
            bSentinel = reader.ReadByte();
            bCryptMethod = reader.ReadByte();
            rgbReserved = reader.ReadBytes(rgbReserved.Length);
            ullReserved = reader.ReadUInt64();
            dwReserved = reader.ReadUInt32();
            rgbVersionEncoded = reader.ReadBytes(rgbVersionEncoded.Length);
            bLockSemaphore = reader.ReadByte();
            rgbLock = reader.ReadBytes(rgbLock.Length);
        }

        private void Readrgnid(BinaryReader reader)
        {
            for (int i = 0; i < rgnid.Length; i++)
            {
                rgnid[i] = reader.ReadUInt32();
            }
        }

        private void ReadRoot(BinaryReader reader)
        {
            root_info.cOrphans = reader.ReadUInt32();
            root_info.ibFileEof = reader.ReadUInt32();
            root_info.ibAMapLast = reader.ReadUInt32();
            root_info.cbAMapFree = Convert.ToInt32(reader.ReadUInt32());
            root_info.cbPMapFree = Convert.ToInt32(reader.ReadUInt32());

            root_info.brefNBT.BlockIdValue = reader.ReadUInt32();
            root_info.brefNBT.Position = reader.ReadUInt32();

            root_info.brefBBT.BlockIdValue = reader.ReadUInt32();
            root_info.brefBBT.Position = reader.ReadUInt32();


            root_info.fAMapValid = reader.ReadByte();
            root_info.bARVec = reader.ReadByte();
            root_info.cARVec = reader.ReadUInt16();
        }

        public override void Write(BinaryWriter writer)
        {
            base.Write(writer);
            writer.Write(bidNextB.Value);
            writer.Write(bidNextP.Value);
            writer.Write(dwUnique);
            Writergnid(writer);
            WriteRoot(writer);

            writer.Write(rgbFM);
            writer.Write(rgbFP);
            writer.Write(bSentinel);
            writer.Write(bCryptMethod);
            writer.Write(rgbReserved);
            writer.Write(ullReserved);
            writer.Write(dwReserved);
            writer.Write(rgbVersionEncoded);
            writer.Write(bLockSemaphore);
            writer.Write(rgbLock);
        }

        public void WriteWithCalculatingCrc(BinaryWriter writer)
        {
            var buffer = new byte[size_of];
            int length;
            using (var stream = new MemoryStream(buffer, 0, buffer.Length, true))
            {
                Write(new BinaryWriter(stream));
                length = (int)stream.Position;
                dwCRCPartial = Crc32.Compute(buffer, 8, 471);
                stream.Position = 0;
                Write(new BinaryWriter(stream));
                length = (int)stream.Position;
            }
            writer.Write(buffer, 0, length);
        }

        private void Writergnid(BinaryWriter writer)
        {
            for (int i = 0; i < rgnid.Length; i++)
            {
                writer.Write(rgnid[i]);
            }
        }

        private void WriteRoot(BinaryWriter writer)
        {
            writer.Write(root_info.cOrphans);
            writer.Write(Convert.ToUInt32(root_info.ibFileEof));
            writer.Write(Convert.ToUInt32(root_info.ibAMapLast));
            writer.Write(Convert.ToUInt32(root_info.cbAMapFree));
            writer.Write(Convert.ToUInt32(root_info.cbPMapFree));

            writer.Write(Convert.ToUInt32(root_info.brefNBT.BlockIdValue));
            writer.Write(Convert.ToUInt32(root_info.brefNBT.Position));

            writer.Write(Convert.ToUInt32(root_info.brefBBT.BlockIdValue));
            writer.Write(Convert.ToUInt32(root_info.brefBBT.Position));

            writer.Write(root_info.fAMapValid);
            writer.Write(root_info.bARVec);
            writer.Write(root_info.cARVec);
        }

        public CommonHeader CommonHeader
        {
            get { return this; }
        }

        public byte CryptMethod
        {
            get
            {
                return bCryptMethod;
            }

            set
            {
                bCryptMethod = value;
            }
        }

        public long NextBlockId
        {
            get
            {
                return bidNextB.BlockIdValue;
            }
            set
            {
                bidNextB.BlockIdValue = value;
            }
        }

        public long NextPageId
        {
            get
            {
                return bidNextP.BlockIdValue;
            }
            set
            {
                bidNextP.BlockIdValue = value;
            }
        }

        public uint[] NodeIdCounters
        {
            get
            {
                return rgnid;
            }
            set
            {
                rgnid = value;
            }
        }

        public byte[] FreeMapEntries
        {
            get
            {
                return rgbFM;
            }
        }

        public byte[] FreePageMapEntries
        {
            get
            {
                return rgbFP;
            }
        }

        public uint[] NodeIDCounters
        {
            get { return rgnid; }
        }

        public Root Root
        {
            get
            {
                return root_info;
            }
        }

        public IBlockReference RootNbtLocation
        {
            get
            {
                return root_info.brefNBT;
            }
        }

        public IBlockReference RootBbtLocation
        {
            get
            {
                return root_info.brefBBT;
            }
        }
    }
}
