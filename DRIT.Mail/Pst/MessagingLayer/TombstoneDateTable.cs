using System.Collections.Generic;
using DRIT.Mail.Pst.NDBLayer;

namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Linq;

    internal class TombstoneDateTable : TableContextReaderWriter
    {
        public TombstoneDateTable(AbstractPstFile file, INode node)
            : base(file, node)
        {
        }

        internal TombstoneDateTable(HeapOnNodeReaderWriter heapOnNode)
            : base(heapOnNode)
        {
        }

        public static TombstoneDateTable Create(AbstractPstFile file, INode node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new TombstoneDateTable(heapOnNode);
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
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagCreationTime, PropertyType.PtypTime));
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagReplChangenum, PropertyType.PtypInteger64));

            return propertyDefinitions;
        }
    }
}
