using System;
using System.Linq;

namespace DRIT.Mail.Pst.Folders
{
    using System.Collections.Generic;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Mapi.NamePropertyLookup;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Linq;

    internal class FolderContentsTable : TableContextReaderWriter
    {
        public FolderContentsTable(AbstractPstFile file, Node node)
            : base(file, node)
        {

        }

        internal FolderContentsTable(HeapOnNodeReaderWriter heapOnNode)
            : base(heapOnNode)
        {
        }

        public static FolderContentsTable Create(AbstractPstFile file, Node node, Class? contentClass)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new FolderContentsTable(heapOnNode);
            table._file = file;
            FolderContentsTable.Create(table, file.NamePropertyLookupMap, contentClass);
            return table;
        }

        public static FolderContentsTable CreateTemplate(AbstractPstFile file, Node node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new FolderContentsTable(heapOnNode);
            table._file = file;
            FolderContentsTable.Create(table, file.NamePropertyLookupMap, null);
            return table;
        }

        public void ExtendColumnsForInbox()
        {
            var propertyDefinitions = new List<PropertyDefinition>();

            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchKey, PropertyType.PtypBinary));

            foreach (var propertyDefinition in propertyDefinitions)
            {
                if (propertyDefinition.PropertyLongID.HasValue)
                {
                    ushort propertyIdentifier = this.File.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(
                       propertyDefinition.PropertyLongID.Value,
                       propertyDefinition.PropertySetDefinition.Guid);

                    this.TableColumns.AddColumn(propertyIdentifier, propertyDefinition.DataType.PropertyType);
                }
                else if (!string.IsNullOrEmpty(propertyDefinition.PropertyName))
                {
                    ushort propertyIdentifier =
                        this.File.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyDefinition.PropertyName);
                    this.TableColumns.AddColumn(propertyIdentifier, propertyDefinition.DataType.PropertyType);
                }
                else
                {
                    this.TableColumns.AddColumn(propertyDefinition.PropertyID.Value, propertyDefinition.DataType.PropertyType);
                }
            }
        }
        /// <summary>
        ///     Extends the columns of the contents table based on the container class of its items.
        /// </summary>
        /// <param name="containerClass"></param>
        public void ExtendColumnsForContainerClass(Class containerClass)
        {
            var propertySetDefinitions = new PropertySetDefinitions();
            var propertyDefinitions = new List<PropertyDefinition>();

            if (containerClass == Class.Mail)
            {

            }
            else if (containerClass == Class.Appointment)
            {

                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidAppointmentEndWhole, PropertyType.PtypTime));

                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidTimeZoneStruct, PropertyType.PtypBinary));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidLocation, PropertyType.PtypString));
                propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagCreationTime, PropertyType.PtypTime));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidAppointmentStateFlags, PropertyType.PtypInteger32));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidAppointmentRecur, PropertyType.PtypBinary));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidBusyStatus, PropertyType.PtypInteger32));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidClipStart, PropertyType.PtypTime));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidClipEnd, PropertyType.PtypTime));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidAppointmentTimeZoneDefinitionStartDisplay, PropertyType.PtypBinary));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidTimeZoneDescription, PropertyType.PtypString));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidAppointmentStartWhole, PropertyType.PtypTime));

                propertyDefinitions.Add(new PropertyDefinition() { PropertyName = "Keywords", DataType = PropertyTypeDefinitions.Get(PropertyType.PtypMultipleString) });

                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidAppointmentColor, PropertyType.PtypInteger32));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Common), Constants.PidLidReminderDelta, PropertyType.PtypInteger32));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidAppointmentAuxiliaryFlags, PropertyType.PtypInteger32));


                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidResponseStatus, PropertyType.PtypInteger32));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidMeetingWorkspaceUrl, PropertyType.PtypString));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidRecurring, PropertyType.PtypBoolean));

                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidAppointmentSubType, PropertyType.PtypBoolean));

                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Appointment), Constants.PidLidFInvited, PropertyType.PtypBoolean));
                propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagResponseRequested, PropertyType.PtypBoolean));

                propertyDefinitions.AddRange(GetTablePropertiesCalendar());
            }
            else if (containerClass == Class.Task)
            {
                propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchKey, PropertyType.PtypBinary));

                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskDueDate, PropertyType.PtypTime));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskOrdinal, PropertyType.PtypInteger32));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskDateCompleted, PropertyType.PtypTime));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskStatus, PropertyType.PtypInteger32));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskStartDate, PropertyType.PtypTime));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskState, PropertyType.PtypInteger32));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskComplete, PropertyType.PtypBoolean));
                propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskAccepted, PropertyType.PtypBoolean));
            }
            foreach (var propertyDefinition in propertyDefinitions)
            {
                if (propertyDefinition.PropertyLongID.HasValue)
                {
                    ushort propertyIdentifier = this.File.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(
                       propertyDefinition.PropertyLongID.Value,
                       propertyDefinition.PropertySetDefinition.Guid);

                    this.TableColumns.AddColumn(propertyIdentifier, propertyDefinition.DataType.PropertyType);
                }
                else if (!string.IsNullOrEmpty(propertyDefinition.PropertyName))
                {
                    ushort propertyIdentifier =
                        this.File.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyDefinition.PropertyName);
                    this.TableColumns.AddColumn(propertyIdentifier, propertyDefinition.DataType.PropertyType);
                }
                else
                {
                    this.TableColumns.AddColumn(propertyDefinition.PropertyID.Value, propertyDefinition.DataType.PropertyType);
                }
            }

        }

        public IEnumerable<FolderContentsTableContextRow> GetMessages()
        {
            foreach (TableRow row in this.Rows)
            {
                yield return new FolderContentsTableContextRow(this, row);
            }
        }

        public void DeleteRow(uint dwRowID)
        {
            // The rows after the deleted one move up, so the row index has to be built again.
            if (this.Rows.Exists(x => x.TCROWID.dwRowID == dwRowID))
            {
                this.DeleteRowById(dwRowID);
            }
        }
        internal static void Create(TableContextReaderWriter tableContext, AbstractNamePropertyLookupMap namePropertyLookupMap, Class? contentClass)
        {
            IEnumerable<PropertyDefinition> propertyDefinitions;

            if (!contentClass.HasValue)
            {
                propertyDefinitions = GetTableProperties().ToArray();
            }
            else
            {
                if (contentClass.Value == Class.Appointment)
                {
                    propertyDefinitions = GetTablePropertiesCalendar().ToArray();
                }
                else
                {
                    propertyDefinitions = GetTableProperties().ToArray();
                }
            }
            
            namePropertyLookupMap.EnsurePropertyDefinitions(propertyDefinitions);
            propertyDefinitions.ForEach(x => tableContext.TableColumns.AddColumn(x));
        }

        internal static void CreateTemplate(TableContextReaderWriter tableContext)
        {
            GetTemplateProperties().ForEach(x => tableContext.TableColumns.AddColumn(x));
        }

        public static IEnumerable<PropertyDefinition> GetTablePropertiesCalendar()
        {
            var propertySetDefinitions = new PropertySetDefinitions();
            var propertyDefinitions = new List<PropertyDefinition>();
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageStatus, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagImportance, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSentRepresentingName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSubject, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageDeliveryTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagClientSubmitTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageSize, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayTo, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayCc, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSensitivity, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagItemTemporaryFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagConversationTopic, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagConversationIndex, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagConversationId, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSecureSubmitFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagLastModificationTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplItemid, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplChangenum, PropertyType.PtypInteger64));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplVersionHistory, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplCopiedfromItemid, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplCopiedfromVersionhistory, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplFlags, PropertyType.PtypInteger32));

            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagIconIndex, PropertyType.PtypInteger32));
            propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Common), Constants.PidLidSideEffects, PropertyType.PtypInteger32));
            propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Common), 0x8578, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagContentCount, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagFollowupIcon, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagFlagStatus, PropertyType.PtypInteger32));
            propertyDefinitions.Add(new PropertyDefinition() { PropertyName = "Keywords", DataType = PropertyTypeDefinitions.Get(PropertyType.PtypMultipleString) });
            //propertyDefinitions.Add(new PropertyDefinition(new PropertySetDefinition() { Guid = new Guid("00062014-0000-0000-c000-000000000046") }, 0x8F05, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchKey, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagInternetMessageId, PropertyType.PtypString));
            propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Common), 0x85A8, PropertyType.PtypBinary));
            propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Common), Constants.PidLidReminderTime, PropertyType.PtypTime));
            propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskStartDate, PropertyType.PtypTime));
            propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskDueDate, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagToDoItemFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6E01, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(0x0EA2, PropertyType.PtypInteger32));
            //propertyDefinitions.Add(new PropertyDefinition() { PropertyName = "x-ms-exchange-organization-authdomain", DataType = PropertyTypeDefinitions.Get(PropertyType.PtypString) });
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplyTime, PropertyType.PtypTime));
            //propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Common), 0x8570, PropertyType.PtypInteger32));
            //propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Common), 0x85E0, PropertyType.PtypInteger32));
            propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskStatus, PropertyType.PtypInteger32));
            //propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagExpiryTime, PropertyType.PtypTime));
            //propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Common), Constants.PidLidCurrentVersion, PropertyType.PtypInteger32));
            //propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagPstBodyPrefix, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageToMe, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageCcMe, PropertyType.PtypBoolean));
            propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Common), Constants.PidLidSmartNoAttach, PropertyType.PtypBoolean));
            propertyDefinitions.Add(new PropertyDefinition(new PropertySetDefinition() { Guid = new Guid("00062014-0000-0000-c000-000000000046") }, 0x8F07, PropertyType.PtypBoolean));
            propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Common), Constants.PidLidReminderSet, PropertyType.PtypBoolean));
            propertyDefinitions.Add(new PropertyDefinition(propertySetDefinitions.GetByIdentifier(PropertySetIdentifier.Task), Constants.PidLidTaskComplete, PropertyType.PtypBoolean));

            

            return propertyDefinitions;
        }

        public static IEnumerable<PropertyDefinition> GetTableProperties()
        {
            var propertyDefinitions = new List<PropertyDefinition>();
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageStatus, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagImportance, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSentRepresentingName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSubject, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageDeliveryTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagClientSubmitTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageSize, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayTo, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayCc, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSensitivity, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagItemTemporaryFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagConversationTopic, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagConversationIndex, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagConversationId, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSecureSubmitFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagLastModificationTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplItemid, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplChangenum, PropertyType.PtypInteger64));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplVersionHistory, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplCopiedfromItemid, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplCopiedfromVersionhistory, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageToMe, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageCcMe, PropertyType.PtypBoolean));

            return propertyDefinitions;
        }

        public static IEnumerable<PropertyDefinition> GetTemplateProperties()
        {
            var propertyDefinitions = new List<PropertyDefinition>();
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageStatus, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagImportance, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSentRepresentingName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSubject, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageDeliveryTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagClientSubmitTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageSize, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayTo, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayCc, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSensitivity, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagItemTemporaryFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagConversationTopic, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagConversationIndex, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagConversationId, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSecureSubmitFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagLastModificationTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplItemid, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplChangenum, PropertyType.PtypInteger64));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplVersionHistory, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplCopiedfromItemid, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplCopiedfromVersionhistory, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageToMe, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageCcMe, PropertyType.PtypBoolean));

            return propertyDefinitions;
        }

        
    }
}
