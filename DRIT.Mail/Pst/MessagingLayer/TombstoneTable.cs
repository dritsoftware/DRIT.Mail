using System.Collections.Generic;
using DRIT.Mail.Pst.NDBLayer;

namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Linq;

    internal class TombstoneTable : TableContextReaderWriter
    {
        public TombstoneTable(AbstractPstFile file, INode node)
            : base(file, node)
        {
        }

        internal TombstoneTable(HeapOnNodeReaderWriter heapOnNode)
            : base(heapOnNode)
        {
        }

        public static TombstoneTable Create(AbstractPstFile file, INode node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new TombstoneTable(heapOnNode);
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
            propertyDefinitions.Add(PropertyDefinition.Create(0x0E3E, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(0x0E31, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(0x0E30, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplFlags, PropertyType.PtypInteger32));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplVersionHistory, PropertyType.PtypBinary));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplChangenum, PropertyType.PtypInteger64));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageClass, PropertyType.PtypString));
            

            return propertyDefinitions;
        }
    }
}
