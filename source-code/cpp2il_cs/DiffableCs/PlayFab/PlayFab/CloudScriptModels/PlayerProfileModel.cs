namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class PlayerProfileModel : PlayFabBaseModel
{
	public List<AdCampaignAttributionModel> AdCampaignAttributions; //Field offset: 0x10
	public string AvatarUrl; //Field offset: 0x18
	public Nullable<DateTime> BannedUntil; //Field offset: 0x20
	public List<ContactEmailInfoModel> ContactEmailAddresses; //Field offset: 0x30
	public Nullable<DateTime> Created; //Field offset: 0x38
	public string DisplayName; //Field offset: 0x48
	public List<String> ExperimentVariants; //Field offset: 0x50
	public Nullable<DateTime> LastLogin; //Field offset: 0x58
	public List<LinkedPlatformAccountModel> LinkedAccounts; //Field offset: 0x68
	public List<LocationModel> Locations; //Field offset: 0x70
	public List<MembershipModel> Memberships; //Field offset: 0x78
	public Nullable<LoginIdentityProvider> Origination; //Field offset: 0x80
	public string PlayerId; //Field offset: 0x88
	public string PublisherId; //Field offset: 0x90
	public List<PushNotificationRegistrationModel> PushNotificationRegistrations; //Field offset: 0x98
	public List<StatisticModel> Statistics; //Field offset: 0xA0
	public List<TagModel> Tags; //Field offset: 0xA8
	public string TitleId; //Field offset: 0xB0
	public Nullable<UInt32> TotalValueToDateInUSD; //Field offset: 0xB8
	public List<ValueToDateModel> ValuesToDate; //Field offset: 0xC0

	public PlayerProfileModel() { }

}

