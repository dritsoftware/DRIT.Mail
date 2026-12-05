namespace DRIT.Mail.Mapi.API.Calendar
{
    using DRIT.Mail.Mapi;

    /// <summary>
    /// Provides appointment recipient functionality.
    /// </summary>
    public class AppointmentRecipient : Recipient
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppointmentRecipient"/> class.
        /// </summary>
        /// <param name="mapiRecipient">The mapi recipient used by the operation.</param>
        public AppointmentRecipient(MapiRecipient mapiRecipient):base(mapiRecipient)
        {
            
        }
    }
}
