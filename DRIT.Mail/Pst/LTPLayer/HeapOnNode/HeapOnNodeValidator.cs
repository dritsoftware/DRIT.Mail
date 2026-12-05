using System;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    internal class HeapOnNodeValidator
    {
        private AbstractHeapOnNodeReaderWriter _heapOnNode;

        internal HeapOnNodeValidator()
        {
            
        }

        public HeapOnNodeValidator(AbstractHeapOnNodeReaderWriter heapOnNode)
        {
            _heapOnNode = heapOnNode;
            _validationResults = new ValidationResults();
        }
        private ValidationResults _validationResults;

        internal ValidationResults ValidationResults
        {
            get
            {
                return _validationResults;
            }
        }

        internal void SetValidationResults(ValidationResults results)
        {
            if (results != null)
            {
                _validationResults = results;
            }
        }

        public void ValidateHeader(HeapOnNodeHeader header, long heapOnNodeLength)
        {
            if (header.bSig != 0xEC)
            {
                ValidationResults.AddError("LTP", "HeapOnNodeValidator",
                    string.Format("Heap-on-Node Header bSig should be 0xEC. Actual value: 0x{0:X2}", header.bSig));
            }

            if (!Enum.IsDefined(typeof(HeapClientSignature), header.bClientSig))
            {
                // Cast to byte: an enum value cannot be formatted with a width ("X2") and would throw a
                // FormatException instead of recording the issue.
                ValidationResults.AddError("LTP", "HeapOnNodeValidator",
                    string.Format("Heap-on-Node Header bClientSig is not valid. Actual value: 0x{0:X2}", (byte)header.bClientSig));
            }

            if(IsOdd(header.ibHnpm))
            {
                ValidationResults.AddError("LTP", "HeapOnNodeValidator",
                    string.Format("Heap-on-Node Header ibHnpm cannot be an odd number. Actual value: {0}", header.ibHnpm));
            }

            if (header.ibHnpm > heapOnNodeLength)
            {
                ValidationResults.AddError("LTP", "HeapOnNodeValidator",
                    string.Format("Heap-on-Node Header ibHnpm is greater than the block length. Actual value: {0}", header.ibHnpm));
            }

            if (header.hidUserRoot == 0)
            {
                ValidationResults.AddError("LTP", "HeapOnNodeValidator",
                    "Heap-on-Node Header hidUserRoot should not be 0.");
            }
        }

        public static bool IsOdd(int value)
        {
            return value % 2 != 0;
        }
    }
}
