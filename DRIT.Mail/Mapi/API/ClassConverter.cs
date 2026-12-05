namespace DRIT.Mail.Mapi.API
{
    using System.Linq;

    /// <summary>
    /// Provides class converter functionality.
    /// </summary>
    public class ClassConverter
    {
        /// <summary>
        /// Stores the appointment container class value used by this type.
        /// </summary>
        public const string AppointmentContainerClass = "IPF.Appointment";

        /// <summary>
        /// Stores the contact container class value used by this type.
        /// </summary>
        public const string ContactContainerClass = "IPF.Contact";

        /// <summary>
        /// Stores the contact recipient cache class value used by this type.
        /// </summary>
        public const string ContactRecipientCacheClass = "IPF.Contact.RecipientCache";

        /// <summary>
        /// Stores the note container class value used by this type.
        /// </summary>
        public const string NoteContainerClass = "IPF.Note";

        /// <summary>
        /// Stores the journal container class value used by this type.
        /// </summary>
        public const string JournalContainerClass = "IPF.Journal";

        /// <summary>
        /// Stores the sticky note container class value used by this type.
        /// </summary>
        public const string StickyNoteContainerClass = "IPF.StickyNote";

        /// <summary>
        /// Stores the task container class value used by this type.
        /// </summary>
        public const string TaskContainerClass = "IPF.Task";

        /// <summary>
        /// Stores the appointment class value used by this type.
        /// </summary>
        public const string AppointmentClass = "IPM.Appointment";

        /// <summary>
        /// Stores the contact class value used by this type.
        /// </summary>
        public const string ContactClass = "IPM.Contact";

        /// <summary>
        /// Stores the note class value used by this type.
        /// </summary>
        public const string NoteClass = "IPM.Note";

        /// <summary>
        /// Stores the journal class value used by this type.
        /// </summary>
        public const string JournalClass = "IPM.Journal";

        /// <summary>
        /// Stores the sticky note class value used by this type.
        /// </summary>
        public const string StickyNoteClass = "IPM.StickyNote";

        /// <summary>
        /// Stores the task class value used by this type.
        /// </summary>
        public const string TaskClass = "IPM.Task";

        /// <summary>The message class of a document.</summary>
        public const string DocumentClass = "IPM.Document";

        /// <summary>The message class of a post.</summary>
        public const string PostClass = "IPM.Post";

        /// <summary>The message class of a meeting request.</summary>
        public const string MeetingRequestClass = "IPM.Schedule.Meeting.Request";

        /// <summary>The message class of a meeting cancellation.</summary>
        public const string MeetingCancellationClass = "IPM.Schedule.Meeting.Canceled";

        /// <summary>The message class of a negative response to a meeting request.</summary>
        public const string MeetingResponseNegativeClass = "IPM.Schedule.Meeting.Resp.Neg";

        /// <summary>The message class of a positive response to a meeting request.</summary>
        public const string MeetingResponsePositiveClass = "IPM.Schedule.Meeting.Resp.Pos";

        /// <summary>The message class of a tentative response to a meeting request.</summary>
        public const string MeetingResponseTentativeClass = "IPM.Schedule.Meeting.Resp.Tent";

        /// <summary>The message class of a report (a non-delivery report is the one that is written).</summary>
        public const string ReportClass = "REPORT.IPM.Note.NDR";

        /// <summary>The message class of a task request.</summary>
        public const string TaskRequestClass = "IPM.TaskRequest";

        /// <summary>The message class of an update of a task request.</summary>
        public const string TaskRequestUpdateClass = "IPM.TaskRequest.Update";

        /// <summary>The message class of the acceptance of a task request.</summary>
        public const string TaskRequestAcceptClass = "IPM.TaskRequest.Accept";

        /// <summary>The message class of the refusal of a task request.</summary>
        public const string TaskRequestDeclineClass = "IPM.TaskRequest.Decline";

        // The classes in both directions. A message class is hierarchical (IPM.Note.SMIME is a note), so the class of a
        // message is the one with the longest name that the message class is or begins with, up to a dot.
        private static readonly System.Collections.Generic.Dictionary<Class, string> _messageClassNames =
            new System.Collections.Generic.Dictionary<Class, string>
            {
                { Class.Appointment, AppointmentClass },
                { Class.Contact, ContactClass },
                { Class.Mail, NoteClass },
                { Class.Journal, JournalClass },
                { Class.Task, TaskClass },
                { Class.Note, StickyNoteClass },
                { Class.Document, DocumentClass },
                { Class.Post, PostClass },
                { Class.MeetingRequest, MeetingRequestClass },
                { Class.MeetingCancellation, MeetingCancellationClass },
                { Class.MeetingResponseNegative, MeetingResponseNegativeClass },
                { Class.MeetingResponsePositive, MeetingResponsePositiveClass },
                { Class.MeetingResponseTentative, MeetingResponseTentativeClass },
                { Class.Report, ReportClass },
                { Class.TaskRequest, TaskRequestClass },
                { Class.TaskRequestUpdate, TaskRequestUpdateClass },
                { Class.TaskRequestAccept, TaskRequestAcceptClass },
                { Class.TaskRequestDecline, TaskRequestDeclineClass }
            };

        private static readonly System.Collections.Generic.Dictionary<Class, string> _containerClassNames =
            new System.Collections.Generic.Dictionary<Class, string>
            {
                { Class.Appointment, AppointmentContainerClass },
                { Class.Contact, ContactContainerClass },
                { Class.Mail, NoteContainerClass },
                { Class.Journal, JournalContainerClass },
                { Class.Task, TaskContainerClass },
                { Class.Note, StickyNoteContainerClass },
                { Class.ContactRecipientCache, ContactRecipientCacheClass }
            };

        // Names that are read as a class but not written (Outlook writes IPM.Activity for a journal entry, and many kinds
        // of report begin with REPORT).
        private static readonly System.Collections.Generic.KeyValuePair<string, Class>[] _messageClassAliases =
            {
                new System.Collections.Generic.KeyValuePair<string, Class>("IPM.Activity", Class.Journal),
                new System.Collections.Generic.KeyValuePair<string, Class>("REPORT", Class.Report)
            };

        private static Class? Find(
            string name,
            System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string, Class>> candidates)
        {
            Class? best = null;
            int bestLength = -1;
            foreach (var candidate in candidates)
            {
                var key = candidate.Key;
                bool matches = name.Length == key.Length
                    ? string.Equals(name, key, System.StringComparison.OrdinalIgnoreCase)
                    : name.Length > key.Length && name[key.Length] == '.' && name.StartsWith(key, System.StringComparison.OrdinalIgnoreCase);
                if (matches && key.Length > bestLength)
                {
                    best = candidate.Value;
                    bestLength = key.Length;
                }
            }

            return best;
        }

        /// <summary>
        /// Converts the from container class.
        /// </summary>
        /// <param name="containerClass">The container class used by the operation.</param>
        public static Class? ConvertFromContainerClass(string containerClass)
        {
            if (string.IsNullOrEmpty(containerClass))
            {
                return null;
            }

            return Find(containerClass, _containerClassNames.Select(x => new System.Collections.Generic.KeyValuePair<string, Class>(x.Value, x.Key)));
        }

        /// <summary>
        /// Converts the from class.
        /// </summary>
        /// <param name="class">Specifies the class value.</param>
        public static Class? ConvertFromClass(string @class)
        {
            if (string.IsNullOrEmpty(@class))
            {
                return null;
            }

            var candidates = _messageClassNames.Select(x => new System.Collections.Generic.KeyValuePair<string, Class>(x.Value, x.Key))
                .Concat(_messageClassAliases);
            return Find(@class, candidates);
        }

        /// <summary>
        /// Converts the to class.
        /// </summary>
        /// <param name="class">Specifies the class value.</param>
        /// <exception cref="System.ArgumentException">The class is not the class of a message (it is one of folders only).</exception>
        public static string ConvertToClass(Class? @class)
        {
            if (!@class.HasValue)
            {
                return null;
            }

            string name;
            if (!_messageClassNames.TryGetValue(@class.Value, out name))
            {
                throw new System.ArgumentException("The class " + @class.Value + " is not the class of a message.", nameof(@class));
            }

            return name;
        }

        /// <summary>
        /// Converts the to container class.
        /// </summary>
        /// <param name="class">Specifies the class value.</param>
        /// <exception cref="System.ArgumentException">The class is not the class of a folder (it is one of messages only).</exception>
        public static string ConvertToContainerClass(Class? @class)
        {
            if (!@class.HasValue)
            {
                return null;
            }

            string name;
            if (!_containerClassNames.TryGetValue(@class.Value, out name))
            {
                throw new System.ArgumentException("The class " + @class.Value + " is not the class of a folder.", nameof(@class));
            }

            return name;
        }
    }
}
