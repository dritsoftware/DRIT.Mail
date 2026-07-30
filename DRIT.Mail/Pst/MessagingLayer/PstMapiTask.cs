namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    /// <summary>
///     Represents a PST-backed MAPI task.
/// </summary>
public class PstMapiTask : MapiTask
    {
        private PropertyContextMapiPropertyReaderWriter propertyContextMapiPropertyReaderWriter;

        internal PstMapiTask(PropertyContextMapiPropertyReaderWriter propertyContextMapiPropertyReaderWriter)
            : base(propertyContextMapiPropertyReaderWriter)
        {
            this.propertyContextMapiPropertyReaderWriter = propertyContextMapiPropertyReaderWriter;
        }

        internal PropertyContextMapiPropertyReaderWriter PropertyContextMapiPropertyReaderWriter
        {
            get
            {
                return this.propertyContextMapiPropertyReaderWriter;
            }
        }

        internal static PstMapiTask Get(AbstractPstFile file, Node node)
        {
            var task = new PstMapiTask(new PropertyContextMapiPropertyReaderWriter(file, node));
            return task;
        }

        /// <summary>
        ///     Writes the task's property context to the PST.
        /// </summary>
        public void Write()
        {
            this.propertyContextMapiPropertyReaderWriter.PropertyContext.Write();
        }
    }
}
