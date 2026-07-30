using System.Collections.Generic;
using DRIT.Mail.Pst.NDBLayer;

namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Shared.Linq;

    internal class ReceiveFoldersTable : TableContextReaderWriter
    {
        public ReceiveFoldersTable(AbstractPstFile file, INode node)
            : base(file, node)
        {
        }

        internal ReceiveFoldersTable(HeapOnNodeReaderWriter heapOnNode)
            : base(heapOnNode)
        {
        }

        public static ReceiveFoldersTable Create(AbstractPstFile file, INode node)
        {
            var heapOnNode = HeapOnNodeReaderWriter.CreateTableContextHeapOnNode(file.NodeDatabase, node);
            var table = new ReceiveFoldersTable(heapOnNode);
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
            propertyDefinitions.Add(PropertyDefinition.Create(Constants.PidTagMessageClass, PropertyType.PtypString));
            propertyDefinitions.Add(PropertyDefinition.Create(MapiPropertyNames.PR_PROFILE_TRANSPORT_FLAGS, PropertyType.PtypInteger32));
            

            return propertyDefinitions;
        }

        public IEnumerable<ReceiveFoldersTableContextRow> GetTypedRows()
        {
            foreach (TableRow row in this.Rows)
            {
                yield return new ReceiveFoldersTableContextRow(this, row);
            }
        }
    }
}
