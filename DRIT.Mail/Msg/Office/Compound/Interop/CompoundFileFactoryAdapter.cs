using System;
using System.IO;
using DRIT.Mail.Msg.Office.Compound.Read;

namespace DRIT.Mail.Msg.Office.Compound.Interop
{
    /// <summary>
    /// Factory that creates/loads compound files using the Compound engine.
    /// </summary>
    internal sealed class CompoundFileFactoryAdapter : ICompoundFileFactory
    {
        internal CompoundFileFactoryAdapter()
        {
        }

        public ICompoundFile Create(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            var model = new Write.CompoundFileBuilder().Build();
            var writer = new Write.CompoundFileWriter();
            writer.Write(model, stream);
            stream.Position = 0;
            var reader = new CompoundFileReader(stream);
            var readModel = reader.Read();
            return new CompoundFileAdapter(readModel, stream, writable: true, ownsStream: false);
        }

        public ICompoundFile Create(string fileName)
        {
            if (fileName == null)
                throw new ArgumentNullException(nameof(fileName));

            var stream = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite);
            var model = new Write.CompoundFileBuilder().Build();
            var writer = new Write.CompoundFileWriter();
            writer.Write(model, stream);
            stream.Position = 0;
            var reader = new CompoundFileReader(stream);
            var readModel = reader.Read();
            return new CompoundFileAdapter(readModel, stream, writable: true, ownsStream: true);
        }

        public ICompoundFile Load(string fileName)
        {
            if (fileName == null)
                throw new ArgumentNullException(nameof(fileName));

            // The file is read and closed: it can be read-only, and it is not locked while the message is used. Saving writes
            // the file again.
            var memory = new MemoryStream();
            using (var file = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                file.CopyTo(memory);
            }

            memory.Position = 0;
            var reader = new CompoundFileReader(memory);
            var model = reader.Read();
            return new CompoundFileAdapter(model, memory, writable: true, ownsStream: true, savePath: fileName);
        }

        public ICompoundFile Load(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            var reader = new CompoundFileReader(stream);
            var model = reader.Read();
            return new CompoundFileAdapter(model, stream, writable: true, ownsStream: false);
        }
    }
}