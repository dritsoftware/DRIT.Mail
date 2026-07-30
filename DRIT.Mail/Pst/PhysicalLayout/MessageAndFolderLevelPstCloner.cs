namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal class MessageAndFolderLevelPstCloner : IPstCloner
    {
        private AbstractPstFile _sourceFile;

        private AbstractPstFile _destinationFile;

        public MessageAndFolderLevelPstCloner(AbstractPstFile sourceFile, AbstractPstFile destinationFile)
        {
            _sourceFile = sourceFile;
            _destinationFile = destinationFile;
        }

        public void Clone()
        {

            //this._destinationFile.MessageStore = MessageStore.From(PstMessageStore.Create(this._destinationFile), new PstMessageStore(this._sourceFile));
            //this._destinationFile.NamePropertyLookupMap.From(this._sourceFile.NamePropertyLookupMap);

            _destinationFile.Folders.From(_sourceFile.Folders);

            

            
        }

        
    }
}
