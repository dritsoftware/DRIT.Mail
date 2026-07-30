using System.Collections.Generic;
using DRIT.Mail.Pst.NDBLayer;

namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Linq;

    internal class OutgoingQueueTable : TableContextReaderWriter
    {
        public OutgoingQueueTable(AbstractPstFile file, INode node)
            : base(file, node)
        {
        }

        internal OutgoingQueueTable(HeapOnNodeReaderWriter heapOnNode)
            : base(heapOnNode)
        {
        }

        public static OutgoingQueueTable Create(AbstractPstFile file, INode node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new OutgoingQueueTable(heapOnNode);
            CreateTemplate(table);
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
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSubmitFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagSpoolerStatus, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagClientSubmitTime, PropertyType.PtypTime));
            //propertyDefinitions.Add(PropertyDefinition.Create((ushort)PstPropertyTag.PidTagLtpParentNid, PropertyType.PtypInteger32));
            //propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagNextSendAcct, PropertyType.PtypString));
            //propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageFlags, PropertyType.PtypInteger32));
            //propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagDeferredDeliveryTime, PropertyType.PtypTime));
            return propertyDefinitions;
        }

        public IEnumerable<OutgoingQueueTableContextRow> GetTypedRows()
        {
            foreach (TableRow row in this.Rows)
            {
                yield return new OutgoingQueueTableContextRow(this, row);
            }
        }
    }
}
