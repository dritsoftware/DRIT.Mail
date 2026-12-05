using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Mapi.Property
{
    internal class ReflectionPropertyDefinitions
    {
        private Dictionary<ushort, PropertyDefinition> _propertyDefinitions = new Dictionary<ushort, PropertyDefinition>();

        private PropertySetDefinitions _propertySetDefinitions = new PropertySetDefinitions();

        public ReflectionPropertyDefinitions()
        {
            this.Build();
        }

        public Dictionary<ushort, PropertyDefinition> PropertyDefinitions
        {
            get { return _propertyDefinitions; }
        }

        private void Build()
        {
            foreach (var propertyDefinition in this.GetPropertyDefinitions())
            {
                if (propertyDefinition.PropertyID.HasValue)
                {
                    if (!this.PropertyDefinitions.ContainsKey(propertyDefinition.PropertyID.Value))
                    {
                        this.PropertyDefinitions.Add(propertyDefinition.PropertyID.Value, propertyDefinition);
                    }
                    
                }
                else if (propertyDefinition.PropertyLongID.HasValue)
                {
                    if (!this.PropertyDefinitions.ContainsKey(propertyDefinition.PropertyLongID.Value))
                    {
                        this.PropertyDefinitions.Add(propertyDefinition.PropertyLongID.Value, propertyDefinition);
                    }
                }
            }
        }

        private IEnumerable<PropertyDefinition> GetPropertyDefinitions()
        {
            return this.GetPropertyDefinitions(this.GetConstants(typeof (Constants)));
        }

        private IEnumerable<PropertyDefinition> GetPropertyDefinitions(IEnumerable<FieldInfo> fieldInfos)
        {
            foreach (var fieldInfo in fieldInfos)
            {
                var propertyDefinition = new PropertyDefinition();
                propertyDefinition.CanonicalName = fieldInfo.Name;

                if (propertyDefinition.PropertyDefinitionType == PropertyDefinitionType.Tag)
                {
                    propertyDefinition.PropertyID = (ushort)fieldInfo.GetRawConstantValue();
                    if (propertyDefinition.PropertyID < 0x8000)
                    {
                        yield return propertyDefinition;
                    }
                }

                if (propertyDefinition.PropertyDefinitionType == PropertyDefinitionType.Lid)
                {
                    propertyDefinition.PropertyLongID = (ushort)fieldInfo.GetRawConstantValue();

                    var propertySetIdentifier = GetPropertySetIdentifier(fieldInfo.Name);
                    if (propertySetIdentifier.HasValue)
                    {
                        propertyDefinition.PropertySetDefinition =
                            this._propertySetDefinitions.GetByIdentifier(propertySetIdentifier.Value);
                    }
                    yield return propertyDefinition;
                }

                //if (propertyDefinition.PropertyDefinitionType == PropertyDefinitionType.Name)
                //{
                //    yield return propertyDefinition;
                //}
            }
        }

        // The property set of the named properties (PidLid...) of Constants. A number does not tell the set (0x8045 is a
        // property of the common set and another one of the address set, and the numbers 5 to 0x15 are used by the meeting
        // set and the calendar assistant set), so this is a table of names. It has the properties that real files have,
        // in the set that their name map gives them, and the ones where the two sets use a number for different things are
        // those of MS-OXOCAL (the meeting set) and MS-OXCMSG (the common set). Properties that no file in the review had
        // are not in it: the set of such a property is not known, which is not the same as a set that is guessed.
        private static readonly Dictionary<string, PropertySetIdentifier> KnownPropertySets =
            new Dictionary<string, PropertySetIdentifier>
        {
            { nameof(Constants.PidLidAttendeeCriticalChange), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidWhere), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidGlobalObjectId), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidIsSilent), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidIsRecurring), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidRequiredAttendees), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidOptionalAttendees), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidResourceAttendees), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidDelegateMail), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidIsException), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidSingleInvite), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidTimeZone), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidStartRecurrenceDate), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidStartRecurrenceTime), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidEndRecurrenceDate), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidEndRecurrenceTime), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidDayInterval), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidWeekInterval), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidMonthInterval), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidYearInterval), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidClientIntent), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidOldRecurrenceType), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidOwnerCriticalChange), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidCalendarType), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidAllAttendeesList), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidCleanGlobalObjectId), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidAppointmentMessageClass), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidMeetingType), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidOldLocation), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidOldWhenStartWhole), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidOldWhenEndWhole), PropertySetIdentifier.Meeting },
            { nameof(Constants.PidLidFileUnder), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFileUnderId), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidContactItemData), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidDepartment), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidHomeAddress), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidWorkAddress), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidOtherAddress), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidPostalAddressId), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidContactCharacterSet), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidAutoLog), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFileUnderList), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidAddressBookProviderEmailList), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidAddressBookProviderArrayType), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidHtml), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidYomiFirstName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidYomiLastName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidYomiCompanyName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidPromptSendUpdate), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidWorkAddressStreet), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidWorkAddressCity), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidWorkAddressState), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidWorkAddressPostalCode), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidWorkAddressCountry), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidWorkAddressPostOfficeBox), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidBirthdayEventEntryId), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidAnniversaryEventEntryId), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidContactUserField1), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidContactUserField2), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidContactUserField3), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidContactUserField4), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidInstantMessagingAddress), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail1DisplayName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail1AddressType), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail1EmailAddress), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail1OriginalDisplayName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail1OriginalEntryId), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail2DisplayName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail2AddressType), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail2EmailAddress), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail2OriginalDisplayName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail2OriginalEntryId), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail3DisplayName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail3AddressType), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail3EmailAddress), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail3OriginalDisplayName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidEmail3OriginalEntryId), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax1AddressType), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax1EmailAddress), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax1OriginalDisplayName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax1OriginalEntryId), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax2AddressType), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax2EmailAddress), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax2OriginalDisplayName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax2OriginalEntryId), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax3AddressType), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax3EmailAddress), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax3OriginalDisplayName), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFax3OriginalEntryId), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidFreeBusyLocation), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidHomeAddressCountryCode), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidWorkAddressCountryCode), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidOtherAddressCountryCode), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidAddressCountryCode), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidBirthdayLocal), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidWeddingAnniversaryLocal), PropertySetIdentifier.Address },
            { nameof(Constants.PidLidTaskStatus), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidPercentComplete), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTeamTask), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskStartDate), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskDueDate), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskResetReminder), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskAccepted), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskDeadOccurrence), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskDateCompleted), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskActualEffort), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskEstimatedEffort), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskVersion), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskState), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskLastUpdate), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskRecurrence), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskAssigners), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskStatusOnComplete), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskHistory), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskUpdates), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskComplete), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskFCreator), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskOwner), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskMultipleRecipients), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskAssigner), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskLastUser), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskOrdinal), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskNoCompute), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskLastDelegate), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskFRecurring), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskRole), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskOwnership), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskAcceptanceState), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskFFixOffline), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidTaskCustomFlags), PropertySetIdentifier.Task },
            { nameof(Constants.PidLidSendMeetingAsIcal), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentSequence), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidChangeHighlight), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidBusyStatus), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentAuxiliaryFlags), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidLocation), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentStartWhole), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentEndWhole), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentStartTime), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentEndTime), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentEndDate), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentStartDate), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentDuration), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentColor), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentSubType), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentRecur), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentStateFlags), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidResponseStatus), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentReplyTime), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidRecurring), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidIntendedBusyStatus), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidFInvited), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidFExceptionalAttendees), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentReplyName), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidRecurrenceType), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidRecurrencePattern), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidTimeZoneStruct), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidTimeZoneDescription), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidClipStart), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidClipEnd), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAutoFillLocation), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidConferencingType), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidDirectory), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidOrganizerAlias), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAutoStartCheck), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAutoStartWhen), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAllowExternalCheck), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidCollaborateDoc), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidNetShowUrl), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidOnlinePassword), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentProposedDuration), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentCounterProposal), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentProposalNumber), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentNotAllowPropose), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentTimeZoneDefinitionStartDisplay), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentTimeZoneDefinitionEndDisplay), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidAppointmentTimeZoneDefinitionRecur), PropertySetIdentifier.Appointment },
            { nameof(Constants.PidLidReminderDelta), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidReminderTime), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidReminderSet), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidPrivate), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidAgingDontAgeMe), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidSideEffects), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidSmartNoAttach), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidCommonStart), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidCommonEnd), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidTaskMode), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidTaskGlobalId), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidAutoProcessState), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidReminderOverride), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidReminderType), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidReminderPlaySound), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidReminderFileParameter), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidVerbStream), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidFlagRequest), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidMileage), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidBilling), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidNonSendableTo), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidNonSendableCc), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidNonSendableBcc), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidCompanies), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidContacts), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidCurrentVersion), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidCurrentVersionName), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidReminderSignalTime), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidInternetAccountName), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidInternetAccountStamp), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidUseTnef), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidContactLinkSearchKey), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidContactLinkEntry), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidContactLinkName), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidReferenceEntryId), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidValidFlagStringProof), PropertySetIdentifier.Common },
            { nameof(Constants.PidLidPostRssChannelLink), PropertySetIdentifier.PostRss },
            { nameof(Constants.PidLidPostRssItemLink), PropertySetIdentifier.PostRss },
            { nameof(Constants.PidLidPostRssItemHash), PropertySetIdentifier.PostRss },
            { nameof(Constants.PidLidPostRssItemGuid), PropertySetIdentifier.PostRss },
            { nameof(Constants.PidLidPostRssChannel), PropertySetIdentifier.PostRss },
            { nameof(Constants.PidLidPostRssItemXml), PropertySetIdentifier.PostRss },
            { nameof(Constants.PidLidPostRssSubscription), PropertySetIdentifier.PostRss },
        };

        /// <summary>
        ///     Gets the property set of a named property of <see cref="Constants"/>, or null when it is not known.
        /// </summary>
        internal static PropertySetIdentifier? GetPropertySetIdentifier(string constantName)
        {
            PropertySetIdentifier identifier;
            return KnownPropertySets.TryGetValue(constantName, out identifier) ? identifier : (PropertySetIdentifier?)null;
        }

        private IEnumerable<FieldInfo> GetConstants(System.Type type)
        {

            // Gets all public and static fields
            FieldInfo[] fieldInfos = type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            // This tells it to get the fields from all base types as well

            // Go through the list and only pick out the constants
            foreach (FieldInfo fi in fieldInfos)
                // IsLiteral determines if its value is written at 
                //   compile time and not changeable
                // IsInitOnly determine if the field can be set 
                //   in the body of the constructor
                // for C# a field which is readonly keyword would have both true 
                //   but a const field would have only IsLiteral equal to true
                if (fi.IsLiteral && !fi.IsInitOnly)
                {
                    yield return fi;
                }

            
        }
    }
}
