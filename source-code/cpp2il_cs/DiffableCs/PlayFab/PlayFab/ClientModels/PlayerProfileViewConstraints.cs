namespace PlayFab.ClientModels;

public class PlayerProfileViewConstraints : PlayFabBaseModel
{
	public bool ShowAvatarUrl; //Field offset: 0x10
	public bool ShowBannedUntil; //Field offset: 0x11
	public bool ShowCampaignAttributions; //Field offset: 0x12
	public bool ShowContactEmailAddresses; //Field offset: 0x13
	public bool ShowCreated; //Field offset: 0x14
	public bool ShowDisplayName; //Field offset: 0x15
	public bool ShowExperimentVariants; //Field offset: 0x16
	public bool ShowLastLogin; //Field offset: 0x17
	public bool ShowLinkedAccounts; //Field offset: 0x18
	public bool ShowLocations; //Field offset: 0x19
	public bool ShowMemberships; //Field offset: 0x1A
	public bool ShowOrigination; //Field offset: 0x1B
	public bool ShowPushNotificationRegistrations; //Field offset: 0x1C
	public bool ShowStatistics; //Field offset: 0x1D
	public bool ShowTags; //Field offset: 0x1E
	public bool ShowTotalValueToDateInUsd; //Field offset: 0x1F
	public bool ShowValuesToDate; //Field offset: 0x20

	public PlayerProfileViewConstraints() { }

}

