using System.Collections.Generic;
using System.Diagnostics;
using DRIT.Mail.Mapi.Property;

namespace DRIT.Mail.Pst.LTPLayer.PropertyContext
{
    internal class StubPropertyContextStorage : IPropertyContextStorage
    {
        protected PropertyContextReaderWriter _propertyContext;

        private Dictionary<ushort, PCBTHRecord> _records;

        public StubPropertyContextStorage(PropertyContextReaderWriter propertyContext)
        {
            _records = new Dictionary<ushort, PCBTHRecord>();
            HeapOrSubNodeValues = new Dictionary<ushort, byte[]>();
            PtypObjectValues = new Dictionary<ushort, byte[]>();
            _propertyContext = propertyContext;
        }
        public Dictionary<ushort, PCBTHRecord> Records
        {
            get
            {
                return _records;
            }
        }

        /// <summary>
        ///     
        /// </summary>
        public Dictionary<ushort, byte[]> HeapOrSubNodeValues { get; private set; }

        public Dictionary<ushort, byte[]> PtypObjectValues { get; private set; }

        public PCBTHRecord GetRecord(PstPropertyTag propertyTag)
        {
            return Records[(ushort)propertyTag];
        }

        public IEnumerable<PCBTHRecord> GetRecords()
        {
            return Records.Values;
        }

        public virtual byte[] GetValue(PCBTHRecord pcRecord)
        {
      
            if (PropertyTypeDefinitions.Get(pcRecord.PropTypeValue).FitsInFourBytes)
            {
                return pcRecord.dwValueHnid;
            }

            if (HeapOrSubNodeValues.ContainsKey(pcRecord.wPropId))
            {
                return HeapOrSubNodeValues[pcRecord.wPropId];
            }

            return null;
        }

        public byte[] GetValue(PropertyIdentifier key)
        {
            if (!Records.ContainsKey((ushort)key))
            {
                return null;
            }
            return GetValue(Records[(ushort)key]);
        }

        public void SetHeapOrSubNodeValue(ushort propertyId, byte[] value)
        {
            if (HeapOrSubNodeValues.ContainsKey(propertyId))
            {
                HeapOrSubNodeValues[propertyId] = value;
            }
            else
            {
                HeapOrSubNodeValues.Add(propertyId, value);
            }
        }

        public void SetPtypObjectValue(ushort propertyId, byte[] value)
        {
            if (PtypObjectValues.ContainsKey(propertyId))
            {
                PtypObjectValues[propertyId] = value;
            }
            else
            {
                PtypObjectValues.Add(propertyId, value);
            }
        }

        public void SetRecord(PCBTHRecord record)
        {
            if (Records.ContainsKey(record.wPropId))
            {
                Records[record.wPropId] = record;
            }
            else
            {
                Records.Add(record.wPropId, record);
            }
        }

        public virtual void Read()
        {
            
        }

        public virtual void Write()
        {
            
        }
    }
}
