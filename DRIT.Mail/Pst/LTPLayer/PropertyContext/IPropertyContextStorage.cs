using System.Collections.Generic;
using DRIT.Mail.Mapi.Property;

namespace DRIT.Mail.Pst.LTPLayer.PropertyContext
{
    internal interface IPropertyContextStorage
    {
        PCBTHRecord GetRecord(PstPropertyTag propertyTag);

        IEnumerable<PCBTHRecord> GetRecords(); 

        byte[] GetValue(PCBTHRecord pcRecord);

        byte[] GetValue(PropertyIdentifier key);

        Dictionary<ushort, PCBTHRecord> Records { get; }

        void SetHeapOrSubNodeValue(ushort propertyId, byte[] value);

        void SetPtypObjectValue(ushort propertyId, byte[] value);

        void SetPtypObjectReference(ushort propertyId, uint nid, uint size);

        void SetRecord(PCBTHRecord record);

        void Read();

        void Write();
    }
}
