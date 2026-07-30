namespace DRIT.Mail.Pst.Folders
{
    using System.Collections.Generic;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Linq;

    /// <summary>
    ///     
    /// </summary>
    /// <remarks>
    ///     Reference: MS-PST 2.4.8.6.2.1 Search Folder Contents Table Template
    /// </remarks>
    internal class SearchFolderContentsTable : TableContextReaderWriter
    {
        public SearchFolderContentsTable(AbstractPstFile file, Node node)
            : base(file, node)
        {

        }

        internal SearchFolderContentsTable(HeapOnNodeReaderWriter heapOnNode)
            : base(heapOnNode)
        {
        }

        public static SearchFolderContentsTable Create(AbstractPstFile file, Node node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new SearchFolderContentsTable(heapOnNode);
            SearchFolderContentsTable.CreateTemplate(table);
            return table;
        }
        internal static void CreateTemplate(TableContextReaderWriter tableContext)
        {
            GetMandatoryProperties().ForEach(x => tableContext.TableColumns.AddColumn(x));
        }

        public static IEnumerable<PropertyDefinition> GetMandatoryProperties()
        {
            var propertyDefinitions = new List<PropertyDefinition>();

            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayCc, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayTo, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagExchangeRemoteHeader, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagImportance, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagLastModificationTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpParentNid, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageDeliveryTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageSize, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageStatus, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageToMe, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagParentDisplay, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSentRepresentingName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSensitivity, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSubject, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(0x0058, PropertyType.PtypBoolean));
            return propertyDefinitions;
        }

        public IEnumerable<SearchFolderContentsTableContextRow> GetMessages()
        {
            foreach (TableRow row in this.Rows)
            {
                yield return new SearchFolderContentsTableContextRow(this, row);
            }
        }
    }
}
