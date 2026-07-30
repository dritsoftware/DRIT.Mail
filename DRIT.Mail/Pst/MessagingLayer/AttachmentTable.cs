namespace DRIT.Mail.Pst.MessagingLayer
{
    using System.Collections.Generic;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Linq;

    internal class AttachmentTable : TableContextReaderWriter
    {
        public AttachmentTable(AbstractPstFile file, INode node)
            : base(file, node)
        {
        }

        internal AttachmentTable(HeapOnNodeReaderWriter heapOnNode)
            : base(heapOnNode)
        {
        }

        public static AttachmentTable Create(AbstractPstFile file, INode node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new AttachmentTable(heapOnNode);
            AttachmentTable.CreateTemplate(table);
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
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagRenderingPosition, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachSize, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachMethod, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachFilename, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachTag, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachLongPathname, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachPathname, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachLongFilename, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachExtension, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDisplayName, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachAdditionalInformation, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachContentBase, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachContentLocation, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachContentId, PropertyType.PtypString));
            //TODO 6909?
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachMimeTag, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachmentFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagExceptionStartTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagExceptionEndTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachmentLinkId, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagExceptionReplaceTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachPayloadProviderGuidString, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachPayloadClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachmentHidden, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagAttachmentContactPhoto, PropertyType.PtypInteger32));
            return propertyDefinitions;
        }

        public IEnumerable<AttachmentTableContextRow> GetAttachments()
        {
            foreach (TableRow row in this.Rows)
            {
                yield return new AttachmentTableContextRow(this, row);
            }
        }
    }
}
