namespace DRIT.Mail.Mapi.Structures.OXOMSG
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.InteropServices.ComTypes;
    using DRIT.Mail.Pst.Shared.Bytes;
    using DRIT.Mail.Pst.Shared.Date;

    /// <summary>
    ///     
    /// </summary>
    /// <remarks>
    ///     2.2.1.3 PidTagConversationIndex Property
    /// </remarks>
    internal class PidTagConversationIndex
    {
        /// <summary>
        ///     Set to 0x01.
        /// </summary>
        public byte Reserved;

        

        /// <summary>
        /// Represents the PidTagConversationIndex class.
        /// </summary>
        internal class ResponseLevel
        {
            /// <summary>
            /// The ResponseLevel method.
            /// </summary>
            public bool DC;

            /// <summary>
            /// The ResponseLevel method.
            /// </summary>
            public FILETIME TimeDiff;

            /// <summary>
            /// The ResponseLevel method.
            /// </summary>
            public byte Random;

            /// <summary>
            /// The ResponseLevel method.
            /// </summary>
            /// <param name="reader">Specifies the reader value.</param>
            public void Read(BinaryReader reader)
            {
                var value = reader.ReadInt32();
                this.DC = BitManipulation.GetBit(value, 0);
                if (this.DC)
                {
                    this.TimeDiff.dwHighDateTime = BitManipulation.GetBits(value, 1, 22);
                    this.TimeDiff.dwLowDateTime = BitManipulation.GetBits(value, 23, 9);
                }
                else
                {
                    this.TimeDiff.dwHighDateTime = BitManipulation.GetBits(value, 1, 17);
                    this.TimeDiff.dwLowDateTime = BitManipulation.GetBits(value, 28, 14);
                }
                this.Random = reader.ReadByte();
            }
        }
        /// <summary>
        ///     The current time in UTC expressed as a PtypTime type ([MS-OXCDATA] section 2.11.1) is obtained, where only the 24 low bits of the high part and the 16 high bits of the low part of the FILETIME ([MS-DTYP]) are included in Current FILETIME high part and Current FILETIME low part, as shown in the following table.
        /// </summary>
        public FILETIME? currentFILETIME;

        /// <summary>
        /// Gets the current date time.
        /// </summary>
        public DateTime? GetCurrentDateTime()
        {
            if (!this.currentFILETIME.HasValue)
            {
                return null;
            }
            return DateTimeConvert.FromFILETIME(this.currentFILETIME.Value);
        }

        /// <summary>
        /// Gets the response level date time.
        /// </summary>
        /// <param name="index">The index within the data.</param>
        public DateTime GetResponseLevelDateTime(int index)
        {
            var responseLevel = this.ResponseLevels[index];
            var resultDwHighDateTime = this.currentFILETIME.Value.dwHighDateTime + responseLevel.TimeDiff.dwHighDateTime;
            var resultDwLowDateTime = this.currentFILETIME.Value.dwLowDateTime + responseLevel.TimeDiff.dwLowDateTime;
            var resultFileTime = new FILETIME()
                                     {
                                         dwHighDateTime = resultDwHighDateTime,
                                         dwLowDateTime = resultDwLowDateTime
                                     };
            return DateTimeConvert.FromFILETIME(resultFileTime);
        }
        /// <summary>
        ///     A PtypGuid type ([MS-OXCDATA] section 2.11.1) that is generated for each new conversation thread. The Data1, Data2, and Data3 fields are stored in big-endian format in the packet.
        /// </summary>
        public Guid GUID;


        /// <summary>
        /// Stores the response levels value used by this type.
        /// </summary>
        public List<ResponseLevel> ResponseLevels = new List<ResponseLevel>();

        

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void Read(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                this.Read(stream);
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public void Read(Stream stream)
        {
            this.Read(new BinaryReader(stream));
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            var firstLine = reader.ReadInt32();
            this.Reserved = Convert.ToByte(BitManipulation.GetBits(firstLine, 0, 8));
            this.currentFILETIME = new FILETIME() { dwHighDateTime = BitManipulation.GetBits(firstLine, 8, 24), dwLowDateTime = reader.ReadUInt16() };
            //this.currentFILETIME.Value.dwHighDateTime = BitManipulation.GetBits(firstLine,8, 24);
            //this.currentFILETIME.Value.dwLowDateTime = reader.ReadUInt16();
            this.GUID = new Guid(reader.ReadBytes(16));
            
            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                var responseLevel = new ResponseLevel();
                responseLevel.Read(reader);
                this.ResponseLevels.Add(responseLevel);
            }
        }

        //internal static DateTime ToDateTime(FileTime fileTime)
        //{
        //    //long highBits = fileTime.dwHighDateTime;
        //    //highBits = highBits << 32;

        //    //return DateTime.FromFileTimeUtc(highBits + (long)(uint)fileTime.dwLowDateTime);

        //    return DateTime.FromFileTime(fileTime);
        //}
    }
}
