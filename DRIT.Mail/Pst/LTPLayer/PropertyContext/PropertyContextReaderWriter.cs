using DRIT.Mail.Pst.LTPLayer.BTreeOnHeap;
using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.MessagingLayer;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.PhysicalLayout;
using System;
using System.Collections.Generic;

namespace DRIT.Mail.Pst.LTPLayer.PropertyContext
{
    internal class PropertyContextReaderWriter
    {
        public const int BTreeOnHeapKeySize = 2;

        public const int BTreeOnHeapValueSize = 6;

        private AbstractNodeDatabase _nodeDatabase;

        private Node _node;

        private Subnode _subNode;

        private AbstractPstFile _file;

        protected long _numberOfRecords;

        private IPropertyContextStorage _propertyContextStorage;

        private PropertyContextValidator _validator;

        private PropertyContextReaderWriter()
        {
            _validator = new PropertyContextValidator(this);
        }

        public PropertyContextReaderWriter(IPropertyContextStorage propertyContextStorage):this()
        {
            _propertyContextStorage = propertyContextStorage;            
        }

        private PropertyContextReaderWriter(AbstractNodeDatabase nodeDatabase, BTreeOnHeapReaderWriter bTreeOnHeap)
            : this()
        {
            _propertyContextStorage = new WriteLaterHeapOnNodePropertyContextStorage(this,bTreeOnHeap);
            _nodeDatabase = nodeDatabase;
            
            
        }

        public PropertyContextReaderWriter(AbstractPstFile file, uint nid):this(file.NodeDatabase,file.NodeDatabase.GetNode(nid).Value)
        {
            
        }

        public PropertyContextReaderWriter(AbstractNodeDatabase nodeDatabase, Node node):this(nodeDatabase,node, new HeapOnNodeReaderWriter(nodeDatabase,node))
        {
            
        }

        private PropertyContextReaderWriter(AbstractNodeDatabase nodeDatabase, Node node, HeapOnNodeReaderWriter heapOnNode):this()
           
        {
            _nodeDatabase = nodeDatabase;
            _node = node;
            _file = nodeDatabase.File;
            _propertyContextStorage = new WriteLaterHeapOnNodePropertyContextStorage(this, heapOnNode);
        }

        public PropertyContextReaderWriter(AbstractNodeDatabase nodeDatabase, Node node, Subnode subNode)
            : this(nodeDatabase, node, subNode, new HeapOnNodeReaderWriter(nodeDatabase, subNode))
        {
            
        }

        private PropertyContextReaderWriter(AbstractNodeDatabase nodeDatabase, Node node, Subnode subNode, HeapOnNodeReaderWriter heapOnNode):this()
        {
            _nodeDatabase = nodeDatabase;
            _node = node;
            _subNode = subNode;
            _file = nodeDatabase.File;
            _propertyContextStorage = new WriteLaterHeapOnNodePropertyContextStorage(this, heapOnNode);
        }

        //private IPropertyContextStorage CreatePropertyContextStorage()
        //{
            
        //}

        internal Node Node
        {
            get { return _node; }
        }

        internal PropertyContextValidator Validator
        {
            get { return _validator; }
        }

        internal AbstractNodeDatabase NodeDatabase
        {
            get { return _nodeDatabase; }
        }

        public Subnode SubNode
        {
            get { return _subNode; }
        }

        public AbstractPstFile File
        {
            get { return _file; }
        }

        public IPropertyContextStorage PropertyContextStorage
        {
            get { return _propertyContextStorage; }
        }

        /// <summary>
        ///     Creates a new Property Context on the specified node.
        /// </summary>
        /// <param name="nodeDatabase"></param>
        /// <param name="node"></param>
        /// <returns></returns>
        public static PropertyContextReaderWriter Create(AbstractNodeDatabase nodeDatabase, Node node)
        {
            var btreeOnHeap = BTreeOnHeapReaderWriter.Create(nodeDatabase, node, BTreeOnHeapKeySize, BTreeOnHeapValueSize);

            var propertyContext = new PropertyContextReaderWriter(nodeDatabase,btreeOnHeap);
            propertyContext._node = node;
            propertyContext._file = nodeDatabase.File;
            return propertyContext;
        }

        public static PropertyContextReaderWriter Create(AbstractNodeDatabase nodeDatabase, Node node, Subnode subnode)
        {
            var btreeOnHeap = BTreeOnHeapReaderWriter.Create(nodeDatabase, subnode, BTreeOnHeapKeySize, BTreeOnHeapValueSize);

            var propertyContext = new PropertyContextReaderWriter(nodeDatabase, btreeOnHeap);
            propertyContext._node = node;
            propertyContext._subNode = subnode;
            propertyContext._file = nodeDatabase.File;
            return propertyContext;
        }

        /// <summary>
        ///     Clones the values from the specified PC to this PC.
        /// </summary>
        /// <param name="other"></param>
        public void From(PropertyContextReaderWriter other)
        {
            var readerWriter = new PropertyContextMapiPropertyReaderWriter(this, File.NamePropertyLookupMap);
            var otherReaderWriter = new PropertyContextMapiPropertyReaderWriter(other,
                other.File.NamePropertyLookupMap);

            readerWriter.From(otherReaderWriter);
        }

        public byte[] GetValue(ushort key)
        {
            return GetValue((PropertyIdentifier)key);
        }

        /// <summary>
        ///     Returns the value for the specified property identifier.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public byte[] GetValue(PropertyIdentifier key)
        {
            return PropertyContextStorage.GetValue(key);
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyTag"></param>
        /// <returns></returns>
        public PCBTHRecord GetRecord(PstPropertyTag propertyTag)
        {
            return PropertyContextStorage.GetRecord(propertyTag);
        }

        public byte[] GetValue(PstPropertyTag propertyTag)
        {
            var record = GetRecord(propertyTag);
            return GetValue(record);
        }

        /// <summary>
        ///     Gets the value of the specified PC record.
        /// </summary>
        /// <param name="pcRecord"></param>
        /// <returns></returns>
        /// <remarks>
        ///     If the value fits in four bytes based on the type, then the dwValueHnid is the value.
        ///     If the PC has changes, check if the non saved Heap values contain the data.
        ///     If the PC has changes, check if the non saved Subnode values contain the data.
        /// </remarks>
        public byte[] GetValue(PCBTHRecord pcRecord)
        {
            return PropertyContextStorage.GetValue(pcRecord);
        }

        public IEnumerable<PropertyDefinition> GetPropertyDefinitions()
        {
            foreach (var record in PropertyContextStorage.GetRecords())
            {
                yield return GetPropertyIdDefinitionPair(record).PropertyDefinition;
            }
        }

        internal IEnumerable<PropertyDefinitionValuePair> GetPropertyDefinitionValuePairs()
        {

            foreach (var record in PropertyContextStorage.GetRecords())
            {
                yield return new PropertyDefinitionValuePair(GetPropertyIdDefinitionPair(record).PropertyDefinition, GetValue(record));
            }
        }

        public IEnumerable<PropertyIdDefinitionPair> GetPropertyIdDefinitionPairs()
        {
            foreach (var record in PropertyContextStorage.GetRecords())
            {
                yield return GetPropertyIdDefinitionPair(record);
            }
        }

        internal PropertyIdDefinitionPair GetPropertyIdDefinitionPair(PCBTHRecord record)
        {
            PropertyDefinition propertyDefinition;
            if (
                    File.NamePropertyLookupMap.PropertyLongIdToPropertyIdMap.Reverse.ContainsKey(
                        record.wPropId))
            {
                var propertySetLongIdPair =
                    File.NamePropertyLookupMap.PropertyLongIdToPropertyIdMap.Reverse[
                        record.wPropId];
                propertyDefinition = new PropertyDefinition(new PropertySetDefinition() { Guid = propertySetLongIdPair.PropertySetIdentifierGuid }, propertySetLongIdPair.PropertyLongId, record.PropTypeValue);
            }
            else if (
                File.NamePropertyLookupMap.PropertyNameToPropertyIdMap.Reverse.ContainsKey(
                    record.wPropId))
            {
                string propertyName =
                    File.NamePropertyLookupMap.PropertyNameToPropertyIdMap.Reverse[record.wPropId];
                propertyDefinition = new PropertyDefinition() { PropertyName = propertyName, DataType = PropertyTypeDefinitions.Get(record.PropTypeValue) };
            }
            else
            {
                propertyDefinition = PropertyDefinition.Create(record.wPropId, record.PropTypeValue);
            }

            return new PropertyIdDefinitionPair(record.wPropId, propertyDefinition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyId"></param>
        /// <param name="propertyType"></param>
        /// <param name="value"></param>
        /// <remarks>
        ///     Create a new PC BTH record. Set its property ID, and property type.
        ///     If the value fits in four bytes, then set the value directly.
        /// </remarks>
        public void SetValue(ushort propertyId, PropertyType propertyType, byte[] value)
        {

            var record = new PCBTHRecord();
            record.wPropId = propertyId;
            record.PropTypeValue = propertyType;

            if (PropertyTypeDefinitions.Get(propertyType).FitsInFourBytes)
            {
                SetFitsInFourBytesValueOnRecord(value, record);
            }
            else
            {
                if (propertyType == PropertyType.PtypObject)
                {
                    PropertyContextStorage.SetPtypObjectValue(propertyId,value);
                    record.dwValueHnid = new byte[4];
                }
                else
                {
                    //It should be possible to store null or empty property values. In these cases the value is not stored on the heap
                    //but the record is created with dwValueHnid 0;
                    if (value == null || value.Length == 0)
                    {
                        record.dwValueHnid = BitConverter.GetBytes(Convert.ToUInt32(0));
                    }
                    else
                    {
                        PropertyContextStorage.SetHeapOrSubNodeValue(propertyId, value);
                        record.dwValueHnid = new byte[4];
                    }
                }
                

            }
            PropertyContextStorage.SetRecord(record);

        }

        /// <summary>
        ///     Sets an object property (PtypObject) that refers to a subnode that exists already, as the
        ///     PidTagAttachDataObject property of an attachment does for the embedded message below it.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="nid">The identifier of the subnode that holds the object.</param>
        /// <param name="size">The size of the object in bytes.</param>
        public void SetObjectReference(ushort propertyId, uint nid, uint size)
        {
            var record = new PCBTHRecord();
            record.wPropId = propertyId;
            record.PropTypeValue = PropertyType.PtypObject;
            record.dwValueHnid = new byte[4];
            PropertyContextStorage.SetPtypObjectReference(propertyId, nid, size);
            PropertyContextStorage.SetRecord(record);
        }

        private void SetFitsInFourBytesValueOnRecord(byte[] value, PCBTHRecord record)
        {
            if (value.Length == 1)
            {
                record.dwValueHnid = BitConverter.GetBytes(Convert.ToUInt32(BitConverter.ToBoolean(value, 0)));
            }
            else if (value.Length == 2)
            {
                record.dwValueHnid = BitConverter.GetBytes(Convert.ToUInt32(BitConverter.ToUInt16(value, 0)));
            }
            else if (value.Length >= 4)
            {
                record.dwValueHnid = new byte[4];
                Array.Copy(value, 0, record.dwValueHnid, 0, 4);
            }
            else
            {
                record.dwValueHnid = new byte[4];
            }
        }

        /// <summary>
        ///     Reads the Property Context from the underlying stream.
        /// </summary>
        public void Read()
        {

            PropertyContextStorage.Read();
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     The values which are stored on Heap should get a HeapID, which are stored in the entries.
        ///     Keys should be in ascending order when writing.
        /// </remarks>
        public void Write()
        {
            PropertyContextStorage.Write();
        }

        
    }
}
