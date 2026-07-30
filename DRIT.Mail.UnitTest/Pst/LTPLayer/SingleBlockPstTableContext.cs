namespace DRIT.Mail.Pst.UnitTest.LTPLayer
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.Algorithms;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Pst.NDBLayer;

    internal class SingleBlockUnicodeTableContext : TableContextReaderWriter
    {
        public SingleBlockUnicodeTableContext()
            : this(new SingleBlockHeapOnNode(NdbConfiguration.CreateUnicodeNdbConfiguration()))
        {
        }

        public SingleBlockUnicodeTableContext(SingleBlockHeapOnNode singleBlockHeapOnNode):base(singleBlockHeapOnNode)
        {
            
        }
    }
}
