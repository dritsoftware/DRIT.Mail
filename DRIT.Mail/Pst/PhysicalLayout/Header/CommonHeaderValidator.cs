using System;
using System.IO;
using DRIT.Mail.Pst.Shared.Algorithms;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.PhysicalLayout.Header
{
    using DRIT.Mail.Pst.Shared.Extensions;

    internal class CommonHeaderValidator : IValidator
    {
        private IHeader _header;

        private ValidationResults _validationResults;

        public CommonHeaderValidator(IHeader header)
            : this(header, new ValidationResults())
        {
        }

        public CommonHeaderValidator(IHeader header, ValidationResults validationResults)
        {
            _header = header;
            _validationResults = validationResults;
        }

        private CommonHeader CommonHeader
        {
            get { return _header.CommonHeader; }
        }

        public bool IsValid()
        {
            if (!CommonHeader.dwMagic.ToStringAsDefault().Equals("!BDN"))
            {
                return false;
            }

            if (!IswMagicClientValid())
            {
                return false;
            }

            if (!IswVerValid())
            {
                return false;
            }

            if (!IswVerClientValid())
            {
                return false;
            }

            // [MS-PST] §2.2.2.6: bPlatformCreate and bPlatformAccess are reserved
            // fields that SHOULD be 0x01 but implementations SHOULD NOT fail on
            // other values.  Demote non-standard values to warnings so that PST
            // files written by alternative implementations can still be opened.
            if (CommonHeader.bPlatformCreate != 0x01U)
            {
                _validationResults.AddWarning("PhysicalLayout", "CommonHeaderValidator",
                    $"bPlatformCreate is 0x{CommonHeader.bPlatformCreate:X2} (expected 0x01); " +
                    "ignored per [MS-PST] §2.2.2.6 — reserved field.");
            }

            if (CommonHeader.bPlatformAccess != 0x01U)
            {
                _validationResults.AddWarning("PhysicalLayout", "CommonHeaderValidator",
                    $"bPlatformAccess is 0x{CommonHeader.bPlatformAccess:X2} (expected 0x01); " +
                    "ignored per [MS-PST] §2.2.2.6 — reserved field.");
            }

            return true;
        }

        /// <summary>
        ///     Validates header CRC partial (and CRC full for Unicode PST files).
        /// </summary>
        /// <remarks>
        ///     Reference: [MS-PST] §2.2.2.7 HRPARTIAL and §2.2.2.7.1 HEADERFULLCRC.
        ///     The CRC partial covers the 471 bytes from offset 8 (i.e. everything
        ///     after dwMagic + dwCRCPartial).  The CRC full (Unicode only) covers
        ///     the 516 bytes from offset 8.
        /// </remarks>
        public void Validate()
        {
            int bufferSize = _header is UnicodeHeader ? UnicodeHeader.Size : AnsiHeader.size_of;
            var buffer = new byte[bufferSize];
            using (var stream = new MemoryStream(buffer, 0, buffer.Length, true))
            {
                _header.Write(new BinaryWriter(stream));
            }

            uint computedPartial = Crc32.Compute(buffer, 8, CommonHeader.CrcPartialLength);

            if (computedPartial != CommonHeader.dwCRCPartial)
            {
                _validationResults.AddError("PhysicalLayout", "CommonHeaderValidator",
                    string.Format(
                        "Header CRC partial mismatch: read {0}, computed {1}.",
                        CommonHeader.dwCRCPartial.ToString("X8"),
                        computedPartial.ToString("X8")));
            }

            var unicodeHeader = _header as UnicodeHeader;
            if (unicodeHeader != null)
            {
                uint computedFull = Crc32.Compute(buffer, 8, CommonHeader.CrcFullLength);

                if (computedFull != unicodeHeader.dwCRCFull)
                {
                    _validationResults.AddError("PhysicalLayout", "CommonHeaderValidator",
                        string.Format(
                            "Header CRC full mismatch: read {0}, computed {1}.",
                            unicodeHeader.dwCRCFull.ToString("X8"),
                            computedFull.ToString("X8")));
                }
            }
        }

        public ValidationResults Results
        {
            get { return _validationResults; }
        }

        private bool IswMagicClientValid()
        {
            byte[] wMagicClientBytes = BitConverter.GetBytes(CommonHeader.wMagicClient);
            if (wMagicClientBytes[0] != 0x53 || wMagicClientBytes[1] != 0x4D)
            {
                return false;
            }

            return true;
        }

        private bool IswVerValid()
        {
            if (CommonHeader.NdbVersion == Header.NdbVersion.Ansi || CommonHeader.NdbVersion == Header.NdbVersion.Unicode || CommonHeader.NdbVersion == Header.NdbVersion.Unicode4k)
            {
                return true;
            }

            return false;
        }

        private bool IswVerClientValid()
        {
            if (CommonHeader.wVerClient == 12 || CommonHeader.wVerClient == 19)
            {
                return true;
            }

            return false;
        }
    }
}