using System.Collections.Generic;
using System.Linq;
using DRIT.Mail.Pst.NDBLayer.DataStructures;
using DRIT.Mail.Pst.PhysicalLayout;
using DRIT.Mail.Pst.Shared.Bytes;

namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    internal class HeapOnNodeComparer
    {
        private HeapOnNodeReaderWriter _heapOnNodeA;

        private HeapOnNodeReaderWriter _heapOnNodeB;

        internal HeapOnNodeComparer(HeapOnNodeReaderWriter heapOnNodeA, HeapOnNodeReaderWriter heapOnNodeB)
        {
            _heapOnNodeA = heapOnNodeA;
            _heapOnNodeB = heapOnNodeB;
        }

        public static HeapOnNodeComparer Create(AbstractPstFile fileA, AbstractPstFile fileB, uint nid)
        {
            return Create(fileA, fileB, nid, nid);
        }

        public static HeapOnNodeComparer Create(AbstractPstFile fileA, AbstractPstFile fileB, uint nidA, uint nidB)
        {
            var heapOnNodeA = new HeapOnNodeReaderWriter(fileA.NodeDatabase,
                fileA.NodeDatabase.GetNode(new NodeID() {Value = nidA}).Value);
            var heapOnNodeB = new HeapOnNodeReaderWriter(fileB.NodeDatabase,
                fileB.NodeDatabase.GetNode(new NodeID() { Value = nidB }).Value);

            heapOnNodeA.Read(fileA.GetDataBlockStream());
            heapOnNodeB.Read(fileB.GetDataBlockStream());


            return new HeapOnNodeComparer(heapOnNodeA, heapOnNodeB);
        }

        public HeapOnNodeDifferences GetDifferences()
        {
            var differences = new HeapOnNodeDifferences();

            var heapIdsA = _heapOnNodeA.HeapOnNodeBlocks[0].GetHeapIds().ToArray();
            var heapIdsB = _heapOnNodeB.HeapOnNodeBlocks[0].GetHeapIds().ToArray();

            var heapIdsOnlyInA = heapIdsA.Except(heapIdsB);

            var onlyInA = new List<HeapIDValuePair>();
            foreach (var heapId in heapIdsOnlyInA)
            {
                onlyInA.Add(new HeapIDValuePair(){HeapID = heapId,Value = _heapOnNodeA.GetData(heapId)});
            }
            differences.OnlyInA = onlyInA.ToArray();


            var heapIdsOnlyInB = heapIdsB.Except(heapIdsA);
            var onlyInB = new List<HeapIDValuePair>();
            foreach (var heapId in heapIdsOnlyInB)
            {
                onlyInB.Add(new HeapIDValuePair() { HeapID = heapId, Value = _heapOnNodeB.GetData(heapId) });
            }
            differences.OnlyInA = onlyInA.ToArray();

            var heapIdsIntersect = heapIdsA.Intersect(heapIdsB);

            var same = new List<HeapIDValuePair>();
            var different = new List<HeapIDValueDifference>();
            var byteArrayComparer = new ByteArrayComparer();
            foreach (var heapId in heapIdsIntersect)
            {
                var valueA = _heapOnNodeA.GetData(heapId);
                var valueB = _heapOnNodeB.GetData(heapId);

                if (byteArrayComparer.Equals(valueA, valueB))
                {
                    same.Add(new HeapIDValuePair() { HeapID = heapId, Value = valueA });
                }
                else
                {
                    different.Add(new HeapIDValueDifference(){HeapID = heapId,ValueA = valueA,ValueB = valueB});
                }
            }
            differences.Same = same.ToArray();
            differences.Different = different.ToArray();
            return differences;
        }
    }
}
