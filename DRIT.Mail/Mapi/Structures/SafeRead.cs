namespace DRIT.Mail.Mapi.Structures
{
    using System.IO;

    /// <summary>
    ///     Reads that take a length or a count from the data that is read. Such a number comes from a file or a message and
    ///     cannot be trusted: a length of two gigabytes must not allocate two gigabytes, and data that is shorter than it says
    ///     must end in one documented exception.
    /// </summary>
    internal static class SafeRead
    {
        /// <summary>
        ///     Reads exactly <paramref name="count" /> bytes.
        /// </summary>
        /// <exception cref="InvalidDataException">The count is negative.</exception>
        /// <exception cref="EndOfStreamException">The stream has fewer bytes than the count.</exception>
        public static byte[] Bytes(BinaryReader reader, long count)
        {
            if (count < 0)
            {
                throw new InvalidDataException("A length in the data is negative.");
            }

            EnsureAvailable(reader, count);
            return reader.ReadBytes((int)count);
        }

        /// <summary>
        ///     Checks that the stream has at least <paramref name="count" /> more bytes.
        /// </summary>
        /// <exception cref="EndOfStreamException">The stream has fewer bytes than the count.</exception>
        public static void EnsureAvailable(BinaryReader reader, long count)
        {
            if (count > reader.BaseStream.Length - reader.BaseStream.Position)
            {
                throw new EndOfStreamException("The data is shorter than the length or the count that it states.");
            }
        }

        /// <summary>
        ///     Checks that <paramref name="count" /> items of <paramref name="itemSize" /> bytes can still be read.
        /// </summary>
        public static void EnsureItems(BinaryReader reader, long count, int itemSize)
        {
            EnsureAvailable(reader, count * itemSize);
        }
    }
}
