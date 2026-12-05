namespace DRIT.Mail.Pst.MessagingLayer
{
    using System.Collections.Generic;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Linq;

    /// <summary>
    ///     Represents a table context of recipients in a PST file.
    /// </summary>
    internal class RecipientTable : TableContextReaderWriter
    {
        /// <summary>
        ///     Initializes a new instance of the UnicodeRecipientTable class with the specified PST file and NDB node.
        /// </summary>
        /// <param name="file">The PST file that contains the table context.</param>
        /// <param name="node">The NDB layer node that points to the table context.</param>
        public RecipientTable(AbstractPstFile file, INode node)
            : base(file, node)
        {
        }

        internal RecipientTable(HeapOnNodeReaderWriter heapOnNode)
            : base(heapOnNode)
        {
        }

        public static RecipientTable Create(AbstractPstFile file, INode node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new RecipientTable(heapOnNode);
            RecipientTable.Create(table);
            return table;
        }

        public static RecipientTable CreateTemplate(AbstractPstFile file, INode node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new RecipientTable(heapOnNode);
            RecipientTable.CreateTemplate(table);
            return table;
        }
        internal static void Create(TableContextReaderWriter tableContext)
        {
            GetMandatoryProperties().ForEach(x => tableContext.TableColumns.AddColumn(x));
        }

        internal static void CreateTemplate(TableContextReaderWriter tableContext)
        {
            GetTemplateProperties().ForEach(x => tableContext.TableColumns.AddColumn(x));
        }

        public static IEnumerable<PropertyDefinition> GetMandatoryProperties()
        {
            var propertyDefinitions = new List<PropertyDefinition>();

            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAddressType, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagEmailAddress, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagEntryId, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagRecipientType, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchKey, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagRecordKey, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagObjectType, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayType, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTag7BitDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayTypeEx, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSmtpAddress, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(0x3D01, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagRecipientResourceState, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagRecipientOrder, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagRecipientDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagRecipientEntryId, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagRecipientFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagRecipientTrackStatus, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAccount, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagTransmittableDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(0x6001, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagResponsibility, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSendRichInfo, PropertyType.PtypBoolean));
            return propertyDefinitions;
        }

        public static IEnumerable<PropertyDefinition> GetTemplateProperties()
        {
            var propertyDefinitions = new List<PropertyDefinition>();

            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpRowVer, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAddressType, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagEmailAddress, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagEntryId, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagRecipientType, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSearchKey, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagRecordKey, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagObjectType, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayType, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTag7BitDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagResponsibility, PropertyType.PtypBoolean));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSendRichInfo, PropertyType.PtypBoolean));
            return propertyDefinitions;
        }

        /// <summary>
        ///     Gets the recipients in the table context.
        /// </summary>
        /// <returns>An IEnumerable&lt;RecipientTableContextRow&gt; whose elements are the rows of the table context.</returns>
        public IEnumerable<RecipientTableContextRow> GetRecipients()
        {
            foreach (TableRow row in this.Rows)
            {
                yield return new RecipientTableContextRow(this, row);
            }
        }
    }
}
