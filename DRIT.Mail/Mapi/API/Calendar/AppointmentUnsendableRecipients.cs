namespace DRIT.Mail.Mapi.API.Calendar
{
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Structures.OXCDATA;

    /// <summary>
    ///     Represents a class to handle the structure in the AppointmentUnsendableRecipients property.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOCAL 2.2.1.25 PidLidAppointmentUnsendableRecipients Property
    /// </remarks>
    public class AppointmentUnsendableRecipients
    {
        private MapiAppointment _mapiAppointment;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppointmentUnsendableRecipients"/> class.
        /// </summary>
        /// <param name="mapiAppointment">The mapi appointment used by the operation.</param>
        public AppointmentUnsendableRecipients(MapiAppointment mapiAppointment)
        {
            _mapiAppointment = mapiAppointment;
            RecipientRows = new List<RecipientRow>();

            if (Value != null)
            {
                Read();
            }
        }

        /// <summary>
        ///     Gets or sets the value of the AppointmentUnsendableRecipients property.
        /// </summary>
        public byte[] Value
        {
            get
            {
                return _mapiAppointment.AppointmentUnsendableRecipients;
            }

            set
            {
                _mapiAppointment.AppointmentUnsendableRecipients = value;
            }
        }

        /// <summary>
        ///    Gets or sets the number of structures in the RecipientRow field.
        /// </summary>
        public int RowCount { get; set; }

        /// <summary>
        ///     Gets a list of unsendable attendees.
        /// </summary>
        internal List<RecipientRow> RecipientRows { get; private set; }

        /// <summary>
        ///     Reads the values from the underlying property value.
        /// </summary>
        public void Read()
        {
            using (var stream = new MemoryStream(Value))
            {
                var reader = new BinaryReader(stream);
                RowCount = reader.ReadInt32();
                for (int i = 0; i < RowCount; i++)
                {
                    var recipientRow = new RecipientRow();
                    recipientRow.Read(reader);
                    RecipientRows.Add(recipientRow);
                }
            }
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        public void Write()
        {
            RowCount = RecipientRows.Count;
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                writer.Write(RowCount);
                foreach (var recipientRow in RecipientRows)
                {
                    recipientRow.Write(writer);
                }
                Value = stream.ToArray();
            }
        }
    }
}
