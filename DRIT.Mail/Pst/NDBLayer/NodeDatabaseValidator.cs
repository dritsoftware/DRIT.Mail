using System;
using System.Collections.Generic;
using System.Linq;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.NDBLayer
{
    internal class NodeDatabaseValidator : IValidator
    {
        private AbstractNodeDatabase _nodeDatabase;

        public NodeDatabaseValidator(AbstractNodeDatabase nodeDatabase):this(nodeDatabase,new ValidationResults())
        {
            
        }

        public NodeDatabaseValidator(AbstractNodeDatabase nodeDatabase, ValidationResults validationResults)
        {
            this._nodeDatabase = nodeDatabase;
            this._validationResults = validationResults;
        }

        private ValidationResults _validationResults;

        public ValidationResults Results
        {
            get
            {
                return this._validationResults;
            }
        }

        internal void SetValidationResults(ValidationResults results)
        {
            if (results != null)
            {
                this._validationResults = results;
            }
        }

        public bool IsValid()
        {
            return this._validationResults.Items.Count == 0;
        }

        public void Validate()
        {
            //TODO Should fill somewhere else
            this._nodeDatabase.LargeBlocks.FillEntryReferencesByBlockId();
            this._nodeDatabase.SubNodeBlocks.FillEntryReferencesByBlockId();
            foreach (var entry in this._nodeDatabase.Blocks.Values)
            {
               
                if (!this._nodeDatabase.HasNonBlockPageReference(entry.BlockReference.BlockIdValue))
                {
                    //var node = this._nodeDatabase.GetNode(entry);
                    this._validationResults.AddError("NDB", "NodeDatabaseValidator",
                        string.Format("Couldn't find BBT entry in the RBT ({0})", entry.BlockReference.BlockIdValue.ToString("X")));
                    continue;
                }

                int count = this._nodeDatabase.GetNonBlockPageReferenceCount(entry.BlockReference.BlockIdValue);

                if (count + 1 != entry.ReferenceCount)
                {
                    this._validationResults.AddError("NDB", "NodeDatabaseValidator",
                        string.Format("BBT entry ({0}) has different refcount in RBT ({1} vs {2})", entry.BlockReference.BlockIdValue.ToString("X"), entry.ReferenceCount, count+1));
                }
            }
            this.ValidateHeaderNIDHighWaterMarks();
        }

        private void ValidateHeaderNIDHighWaterMarks()
        {
            var maxNidIndexByType = new uint[(int)NidType.NID_TYPE_MAX];

            var specialInternalNids = new HashSet<uint>(Enum.GetValues(typeof(SpecialInternalNid)).Cast<uint>());

            foreach (var entry in this._nodeDatabase.Nodes.Values)
            {
                var node = this._nodeDatabase.GetNode(entry);

                foreach (var subNode in node.SubNodes.Values)
                    UpdateMaxNidIndex(maxNidIndexByType, subNode.SlEntry.Nid.NidType, subNode.SlEntry.Nid.NidIndex);

                if (specialInternalNids.Contains(entry.Nid.Value))
                    continue;

                UpdateMaxNidIndex(maxNidIndexByType, entry.Nid.NidType, entry.Nid.NidIndex);
            }

            for (int i = 0; i < (int)NidType.NID_TYPE_MAX; i++)
            {
                var headerValue = this._nodeDatabase.File.Header.NodeIDCounters[i];
                var maxNidIndex = maxNidIndexByType[i];
                if (headerValue < maxNidIndex)
                {
                    this._validationResults.AddError("NDB", "NodeDatabaseValidator",
                        string.Format(
                            "Header NID high-water mark is too low: (type={0}, header={1:X}, maxNidIndex={2:X})",
                            i, headerValue, maxNidIndex));
                }
            }
        }

        private static void UpdateMaxNidIndex(uint[] maxByType, NidType nidType, uint nidIndex)
        {
            int typeIdx = (int)nidType;
            if (typeIdx >= 0 && typeIdx < maxByType.Length && nidIndex > maxByType[typeIdx])
                maxByType[typeIdx] = nidIndex;
        }
    }
}
