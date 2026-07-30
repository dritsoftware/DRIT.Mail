using System.IO;
using DRIT.Mail.Pst.NDBLayer;

namespace DRIT.Mail.Pst.PhysicalLayout.Header
{
    using System;

    /// <summary>
    ///     Represents a common part for all types of PST Headers.
    /// </summary>
    internal class CommonHeader
    {
        /// <summary>
        ///     Length in bytes of the CRC partial region (bytes [8, 479)).
        ///     Reference: MS-PST 2.2.2.7 HRPARTIAL.
        /// </summary>
        public const int CrcPartialLength = 471;

        /// <summary>
        ///     Length in bytes of the CRC full region (bytes [8, 524)).
        ///     Reference: MS-PST 2.2.2.7.1 HEADERFULLCRC (Unicode only).
        /// </summary>
        public const int CrcFullLength = 516;

        /// <summary>
        /// Always hlmagic
        /// </summary>
        public uint dwMagic;

        public uint dwCRCPartial;

        /// <summary>
        /// Client magic number, eg pst_magic
        /// </summary>
        public ushort wMagicClient;

        /// <summary>
        ///     Gets the client signature.
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     \x41\x42 (AB) - AB is used for PAB files
        ///     \x53\x4d (SM) - SM is used for PST files
        ///     \x53\x4f (SO) - SO is used for OST files
        /// </remarks>
        public ClientSignatureType? ClientSignatureType
        {
            get
            {
                byte[] wMagicClientBytes = BitConverter.GetBytes(wMagicClient);

                if (wMagicClientBytes[0] == 0x41 && wMagicClientBytes[1] == 0x42)
                {
                    return Header.ClientSignatureType.Pab;
                }

                if (wMagicClientBytes[0] == 0x53 && wMagicClientBytes[1] == 0x4D)
                {
                    return Header.ClientSignatureType.Pst;
                }

                if (wMagicClientBytes[0] == 0x53 && wMagicClientBytes[1] == 0x4F)
                {
                    return Header.ClientSignatureType.Ost;
                }

                return null;
            }
            set
            {
                if (value == Header.ClientSignatureType.Pab)
                {
                    wMagicClient = BitConverter.ToUInt16(new byte[] { 0x41 ,0x42}, 0);
                }

                if (value == Header.ClientSignatureType.Pst)
                {
                    wMagicClient = BitConverter.ToUInt16(new byte[] { 0x53, 0x4D }, 0);
                }

                if (value == Header.ClientSignatureType.Ost)
                {
                    wMagicClient = BitConverter.ToUInt16(new byte[] { 0x53, 0x4F }, 0);
                }
            }
        }

        public NdbVersion? NdbVersion
        {
            get
            {
                if (wVer == 0x0E || wVer == 0x0F)
                {
                    return Header.NdbVersion.Ansi;
                }

                if (wVer == 0x15 || wVer == 0x17)
                {
                    return Header.NdbVersion.Unicode;
                }

                if (wVer == 0x24)
                {
                    return Header.NdbVersion.Unicode4k;
                }
                return null;
            }
            set
            {
                wVer = Convert.ToUInt16((int)value);
            }
        }
        //public const int offset_of_wMagicClient = sizeof(UInt32) + sizeof(UInt32);

        /// <summary>
        /// Version of the file, FileFormatVersion
        /// </summary>
        public ushort wVer;

        public int FileFormatVersion
        {
            get
            {
                return Convert.ToInt32(wVer);
            }
        }
        /// <summary>
        /// Client version, DatabaseType
        /// </summary>
        public ushort wVerClient;

        /// <summary>
        /// Always 0x1
        /// </summary>
        public byte bPlatformCreate;

        /// <summary>
        /// Always 0x1
        /// </summary>
        public byte bPlatformAccess;

        /// <summary>
        /// Implementation specific
        /// </summary>
        /// <remarks>
        ///     dwReserved1
        /// </remarks>
        public uint dwOpenDBID;

        /// <summary>
        /// Implementation specific
        /// </summary>
        /// <remarks>
        ///     dwReserved2
        /// </remarks>
        public uint dwOpenClaimID;

        public const int offset_of_wMagicClient = 8;

        public CommonHeader()
        {
            dwMagic = BitConverter.ToUInt32(new byte[] { 0x21, 0x42, 0x44, 0x4E },0);
            wMagicClient = BitConverter.ToUInt16(new byte[] { 0x53, 0x4D },0);

            wVerClient = 19;
            bPlatformCreate = 0x01;
            bPlatformAccess = 0x01;
            dwOpenDBID = 0;
            dwOpenClaimID = 0;
        }

        protected uint[] BuildRgnid()
        {
            uint[] rgnid = new uint[(uint) NidType.NID_TYPE_MAX];

            rgnid[(int)NidType.NID_TYPE_HID] = 0x400;
            rgnid[(int)NidType.NID_TYPE_INTERNAL] = 0x400;
            rgnid[(int)NidType.NID_TYPE_NORMAL_FOLDER] = 0x400;
            rgnid[(int)NidType.NID_TYPE_SEARCH_FOLDER] = 0x4000;
            rgnid[(int)NidType.NID_TYPE_NORMAL_MESSAGE] = 0x10000;
            rgnid[(int)NidType.NID_TYPE_ATTACHMENT] = 0x400;
            rgnid[(int)NidType.NID_TYPE_SEARCH_UPDATE_QUEUE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_SEARCH_CRITERIA_OBJECT] = 0x400;
            rgnid[(int)NidType.NID_TYPE_ASSOC_MESSAGE] = 0x8000;
            rgnid[(int)NidType.NID_TYPE_STORAGE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_CONTENTS_TABLE_INDEX] = 0x400;
            rgnid[(int)NidType.NID_TYPE_RECEIVE_FOLDER_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_OUTGOING_QUEUE_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_HIERARCHY_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_CONTENTS_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_ASSOC_CONTENTS_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_SEARCH_CONTENTS_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_ATTACHMENT_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_RECIPIENT_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_SEARCH_TABLE_INDEX] = 0x400;
            rgnid[(int)NidType.NID_TYPE_CONTENTS_SMP] = 0x400;
            rgnid[(int)NidType.NID_TYPE_ASSOCIATED_CONTENTS_SMP] = 0x400;
            rgnid[(int)NidType.NID_TYPE_CHANGE_HISTORY_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_TOMBSTONE_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_TOMBSTONE_DATE_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_LREP_DUPS_TABLE] = 0x400;
            rgnid[(int)NidType.NID_TYPE_FOLDER_PATH_TOMBSTONE_TABLE] = 0x400;
            rgnid[0x1B] = 0x400;
            rgnid[0x1C] = 0x400;
            rgnid[0x1D] = 0x400;
            rgnid[0x1E] = 0x400;
            rgnid[(int)NidType.NID_TYPE_LTP] = 0x400;

            return rgnid;
        }

        public virtual void Read(BinaryReader reader)
        {
            dwMagic = reader.ReadUInt32();
            dwCRCPartial = reader.ReadUInt32();
            wMagicClient = reader.ReadUInt16();
            wVer = reader.ReadUInt16();
            wVerClient = reader.ReadUInt16();
            bPlatformCreate = reader.ReadByte();
            bPlatformAccess = reader.ReadByte();
            dwOpenDBID = reader.ReadUInt32();
            dwOpenClaimID = reader.ReadUInt32();
        }

        public virtual void Write(BinaryWriter writer)
        {
           writer.Write(dwMagic);
           writer.Write(dwCRCPartial);
           writer.Write(wMagicClient);
           writer.Write(wVer);
           writer.Write(wVerClient);
           writer.Write(bPlatformCreate);
           writer.Write(bPlatformAccess);
           writer.Write(dwOpenDBID);
           writer.Write(dwOpenClaimID);
        }
    }
}
