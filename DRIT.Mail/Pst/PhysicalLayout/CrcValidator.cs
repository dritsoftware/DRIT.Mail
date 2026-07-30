using System.IO;
using DRIT.Mail.Pst.Algorithms;
using DRIT.Mail.Pst.Shared.Algorithms;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    /// <summary>
    ///     Validates CRC of blocks and pages in a PST file.
    /// </summary>
    internal class CrcValidator : IValidator
    {
        private AbstractPstFile _file;

        private ValidationResults _validationResults;

        public CrcValidator(AbstractPstFile file):this(file, new ValidationResults())
        {
            
        }

        public CrcValidator(AbstractPstFile file, ValidationResults validationResults)
        {
            _file = file;
            _validationResults = validationResults;
        }

        public bool IsValid()
        {
            return _validationResults.Items.Count == 0;
        }

        public void Validate()
        {
            ValidateBlockCRCs();
            ValidatePageCRCs();
        }

        public ValidationResults Results
        {
            get { return _validationResults; }
        }

        private void ValidateBlockCRCs()
        {
            int blockTrailerSize = _file.NodeDatabase.NdbConfiguration.BlockTrailerSize;
            foreach (var entry in _file.NodeDatabase.Blocks.Values)
            {
                var stream = _file.Stream;
                var reader = new BinaryReader(stream);

                stream.Position = entry.GetBlockStartPosition();
                var data = reader.ReadBytes(entry.UnalignedBlockSize);

                var calculatedCrc = Crc32.Compute(data);
                stream.Position = entry.GetBlockStartPosition() + entry.AlignedBlockSize - blockTrailerSize;
                var blockTrailer = _file.NodeDatabase.CreateBlockTrailer();
                blockTrailer.Read(reader);

                if (calculatedCrc != blockTrailer.Crc)
                {
                    _validationResults.AddError("PhysicalLayout", "CrcValidator",
                        string.Format(
                            "Invalid block (bid={0}, ib={1}, cb={2}, cRef={3}): CRC mismatch (read {4}, computed {5})", entry.BlockReference.BlockIdValue.ToString("X"), entry.BlockReference.Position, entry.UnalignedBlockSize, entry.ReferenceCount, blockTrailer.Crc.ToString("X8"), calculatedCrc.ToString("X8")));
                }


            }
        }

        private void ValidatePageCRCs()
        {
            var pageSize = _file.NodeDatabase.NdbConfiguration.PageSize;
            foreach (var position in _file.NodeDatabase.BtPagesManager.PositionBtPageMap.Keys)
            {
                var stream = _file.Stream;
                var reader = new BinaryReader(stream);
                stream.Position = position;
                var page = _file.NodeDatabase.BtPagesManager.PositionBtPageMap[position];
                var data = reader.ReadBytes(pageSize - page.PageTrailer.Size());

                var calculatedCrc = Crc32.Compute(data);
                if (calculatedCrc != page.PageTrailer.Crc)
                {
                    _validationResults.AddError("PhysicalLayout", "CrcValidator",
                        string.Format(
                            "Invalid page (bid={0}, ib={1}): CRC mismatch (read {2}, computed {3})", page.PageTrailer.BlockIdValue.ToString("X"), position, page.PageTrailer.Crc.ToString("X8"), calculatedCrc.ToString("X8")));
                }

                var calculatedSignature = BlockSignature.ComputeSignature(page.PageTrailer.BlockIdValue, position);
                if (calculatedSignature != page.PageTrailer.Signature)
                {
                    _validationResults.AddError("PhysicalLayout", "CrcValidator",
                        string.Format(
                            "Invalid page (bid={0}, ib={1}): Invalid signature (read {2}, computed {3})", page.PageTrailer.BlockIdValue.ToString("X"), position, page.PageTrailer.Signature.ToString("X4"), calculatedSignature.ToString("X4")));
                }
            }
        }
    }
}
