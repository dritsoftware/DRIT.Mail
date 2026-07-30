namespace DRIT.Mail.Mapi.API
{
    using DRIT.Mail.Pst.Shared.Collections;

    /// <summary>
    /// Represents the ClassConverter class.
    /// </summary>
    public class ClassConverter
    {
        /// <summary>
        /// The AppointmentContainerClass method.
        /// </summary>
        public const string AppointmentContainerClass = "IPF.Appointment";

        /// <summary>
        /// The ContactContainerClass method.
        /// </summary>
        public const string ContactContainerClass = "IPF.Contact";

        /// <summary>
        /// The ContactRecipientCacheClass method.
        /// </summary>
        public const string ContactRecipientCacheClass = "IPF.Contact.RecipientCache";

        /// <summary>
        /// The NoteContainerClass method.
        /// </summary>
        public const string NoteContainerClass = "IPF.Note";

        /// <summary>
        /// The JournalContainerClass method.
        /// </summary>
        public const string JournalContainerClass = "IPF.Journal";

        /// <summary>
        /// The StickyNoteContainerClass method.
        /// </summary>
        public const string StickyNoteContainerClass = "IPF.StickyNote";

        /// <summary>
        /// The TaskContainerClass method.
        /// </summary>
        public const string TaskContainerClass = "IPF.Task";

        /// <summary>
        /// The AppointmentClass method.
        /// </summary>
        public const string AppointmentClass = "IPM.Appointment";

        /// <summary>
        /// The ContactClass method.
        /// </summary>
        public const string ContactClass = "IPM.Contact";

        /// <summary>
        /// The NoteClass method.
        /// </summary>
        public const string NoteClass = "IPM.Note";

        /// <summary>
        /// The JournalClass method.
        /// </summary>
        public const string JournalClass = "IPM.Journal";

        /// <summary>
        /// The StickyNoteClass method.
        /// </summary>
        public const string StickyNoteClass = "IPM.StickyNote";

        /// <summary>
        /// The TaskClass method.
        /// </summary>
        public const string TaskClass = "IPM.Task";

        private static Map<string, Class> _containerClassMap;

        private static Map<string, Class> _classMap;

        static ClassConverter()
        {
            _containerClassMap = new Map<string, Class>();
            _containerClassMap.Add(AppointmentContainerClass, Class.Appointment);
            _containerClassMap.Add(ContactContainerClass, Class.Contact);
            _containerClassMap.Add(NoteContainerClass, Class.Mail);
            _containerClassMap.Add(JournalContainerClass, Class.Journal);
            _containerClassMap.Add(TaskContainerClass, Class.Task);
            _containerClassMap.Add(ContactRecipientCacheClass, Class.ContactRecipientCache);

            _classMap = new Map<string, Class>();
            _classMap.Add(AppointmentClass, Class.Appointment);
            _classMap.Add(ContactClass, Class.Contact);
            _classMap.Add(NoteClass, Class.Mail);
            _classMap.Add(JournalClass, Class.Journal);
            _classMap.Add(TaskClass, Class.Task);
        }

        /// <summary>
        /// The ConvertFromContainerClass method.
        /// </summary>
        public static Class? ConvertFromContainerClass(string containerClass)
        {
            if (string.IsNullOrEmpty(containerClass))
            {
                return null;
            }
            if (!_containerClassMap.Forward.ContainsKey(containerClass))
            {
                return null;
            }
            return _containerClassMap.Forward[containerClass];
        }

        /// <summary>
        /// The ConvertFromClass method.
        /// </summary>
        public static Class? ConvertFromClass(string @class)
        {
            if (string.IsNullOrEmpty(@class))
            {
                return null;
            }
            if (!_classMap.Forward.ContainsKey(@class))
            {
                return null;
            }
            return _classMap.Forward[@class];
        }

        /// <summary>
        /// The ConvertToClass method.
        /// </summary>
        public static string ConvertToClass(Class? @class)
        {
            if (!@class.HasValue)
            {
                return null;
            }
            return _classMap.Reverse[@class.Value];
        }

        /// <summary>
        /// The ConvertToContainerClass method.
        /// </summary>
        public static string ConvertToContainerClass(Class? @class)
        {
            if (!@class.HasValue)
            {
                return null;
            }
            return _containerClassMap.Reverse[@class.Value];
        }
    }
}
