using System;
using System.IO;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Reads and parses a compound file from a stream into a <see cref="CompoundFileModel"/>.
    /// </summary>
    internal sealed class CompoundFileReader
    {
        private readonly Stream _stream;

        internal CompoundFileReader(Stream stream)
        {
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
        }

        /// <summary>
        /// Parses the compound file and returns the in-memory model.
        /// </summary>
        internal CompoundFileModel Read()
        {
            var headerParser = new HeaderParser(_stream);
            HeaderModel header = headerParser.Parse();

            // B03 - Load FAT
            var fatReader = new FatReader(_stream, header);
            int[] fat = fatReader.ReadFat();

            // B04 - Resolve DIFAT
            var difatResolver = new DifatResolver(_stream, header);
            System.Collections.Generic.List<int> difat = difatResolver.ResolveDifat();

            // B05 - Load directory entries
            var dirReader = new DirectoryEntryReader(_stream, header, fat);
            System.Collections.Generic.List<DirectoryEntryModel> directoryEntries = dirReader.ReadDirectoryEntries();

            if (directoryEntries.Count == 0)
                throw new CompoundException(
                    CompoundErrorCode.InvalidDirectoryEntry,
                    "The directory of the file has no entries, not even the root entry.");

            // B06 - Load MiniFAT
            var miniFatReader = new MiniFatReader(_stream, header, fat);
            int[]? miniFat = miniFatReader.ReadMiniFat();

            // B06 - Load mini stream
            var miniStreamReader = new MiniStreamReader(_stream, header, fat, miniFat, directoryEntries);
            byte[]? miniStream = miniStreamReader.ReadMiniStream();

            return new CompoundFileModel(
                header: header,
                fat: fat,
                difat: difat,
                directoryEntries: directoryEntries,
                miniFat: miniFat,
                miniStream: miniStream);
        }
    }
}