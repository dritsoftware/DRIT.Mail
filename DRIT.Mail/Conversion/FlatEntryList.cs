namespace DRIT.Mail.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    /// <summary>
    ///     The list of one-off addresses that PidTagReplyRecipientEntries holds (MS-OXCDATA 2.2.1.2 FlatEntryList, 2.2.5.1
    ///     One-Off EntryID): the Reply-To addresses of a message.
    /// </summary>
    internal static class FlatEntryList
    {
        // MS-OXCDATA 2.2.5.1: the provider UID of a one-off entry id {A41F2B81-A3BE-1910-9D6E-00DD010F5402}
        private static readonly byte[] OneOffProviderUid =
        {
            0x81, 0x2B, 0x1F, 0xA4, 0xBE, 0xA3, 0x10, 0x19, 0x9D, 0x6E, 0x00, 0xDD, 0x01, 0x0F, 0x54, 0x02,
        };

        private const ushort UnicodeFlag = 0x8000;

        /// <summary>Builds the list for the given (display name, SMTP address) pairs.</summary>
        internal static byte[] Build(IReadOnlyList<KeyValuePair<string, string>> entries)
        {
            using (var body = new MemoryStream())
            using (var writer = new BinaryWriter(body))
            {
                foreach (var entry in entries)
                {
                    byte[] id = OneOff(entry.Key, entry.Value);
                    writer.Write(id.Length);
                    writer.Write(id);
                    for (int i = id.Length; i % 4 != 0; i++)
                    {
                        writer.Write((byte)0);
                    }
                }

                writer.Flush();
                using (var result = new MemoryStream())
                using (var resultWriter = new BinaryWriter(result))
                {
                    resultWriter.Write(entries.Count);
                    resultWriter.Write((int)body.Length);
                    resultWriter.Write(body.ToArray());
                    resultWriter.Flush();
                    return result.ToArray();
                }
            }
        }

        /// <summary>
        ///     Reads the SMTP addresses of a list; entries of another kind (an address book entry) are skipped, and a list that
        ///     is damaged gives what could be read.
        /// </summary>
        internal static List<KeyValuePair<string, string>> Parse(byte[] data)
        {
            var result = new List<KeyValuePair<string, string>>();
            if (data == null || data.Length < 8)
            {
                return result;
            }

            int count = BitConverter.ToInt32(data, 0);
            int position = 8;
            for (int i = 0; i < count && position + 4 <= data.Length; i++)
            {
                int length = BitConverter.ToInt32(data, position);
                position += 4;
                if (length < 0 || position + length > data.Length)
                {
                    break;
                }

                KeyValuePair<string, string>? entry = ParseOneOff(data, position, length);
                if (entry.HasValue)
                {
                    result.Add(entry.Value);
                }

                position += (length + 3) & ~3;
            }

            return result;
        }

        private static byte[] OneOff(string displayName, string address)
        {
            using (var ms = new MemoryStream())
            using (var writer = new BinaryWriter(ms))
            {
                writer.Write(0);                  // flags
                writer.Write(OneOffProviderUid);
                writer.Write((ushort)0);          // version
                writer.Write(UnicodeFlag);        // the strings are UTF-16
                foreach (string text in new[] { displayName ?? string.Empty, "SMTP", address ?? string.Empty })
                {
                    writer.Write(Encoding.Unicode.GetBytes(text));
                    writer.Write((ushort)0);
                }

                writer.Flush();
                return ms.ToArray();
            }
        }

        private static KeyValuePair<string, string>? ParseOneOff(byte[] data, int start, int length)
        {
            if (length < 24)
            {
                return null;
            }

            for (int i = 0; i < OneOffProviderUid.Length; i++)
            {
                if (data[start + 4 + i] != OneOffProviderUid[i])
                {
                    return null;
                }
            }

            ushort flags = BitConverter.ToUInt16(data, start + 22);
            bool unicode = (flags & UnicodeFlag) != 0;
            var strings = new List<string>();
            int position = start + 24;
            int end = start + length;
            while (position < end && strings.Count < 3)
            {
                int stop = position;
                if (unicode)
                {
                    while (stop + 1 < end && !(data[stop] == 0 && data[stop + 1] == 0))
                    {
                        stop += 2;
                    }

                    strings.Add(Encoding.Unicode.GetString(data, position, stop - position));
                    position = stop + 2;
                }
                else
                {
                    while (stop < end && data[stop] != 0)
                    {
                        stop++;
                    }

                    strings.Add(Encoding.GetEncoding(1252).GetString(data, position, stop - position));
                    position = stop + 1;
                }
            }

            if (strings.Count < 3 || !string.Equals(strings[1], "SMTP", StringComparison.OrdinalIgnoreCase) || strings[2].Length == 0)
            {
                return null;
            }

            return new KeyValuePair<string, string>(strings[0], strings[2]);
        }
    }
}
