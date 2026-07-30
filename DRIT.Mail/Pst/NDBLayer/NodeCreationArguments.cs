using System.Collections.Generic;

namespace DRIT.Mail.Pst.NDBLayer
{
    internal class NodeCreationArguments
    {
        public NodeCreationArguments()
        {
            this.NidTypeDataPairs = new List<NidTypeDataPair>();
            
        }

        public NodeCreationArguments(NidTypeDataPair nidTypeDataPair)
            : this()
        {
            this.NidTypeDataPairs.Add(nidTypeDataPair);
        }

        public List<NidTypeDataPair> NidTypeDataPairs { get; private set; }

    }
}
