namespace DRIT.Mail.Pst.PhysicalLayout.Header
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi.Structures;
    using DRIT.Mail.Pst.Shared.Algorithms;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Structures;

    /// <summary>
    /// <para>The Unicode commonHeader structure</para>
    /// <para>Located at offset zero, all parsing of a PST file begins with reading the commonHeader.
    /// Most important among the commonHeader fields is the Root structure, which tells you
    /// the location of the NBT and BBT Root pages.</para>
    /// <para>[MS-PST] 2.2.2.6</para>
    /// </summary>
    internal class UnicodeHeader : CommonHeader, IHeader
    {
        public const int Size = 568;

        /// <summary>
        /// Unused
        /// </summary>
        public UnicodeBlockID bidUnused = new UnicodeBlockID(){Value = 0x100000004U};

        /// <summary>
        /// The page id counter
        /// </summary>
        public UnicodeBlockID bidNextP;

        /// <summary>
        ///     This is a monotonically-increasing value that is modified every time the PST file's HEADER structure is modified. 
        /// </summary>
        public uint dwUnique;

        /// <summary>
        /// Array of node_id counters, one per node type
        /// </summary>
        public uint[] rgnid = new uint[(int)NidType.NID_TYPE_MAX];

        public ulong qwUnused;

        /// <summary>
        /// The Root info for this database
        /// </summary>
        public Root root_info;

        public uint dwAlign;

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
        public ushort rgbReserved;

        /// <summary>
        /// The block id counter
        /// </summary>
        public UnicodeBlockID bidNextB;

        public uint dwCRCFull;

        public byte[] rgbVersionEncoded = new byte[]{0,0,0};

        //public byte[] rgbVersionEncoded = new byte[] { 0x44, 0x64, 0x49 };
        /// <summary>
        /// Implementation specific
        /// </summary>
        public byte bLockSemaphore;

        /// <summary>
        /// Implementation specific
        /// </summary>
        public byte[] rgbLock = new byte[32];

        public const int offset_of_dwCRCFull = 524;

        public bool StopAtdwCRCFull { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public UnicodeHeader()
        {
            root_info = new Root();
            root_info.brefBBT = new UnicodeBlockReference();
            root_info.brefNBT = new UnicodeBlockReference();

            bidNextB = new UnicodeBlockID(0);
            bidNextP = new UnicodeBlockID(0);
            wVer = 23;
            //this.bidUnused = new UnicodeBlockID();
            //this.bidUnused.Value = 0;

            dwUnique = 0;
            rgnid = BuildRgnid();

            qwUnused = 0;
            dwAlign = 0;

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
            rgbReserved = 0;
            

        }

        

        public override void Read(BinaryReader reader)
        {
            base.Read(reader);
            bidUnused.Value = reader.ReadUInt64();
            bidNextP.Value = reader.ReadUInt64();
            dwUnique = reader.ReadUInt32();
            Readrgnid(reader);
            qwUnused = reader.ReadUInt64();
            ReadRoot(reader);
            dwAlign = reader.ReadUInt32();
            rgbFM = reader.ReadBytes(rgbFM.Length);
            rgbFP = reader.ReadBytes(rgbFP.Length);
            bSentinel = reader.ReadByte();
            bCryptMethod = reader.ReadByte();
            rgbReserved = reader.ReadUInt16();
            bidNextB.Value = reader.ReadUInt64();
            dwCRCFull = reader.ReadUInt32();
            if (StopAtdwCRCFull)
            {
                return;
            }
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
            root_info.ibFileEof = Convert.ToInt64(reader.ReadUInt64());
            root_info.ibAMapLast = Convert.ToInt64(reader.ReadUInt64());
            root_info.cbAMapFree = Convert.ToInt64(reader.ReadUInt64());
            root_info.cbPMapFree = Convert.ToInt64(reader.ReadUInt64());

            root_info.brefNBT.BlockIdValue = Convert.ToInt64(reader.ReadUInt64());
            root_info.brefNBT.Position = Convert.ToInt64(reader.ReadUInt64());

            root_info.brefBBT.BlockIdValue = Convert.ToInt64(reader.ReadUInt64());
            root_info.brefBBT.Position = Convert.ToInt64(reader.ReadUInt64());

            root_info.fAMapValid = reader.ReadByte();
            root_info.bARVec = reader.ReadByte();
            root_info.cARVec = reader.ReadUInt16();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <remarks>
        ///     First write the header to an in memory stream to be able to calculate the partial and full CRC.
        /// </remarks>
        public void WriteWithCalculatingCrc(BinaryWriter writer)
        {
            var buffer = new byte[Size];
            int length;
            using (var stream = new MemoryStream(buffer, 0, buffer.Length, true))
            {
                Write(new BinaryWriter(stream));
                length = (int)stream.Position;
                dwCRCPartial = Crc32.Compute(buffer, 8, CrcPartialLength);
                dwCRCFull = Crc32.Compute(buffer, 8, CrcFullLength);
                stream.Position = 0;
                Write(new BinaryWriter(stream));
                length = (int)stream.Position;
            }
            writer.Write(buffer, 0, length);
        }

        internal void CalculateCRCs()
        {
            var buffer = new byte[Size];
            using (var stream = new MemoryStream(buffer, 0, buffer.Length, true))
            {
                Write(new BinaryWriter(stream));
            }
            dwCRCPartial = Crc32.Compute(buffer, 8, CrcPartialLength);
            dwCRCFull = Crc32.Compute(buffer, 8, CrcFullLength);
        }

        public override void Write(BinaryWriter writer)
        {
            base.Write(writer);
            writer.Write(bidUnused.Value);
            writer.Write(bidNextP.Value);
           //writer.Write(this.bidNextB);
            writer.Write(dwUnique);
            Writergnid(writer);
            writer.Write(qwUnused);
            WriteRoot(writer);
            writer.Write(dwAlign);
            writer.Write(rgbFM);
            writer.Write(rgbFP);
            writer.Write(bSentinel);
            writer.Write(bCryptMethod);

            //this.rgbReserved = Convert.ToUInt16(this.bidNextB.Value * 10000);
            writer.Write(rgbReserved);
            writer.Write(bidNextB.Value);
            writer.Write(dwCRCFull);
            writer.Write(rgbVersionEncoded);
            writer.Write(bLockSemaphore);
            writer.Write(rgbLock);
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

        public uint CalculateCRCFull(Stream stream)
        {
            stream.Position = 8;
            var buffer = new byte[CrcFullLength];
            int totalRead = 0;
            while (totalRead < buffer.Length)
            {
                int read = stream.Read(buffer, totalRead, buffer.Length - totalRead);
                if (read == 0) break;
                totalRead += read;
            }
            return Crc32.Compute(buffer, 0, totalRead);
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
            writer.Write(root_info.ibFileEof);
            writer.Write(root_info.ibAMapLast);
            writer.Write(root_info.cbAMapFree);
            writer.Write(root_info.cbPMapFree);

            writer.Write(Convert.ToUInt64(root_info.brefNBT.BlockIdValue));
            writer.Write(Convert.ToUInt64(root_info.brefNBT.Position));

            writer.Write(Convert.ToUInt64(root_info.brefBBT.BlockIdValue));
            writer.Write(Convert.ToUInt64(root_info.brefBBT.Position));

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
                OnHeaderChanged();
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
                OnHeaderChanged();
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

        private void OnHeaderChanged()
        {
            dwUnique++;
        }
    }
}
