namespace DRIT.Mail.Pst.Folders
{
    using System.Collections.Generic;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Linq;

    internal class FolderAssociatedContentsTable : TableContextReaderWriter
    {
        public FolderAssociatedContentsTable(AbstractPstFile file, Node node)
            : base(file, node)
        {

        }

        internal FolderAssociatedContentsTable(HeapOnNodeReaderWriter heapOnNode)
            : base(heapOnNode)
        {
        }

        public static FolderAssociatedContentsTable Create(AbstractPstFile file, Node node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new FolderAssociatedContentsTable(heapOnNode);
            FolderAssociatedContentsTable.Create(table);
            return table;
        }

        public static FolderAssociatedContentsTable CreateTemplate(AbstractPstFile file, Node node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new FolderAssociatedContentsTable(heapOnNode);
            FolderAssociatedContentsTable.CreateTemplate(table);
            return table;
        }

        internal static void Create(TableContextReaderWriter tableContext)
        {
            GetTemplateProperties().ForEach(x => tableContext.TableColumns.AddColumn(x));
        }

        internal static void CreateTemplate(TableContextReaderWriter tableContext)
        {
            GetTemplateProperties().ForEach(x => tableContext.TableColumns.AddColumn(x));
        }

        public static IEnumerable<PropertyDefinition> GetTablePropertiesCalendar()
        {
            var propertyDefinitions = new List<PropertyDefinition>();

            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageStatus, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookTruncatedProperties, PropertyType.PtypMultipleInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSendOutlookRecallReport, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorLinkTo, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorVersion, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorViewFolder, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMapiFormComposeCommand, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReportName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagConversationTopic, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagLastModificationTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(0x685D, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(0x7C06, PropertyType.PtypInteger32));

            return propertyDefinitions;
        }

        public static IEnumerable<PropertyDefinition> Get802FProperties()
        {
            var propertyDefinitions = new List<PropertyDefinition>();

            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageStatus, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorLinkTo, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorVersion, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorViewFolder, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookTruncatedProperties, PropertyType.PtypMultipleInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMapiFormComposeCommand, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookDistinguishedName, PropertyType.PtypGuid));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookSequence, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookContainerGuid, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6807, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6806, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6809, PropertyType.PtypGuid));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookMessageClass, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6808, PropertyType.PtypBoolean));
           
            return propertyDefinitions;
        }

        public static IEnumerable<PropertyDefinition> Get804FProperties()
        {
            var propertyDefinitions = new List<PropertyDefinition>();

            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageStatus, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorLinkTo, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorVersion, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorViewFolder, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookTruncatedProperties, PropertyType.PtypMultipleInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMapiFormComposeCommand, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagLastModificationTime, PropertyType.PtypTime));

            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchFolderLastUsed, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchFolderExpiration, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchFolderTemplateId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchFolderStorageType, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchFolderId, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6843, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchFolderTag, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchFolderEfpFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6853, PropertyType.PtypInteger32));

            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookMessageClass, PropertyType.PtypBoolean));
            

            return propertyDefinitions;
        }

        public static IEnumerable<PropertyDefinition> GetTemplateProperties()
        {
            var propertyDefinitions = new List<PropertyDefinition>();

            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageStatus, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagOfflineAddressBookTruncatedProperties, PropertyType.PtypMultipleInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSendOutlookRecallReport, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorLinkTo, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorVersion, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagViewDescriptorViewFolder, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMapiFormComposeCommand, PropertyType.PtypString));

            return propertyDefinitions;
        }

        public IEnumerable<FolderAssociatedContentsTableContextRow> GetContents()
        {
            foreach (TableRow row in this.Rows)
            {
                yield return new FolderAssociatedContentsTableContextRow(this, row);
            }
        }
    }
}
