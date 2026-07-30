using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Mapi.NamePropertyLookup
{
    /// <summary>
    /// Represents the DictionaryNamedPropertyCrc32HashCalculator class.
    /// </summary>
    internal class DictionaryNamedPropertyCrc32HashCalculator
    {
        private Dictionary<string,uint> _propertyNameCrc32Hashes = new Dictionary<string, uint>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DictionaryNamedPropertyCrc32HashCalculator"/> class.
        /// </summary>
        public DictionaryNamedPropertyCrc32HashCalculator()
        {
            this._propertyNameCrc32Hashes.Add("ApprovalDecision", 3209398736);
            this._propertyNameCrc32Hashes.Add("ApprovalDecisionMaker", 870979398);
            this._propertyNameCrc32Hashes.Add("ApprovalDecisionTime", 3284840389);

            this._propertyNameCrc32Hashes.Add("content-class", 3858796389);
            this._propertyNameCrc32Hashes.Add("content-transfer-encoding", 2908526955);
            this._propertyNameCrc32Hashes.Add("content-type", 72398937);
            this._propertyNameCrc32Hashes.Add("ConversationIndexTrackingEx", 2851043961);
            this._propertyNameCrc32Hashes.Add("DRMLicense", 3796461380);
            this._propertyNameCrc32Hashes.Add("Emon Scanner Build", 2419735311);

            this._propertyNameCrc32Hashes.Add("http://schemas.microsoft.com/exchange/junkemailmovestamp", 1876173492);
            this._propertyNameCrc32Hashes.Add("http://schemas.microsoft.com/outlook/phishingstamp", 3099233160);
            this._propertyNameCrc32Hashes.Add("http://schemas.microsoft.com/outlook/spoofingstamp", 3215457076);
            this._propertyNameCrc32Hashes.Add("Keywords", 786058555);
            this._propertyNameCrc32Hashes.Add("Internet Charset Body", 449469323);
            this._propertyNameCrc32Hashes.Add("OscContactSources", 565084808);
            this._propertyNameCrc32Hashes.Add("STS_Id", 988174813);

            this._propertyNameCrc32Hashes.Add("urn:schemas-microsoft-com:office:outlook#serverfoldersizes", 321021864);
            this._propertyNameCrc32Hashes.Add("urn:schemas-microsoft-com:office:outlook#storetypeprivate", 4215567391);

            this._propertyNameCrc32Hashes.Add("X-Antivirus-Scanner", 2422978163);
            this._propertyNameCrc32Hashes.Add("X-Mailer", 4032753164);
            this._propertyNameCrc32Hashes.Add("X-MimeOLE", 3227692800);
            this._propertyNameCrc32Hashes.Add("x-cr-hashedpuzzle", 1689356979);
            this._propertyNameCrc32Hashes.Add("x-cr-puzzleid", 2797269251);

            this._propertyNameCrc32Hashes.Add("x-ms-exchange-organization-authas", 698835433);
            this._propertyNameCrc32Hashes.Add("x-ms-exchange-organization-authdomain", 3920729211);
            this._propertyNameCrc32Hashes.Add("x-ms-exchange-organization-dlp-detectedclassifications", 827039428);
            this._propertyNameCrc32Hashes.Add("x-ms-exchange-organization-dlp-falsepositive", 2237966918);
            this._propertyNameCrc32Hashes.Add("x-ms-exchange-organization-dlp-senderoverridejustification", 2313307573);


            
            

            //+		[21]	{[XmlExtractedTasks, 593800588]}	System.Collections.Generic.KeyValuePair<string,uint>
            //+		[22]	{[XmlExtractedMeetings, 94149645]}	System.Collections.Generic.KeyValuePair<string,uint>
            /*+		[23]	{[XmlExtractedAddresses, 2551295548]}	System.Collections.Generic.KeyValuePair<string,uint>
+		[24]	{[XmlExtractedPhones, 3405491298]}	System.Collections.Generic.KeyValuePair<string,uint>
+		[25]	{[XmlExtractedEmails, 3454963914]}	System.Collections.Generic.KeyValuePair<string,uint>
+		[26]	{[XmlExtractedUrls, 3024635064]}	System.Collections.Generic.KeyValuePair<string,uint>
+		[27]	{[XmlExtractedContacts, 2876040233]}	System.Collections.Generic.KeyValuePair<string,uint>

            */
        }
        /// <summary>
        /// The CalculateCrc32Hash method.
        /// </summary>
        public uint CalculateCrc32Hash(string propertyName)
        {
            return this._propertyNameCrc32Hashes[propertyName];
        }
    }
}
