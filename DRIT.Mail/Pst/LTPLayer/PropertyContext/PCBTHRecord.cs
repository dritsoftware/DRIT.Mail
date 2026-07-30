using System;
using System.IO;
using System.Linq;
using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.Shared.Collections;

namespace DRIT.Mail.Pst.LTPLayer.PropertyContext
{
    /// <summary>
    ///     2.3.3.3 PC BTH Record - Page 60
    /// </summary>
    internal class PCBTHRecord
    {
        public ushort wPropId;

        public byte[] Key
        {
            get
            {
                return BitConverter.GetBytes(wPropId);
            }
            
        }

        public byte[] Value
        {
            get
            {
                return BitConverter.GetBytes(wPropType).Join(dwValueHnid);
            }

        }

        public PstPropertyTag PstPropertyTag
        {
            get
            {
                return (PstPropertyTag)wPropId;
            }
        }

        public PropertyIdentifier PropIdValue
        {
            get
            {
                return (PropertyIdentifier)wPropId;
            }

            set
            {
                wPropId = (ushort)value;
            }
        }

        public ushort wPropType;

        public PropertyType PropTypeValue
        {
            get
            {
                return (PropertyType)wPropType;
            }

            set
            {
                wPropType = (ushort)value;
            }
        }

        public byte[] dwValueHnid;

        public bool IsValueHeapId
        {
            get
            {
                return HeapNodeID.IsHeapId(BitConverter.ToUInt32(dwValueHnid, 0));
            }
        }


        public long StartPosition;

        public long EndPosition;

        public void Read(BinaryReader reader)
        {
            wPropId = reader.ReadUInt16();
            wPropType = reader.ReadUInt16();
            dwValueHnid = reader.ReadBytes(4);         
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(wPropId);
            writer.Write(wPropType);
            writer.Write(dwValueHnid);
        }

    }
}
