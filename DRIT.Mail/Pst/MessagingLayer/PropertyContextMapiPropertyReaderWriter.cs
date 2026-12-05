namespace DRIT.Mail.Pst.MessagingLayer
{
    using System.Collections.Generic;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NamePropertyLookup;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;

    /// <summary>
    /// 
    /// </summary>
    internal class PropertyContextMapiPropertyReaderWriter : AbstractPropertyContextMapiPropertyReaderWriter
    {
        private AbstractPstFile _file;

        private List<long> _blockStartPositions;

        private Node _node;

        protected Subnode _subNode;

        public PropertyContextMapiPropertyReaderWriter(AbstractPstFile file, Node node)
        {
            
            this._file = file;
            this.DefaultStringEncoding = file.DefaultEncoding;
            this._node = node;
            this.NamePropertyLookupMap = file.NamePropertyLookupMap;
            
            this._propertyContext = new PropertyContextReaderWriter(file.NodeDatabase, this._node);
            base._propertyContext = this._propertyContext;
            this._propertyContext.Read();
            base._propertyContext = this._propertyContext;
        }

        public PropertyContextMapiPropertyReaderWriter(AbstractPstFile file, Node node, Subnode subNode)
        {

            this._file = file;
            this._node = node;
            this._subNode = subNode;
            this.NamePropertyLookupMap = file.NamePropertyLookupMap;
            

            this._propertyContext = new PropertyContextReaderWriter(file.NodeDatabase, node, this._subNode);
            base._propertyContext = this._propertyContext;
            this._propertyContext.Read();
        }

        public PropertyContextMapiPropertyReaderWriter(PropertyContextReaderWriter propertyContext, AbstractPropertyContextNamePropertyLookupMap namePropertyLookupMap)
        {
            this._propertyContext = propertyContext;
            base._propertyContext = this._propertyContext;
            this._node = propertyContext.Node;
            this.NamePropertyLookupMap = namePropertyLookupMap;
        }

        public Node Node
        {
            get
            {
                return this._node;
            }
        }

        /// <summary>
        ///     Gets the subnode that holds the property context, or <c>null</c> when it is the node itself.
        /// </summary>
        public Subnode SubNode
        {
            get
            {
                return this._subNode ?? this._propertyContext.SubNode;
            }
        }

        /// <summary>
        ///     Gets the node or subnode whose subnodes belong to the item of this property context: the tables and the
        ///     attachments of a message are subnodes of the message node, those of an embedded message are subnodes of the
        ///     subnode that holds it.
        /// </summary>
        internal INode SubNodeOwner
        {
            get
            {
                var subNode = this.SubNode;
                return subNode != null ? (INode)subNode : this._node;
            }
        }

        public AbstractPstFile File
        {
            get
            {
                return this._file;
            }
            internal set { this._file = value; }
        }

        internal PropertyContextReaderWriter PropertyContext
        {
            get
            {
                return this._propertyContext;
            }
        }

        public override void Write()
        {
            this._propertyContext.Write();
        }


        
    }
}
