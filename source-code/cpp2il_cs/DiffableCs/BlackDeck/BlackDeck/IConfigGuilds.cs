namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuilds
{

	public int AnnouncementCooldown
	{
		 get { } //Length: 0
	}

	public int AnnouncementMaxCharacters
	{
		 get { } //Length: 0
	}

	public int ChangeGuildNamePrice
	{
		 get { } //Length: 0
	}

	public int ChatMaxCharacters
	{
		 get { } //Length: 0
	}

	public int ChatMessageLimit
	{
		 get { } //Length: 0
	}

	public IConfigGuildDonationLimits ConfigGuildDonationLimits
	{
		 get { } //Length: 0
	}

	public IConfigGuildLevel ConfigGuildLevel
	{
		 get { } //Length: 0
	}

	public IConfigGuildShop ConfigGuildShop
	{
		 get { } //Length: 0
	}

	public IConfigGuildWar ConfigGuildWarDefault
	{
		 get { } //Length: 0
	}

	public int CreateGuildCostGem
	{
		 get { } //Length: 0
	}

	public int DescriptionMaxCharacters
	{
		 get { } //Length: 0
	}

	public int FragmentsHelpRequestCooldown
	{
		 get { } //Length: 0
	}

	public int FragmentsHelpRequestTimeout
	{
		 get { } //Length: 0
	}

	public int FragmentsHelpRequestTimeoutMilliseconds
	{
		 get { } //Length: 0
	}

	public int FragmentsHelpSpeedUpPrice
	{
		 get { } //Length: 0
	}

	public ResourceType FragmentsHelpSpeedUpResourceType
	{
		 get { } //Length: 0
	}

	public IConfigGuildBosses GuildBosses
	{
		 get { } //Length: 0
	}

	public int GuildEditDelay
	{
		 get { } //Length: 0
	}

	public int GuildSearchLimit
	{
		 get { } //Length: 0
	}

	public int IconBackCount
	{
		 get { } //Length: 0
	}

	public int IconFrontCount
	{
		 get { } //Length: 0
	}

	public int JoinMessageMaxCharacters
	{
		 get { } //Length: 0
	}

	public int JoinRejectBanDuration
	{
		 get { } //Length: 0
	}

	public int JoinRequestTimeout
	{
		 get { } //Length: 0
	}

	public int KillBanDuration
	{
		 get { } //Length: 0
	}

	public DayOfWeek LegendarySundayEndDay
	{
		 get { } //Length: 0
	}

	public TimeSpan LegendarySundayEndTime
	{
		 get { } //Length: 0
	}

	public DayOfWeek LegendarySundayStartDay
	{
		 get { } //Length: 0
	}

	public TimeSpan LegendarySundayStartTime
	{
		 get { } //Length: 0
	}

	public int MaxGuildMembers
	{
		 get { } //Length: 0
	}

	public int NameMaxCharacters
	{
		 get { } //Length: 0
	}

	public int NameMinCharacters
	{
		 get { } //Length: 0
	}

	public bool CheckRoleAction(GuildRole role, GuildRoleAction roleAction) { }

	public int get_AnnouncementCooldown() { }

	public int get_AnnouncementMaxCharacters() { }

	public int get_ChangeGuildNamePrice() { }

	public int get_ChatMaxCharacters() { }

	public int get_ChatMessageLimit() { }

	public IConfigGuildDonationLimits get_ConfigGuildDonationLimits() { }

	public IConfigGuildLevel get_ConfigGuildLevel() { }

	public IConfigGuildShop get_ConfigGuildShop() { }

	public IConfigGuildWar get_ConfigGuildWarDefault() { }

	public int get_CreateGuildCostGem() { }

	public int get_DescriptionMaxCharacters() { }

	public int get_FragmentsHelpRequestCooldown() { }

	public int get_FragmentsHelpRequestTimeout() { }

	public int get_FragmentsHelpRequestTimeoutMilliseconds() { }

	public int get_FragmentsHelpSpeedUpPrice() { }

	public ResourceType get_FragmentsHelpSpeedUpResourceType() { }

	public IConfigGuildBosses get_GuildBosses() { }

	public int get_GuildEditDelay() { }

	public int get_GuildSearchLimit() { }

	public int get_IconBackCount() { }

	public int get_IconFrontCount() { }

	public int get_JoinMessageMaxCharacters() { }

	public int get_JoinRejectBanDuration() { }

	public int get_JoinRequestTimeout() { }

	public int get_KillBanDuration() { }

	public DayOfWeek get_LegendarySundayEndDay() { }

	public TimeSpan get_LegendarySundayEndTime() { }

	public DayOfWeek get_LegendarySundayStartDay() { }

	public TimeSpan get_LegendarySundayStartTime() { }

	public int get_MaxGuildMembers() { }

	public int get_NameMaxCharacters() { }

	public int get_NameMinCharacters() { }

	public IConfigGuildWar GetConfigGuildWar(string shard) { }

	public bool IsGuildWarShardDisable(string shard) { }

	public bool IsLegendarySundayDay(DayOfWeek currentDay) { }

}

