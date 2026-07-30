using System.Collections.Generic;
using DRIT.Mail.Pst.NDBLayer;

namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Linq;

    internal class ChangeHistoryTable : TableContextReaderWriter
    {
        public ChangeHistoryTable(AbstractPstFile file, INode node)
            : base(file, node)
        {
        }

        internal ChangeHistoryTable(HeapOnNodeReaderWriter heapOnNode)
            : base(heapOnNode)
        {
        }

        public static ChangeHistoryTable Create(AbstractPstFile file, INode node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new ChangeHistoryTable(heapOnNode);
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
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplChangenum, PropertyType.PtypInteger64));
            propertyDefinitions.Add(PropertyDefinition.Create(0x0E37, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplFlags, PropertyType.PtypInteger32));
            
            return propertyDefinitions;
        }
    }
}
