namespace DRIT.Mail.Mapi.API
{
    /// <summary>
    ///     Represents follow-up options for a <see cref="MapiMessage"/>, including
    ///     voting buttons.
    /// </summary>
    public class FollowUpOptions
    {
        /// <summary>
        ///     Gets or sets the voting buttons as a semicolon-separated string.
        ///     Each segment between semicolons represents one voting button label.
        /// </summary>
        public string VotingButtons { get; set; }
    }
}