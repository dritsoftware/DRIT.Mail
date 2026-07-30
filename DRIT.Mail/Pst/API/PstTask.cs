using System;
using DRIT.Mail.Mapi;

namespace DRIT.Mail.Pst.API
{
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.MessagingLayer;

    /// <summary>
    ///     Represents a PST file-specific task.
    ///     Extends <see cref="Task"/> with PST-level property context persistence.
    /// </summary>
    public class PstTask : Task
    {
        private PstMapiTask pstMapiTask;

        /// <summary>
        ///     Initialises a new instance of <see cref="PstTask"/> backed by the given MAPI task node.
        /// </summary>
        /// <param name="pstMapiTask">The underlying PST MAPI task node.</param>
        public PstTask(PstMapiTask pstMapiTask)
            : base(pstMapiTask)
        {
            this.pstMapiTask = pstMapiTask;
        }

        /// <summary>
        ///     Creates a new <see cref="PstTask"/> with default property values applied.
        /// </summary>
        /// <param name="mapiTask">The underlying PST MAPI task node.</param>
        /// <returns>A new <see cref="PstTask"/> instance with default values set.</returns>
        public static PstTask CreateNew(PstMapiTask mapiTask)
        {
            var task = new PstTask(mapiTask);
            task.SetDefaultValues();
            return task;
        }

        internal PstMapiTask PstMapiTask
        {
            get
            {
                return this.pstMapiTask;
            }
        }

        /// <summary>
        ///     Persists all property changes to the underlying PST property context.
        /// </summary>
        public override void Save()
        {
            base.Save();

            this.PstMapiTask.PropertyContextMapiPropertyReaderWriter.PropertyContext.Write();
        }
    }
}
