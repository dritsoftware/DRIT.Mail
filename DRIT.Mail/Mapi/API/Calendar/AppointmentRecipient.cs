namespace DRIT.Mail.Mapi.API.Calendar
{
    using DRIT.Mail.Mapi;

    /// <summary>
    /// Represents the AppointmentRecipient class.
    /// </summary>
    public class AppointmentRecipient : Recipient
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppointmentRecipient"/> class.
        /// </summary>
        public AppointmentRecipient(MapiRecipient mapiRecipient):base(mapiRecipient)
        {
            
        }
    }
}
