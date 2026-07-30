using System;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.LTPLayer.PropertyContext;
using DRIT.Mail.Pst.LTPLayer.HeapOnNode;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer
{
    internal class SingleBlockPropertyContextStorage : StubPropertyContextStorage
    {
        private SingleBlockHeapOnNode _heapOnNode;

        public SingleBlockPropertyContextStorage(PropertyContextReaderWriter propertyContext, SingleBlockHeapOnNode heapOnNode) : base(propertyContext)
        {
            this._heapOnNode = heapOnNode;
        }

        public override byte[] GetValue(PCBTHRecord pcRecord)
        {
            if (PropertyTypeDefinitions.Get(pcRecord.PropTypeValue).FitsInFourBytes)
            {
                return pcRecord.dwValueHnid;
            }

            HeapNodeID heapNodeId = BitConverter.ToUInt32(pcRecord.dwValueHnid, 0);
            if (HeapNodeID.IsHeapId(heapNodeId))
            {
                return this._heapOnNode.GetData(heapNodeId.Value);
            }

            throw new InvalidOperationException(string.Format("Invalid HNID {0}", heapNodeId));
        }
    }
}
