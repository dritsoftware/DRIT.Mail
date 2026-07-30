namespace DRIT.Mail.Pst.UnitTest.LTPLayer
{
    using System.IO;

    using DRIT.Mail.Pst.Algorithms;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.NDBLayer;

    internal class SingleBlockHeapOnNode : AbstractHeapOnNodeReaderWriter
    {
        public SingleBlockHeapOnNode(NdbConfiguration ndbConfiguration)
            : base(ndbConfiguration)
        {
        }

        public override void Read(Stream stream)
        {
            HeapOnNodeBlock heapOnNodeBlock = null;
            var reader = new BinaryReader(stream);
            heapOnNodeBlock = new HeapOnNodeBlock(stream, HeapOnNodeDataBlockType.Header,0, this.Validator, base._ndbConfiguration);
            heapOnNodeBlock.Read();
            this.HeapOnNodeBlocks.Add(heapOnNodeBlock);
        }

        public override void Write()
        {
            throw new System.NotImplementedException();
        }

        public override HeapNodeID WriteDataToSubnode(byte[] value)
        {
            throw new System.NotImplementedException();
        }

        public void Write(Stream stream)
        {
            this.HeapOnNodeBlocks[0].WriteHeaderAndPageMap(new BinaryWriter(stream));
        }
    }
}
