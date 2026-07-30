namespace DRIT.Mail.Pst.Folders
{
    using System.Collections.Generic;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Linq;

    internal class FolderHierarchyTable : TableContextReaderWriter
    {
        public FolderHierarchyTable(AbstractPstFile file, Node node)
            : base(file, node)
        {
            
        }

        internal FolderHierarchyTable(HeapOnNodeReaderWriter heapOnNode)
            : base(heapOnNode)
        {
        }

        public static FolderHierarchyTable Create(AbstractPstFile file, Node node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new FolderHierarchyTable(heapOnNode);
            Create(table);
            return table;
        }

        public static FolderHierarchyTable CreateTemplate(AbstractPstFile file, Node node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new FolderHierarchyTable(heapOnNode);
            CreateTemplate(table);
            return table;
        }

        internal static void Create(TableContextReaderWriter tableContext)
        {
            GetTableProperties().ForEach(x => tableContext.TableColumns.AddColumn(x));
        }

        internal static void CreateTemplate(TableContextReaderWriter tableContext)
        {
            GetTemplateProperties().ForEach(x => tableContext.TableColumns.AddColumn(x));
        }

        public static IEnumerable<PropertyDefinition> GetTemplateProperties()
        {
            var propertyDefinitions = new List<PropertyDefinition>();

            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagContentCount, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagContentUnreadCount, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSubfolders, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplItemid, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplChangenum, PropertyType.PtypInteger64));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplVersionHistory, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagContainerClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagPstHiddenCount, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagPstHiddenUnread, PropertyType.PtypInteger32));
            
            return propertyDefinitions;
        }

        public static IEnumerable<PropertyDefinition> GetTableProperties()
        {
            var propertyDefinitions = new List<PropertyDefinition>();

            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagContentCount, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagContentUnreadCount, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSubfolders, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplItemid, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplChangenum, PropertyType.PtypInteger64));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplVersionHistory, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagContainerClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagPstHiddenCount, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagPstHiddenUnread, PropertyType.PtypInteger32));

            return propertyDefinitions;
        }

        public static IEnumerable<PropertyDefinition> GetTablePropertiesCalendar()
        {
            var propertyDefinitions = new List<PropertyDefinition>();

            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagContentCount, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagContentUnreadCount, PropertyType.PtypInteger32));

            

            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplItemid, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplChangenum, PropertyType.PtypInteger64));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplVersionHistory, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagContainerClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagPstHiddenCount, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagPstHiddenUnread, PropertyType.PtypInteger32));

            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagExtendedFolderFlags, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6670, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(0x3020, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(0x36DE, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(0x672D, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6853, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6731, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6730, PropertyType.PtypInteger64));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6732, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6733, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(0x3021, PropertyType.PtypBinary));

            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSubfolders, PropertyType.PtypBoolean));

            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttributeHidden, PropertyType.PtypBoolean));
            return propertyDefinitions;
        }

        public FolderHierarchyTableContextRow AddCreateHierarchyTableRow(uint dwRowID)
        {
            var row = this.AddRow(dwRowID);
            return new FolderHierarchyTableContextRow(this, row);
        }

        public IEnumerable<FolderHierarchyTableContextRow> GetSubFolders()
        {
            foreach (TableRow row in this.Rows)
            {
                yield return new FolderHierarchyTableContextRow(this, row);
            }
        }
    }
}
