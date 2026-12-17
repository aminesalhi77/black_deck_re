namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuilds", menuName = "ScriptableObject/Guilds/ConfigGuilds", order = 103)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigGuilds : BaseConfig, IConfigGuilds, IAutoConfigurable, IConfigServer
{
	[JsonProperty("Roles")]
	[SerializeField]
	internal List<ConfigGuildRole> roles; //Field offset: 0x18
	[SerializeField]
	internal int maxGuildMembers; //Field offset: 0x20
	[SerializeField]
	internal int createGuildCostGem; //Field offset: 0x24
	[SerializeField]
	internal int iconBackCount; //Field offset: 0x28
	[SerializeField]
	internal int iconFrontCount; //Field offset: 0x2C
	[SerializeField]
	internal int nameMaxCharacters; //Field offset: 0x30
	[SerializeField]
	internal int nameMixCharacters; //Field offset: 0x34
	[SerializeField]
	internal int changeGuildNamePrice; //Field offset: 0x38
	[SerializeField]
	internal int descriptionMaxCharacters; //Field offset: 0x3C
	[SerializeField]
	internal int joinMessageMaxCharacters; //Field offset: 0x40
	[SerializeField]
	internal int announcementMaxCharacters; //Field offset: 0x44
	[SerializeField]
	internal int chatMaxCharacters; //Field offset: 0x48
	[SerializeField]
	internal int announcementCooldown; //Field offset: 0x4C
	[SerializeField]
	internal int joinRejectBanDuration; //Field offset: 0x50
	[SerializeField]
	internal int killBanDuration; //Field offset: 0x54
	[SerializeField]
	internal int chatMessageLimit; //Field offset: 0x58
	[SerializeField]
	internal int guildSearchLimit; //Field offset: 0x5C
	[SerializeField]
	internal int guildEditDelay; //Field offset: 0x60
	[SerializeField]
	internal int joinRequestTimeout; //Field offset: 0x64
	[Header("Fragments Help")]
	[SerializeField]
	internal int fragmentsHelpRequestCooldown; //Field offset: 0x68
	[SerializeField]
	internal int fragmentsHelpRequestTimeout; //Field offset: 0x6C
	[SerializeField]
	internal int fragmentsHelpSpeedUpPrice; //Field offset: 0x70
	[SerializeField]
	internal ResourceType fragmentsHelpSpeedUpResourceType; //Field offset: 0x74
	[Header("Legendary Sunday Event")]
	[SerializeField]
	internal string legendarySundayStartTimeString; //Field offset: 0x78
	[SerializeField]
	internal string legendarySundayEndTimeString; //Field offset: 0x80
	[SerializeField]
	internal DayOfWeek legendarySundayStartDay; //Field offset: 0x88
	[SerializeField]
	internal DayOfWeek legendarySundayEndDay; //Field offset: 0x8C
	[Header("Guild Donation Limits")]
	[SerializeField]
	internal ConfigGuildDonationLimits configGuildDonationLimits; //Field offset: 0x90
	[Header("Guild Shop")]
	[SerializeField]
	internal ConfigGuildShop configGuildShop; //Field offset: 0x98
	[Header("Guild Bosses")]
	[SerializeField]
	internal ConfigGuildBosses guildBosses; //Field offset: 0xA0
	[Header("Guild Level")]
	[SerializeField]
	internal ConfigGuildLevel configGuildLevel; //Field offset: 0xA8
	[Header("Guild War")]
	[SerializeField]
	internal ConfigGuildWar configGuildWarDefault; //Field offset: 0xB0
	[SerializeField]
	internal List<ConfigGuildWarShard> configGuildWarShards; //Field offset: 0xB8
	private Dictionary<GuildRole, List`1<GuildRoleAction>> _rolesDictionary; //Field offset: 0xC0
	private Dictionary<String, ConfigGuildWarShard> _configGuildWarShardsCache; //Field offset: 0xC8
	private TimeSpan _legendarySundayStartTime; //Field offset: 0xD0
	private TimeSpan _legendarySundayEndTime; //Field offset: 0xD8

	public override int AnnouncementCooldown
	{
		 get { } //Length: 8
	}

	public override int AnnouncementMaxCharacters
	{
		 get { } //Length: 8
	}

	public override int ChangeGuildNamePrice
	{
		 get { } //Length: 8
	}

	public override int ChatMaxCharacters
	{
		 get { } //Length: 8
	}

	public override int ChatMessageLimit
	{
		 get { } //Length: 8
	}

	public override IConfigGuildDonationLimits ConfigGuildDonationLimits
	{
		 get { } //Length: 8
	}

	public override IConfigGuildLevel ConfigGuildLevel
	{
		 get { } //Length: 8
	}

	public override IConfigGuildShop ConfigGuildShop
	{
		 get { } //Length: 8
	}

	public override IConfigGuildWar ConfigGuildWarDefault
	{
		 get { } //Length: 8
	}

	public override int CreateGuildCostGem
	{
		 get { } //Length: 8
	}

	public override int DescriptionMaxCharacters
	{
		 get { } //Length: 8
	}

	public override int FragmentsHelpRequestCooldown
	{
		 get { } //Length: 8
	}

	public override int FragmentsHelpRequestTimeout
	{
		 get { } //Length: 8
	}

	public override int FragmentsHelpRequestTimeoutMilliseconds
	{
		 get { } //Length: 16
	}

	public override int FragmentsHelpSpeedUpPrice
	{
		 get { } //Length: 8
	}

	public override ResourceType FragmentsHelpSpeedUpResourceType
	{
		 get { } //Length: 8
	}

	public override IConfigGuildBosses GuildBosses
	{
		 get { } //Length: 8
	}

	public override int GuildEditDelay
	{
		 get { } //Length: 8
	}

	public override int GuildSearchLimit
	{
		 get { } //Length: 8
	}

	public override int IconBackCount
	{
		 get { } //Length: 8
	}

	public override int IconFrontCount
	{
		 get { } //Length: 8
	}

	public override int JoinMessageMaxCharacters
	{
		 get { } //Length: 8
	}

	public override int JoinRejectBanDuration
	{
		 get { } //Length: 8
	}

	public override int JoinRequestTimeout
	{
		 get { } //Length: 8
	}

	public override int KillBanDuration
	{
		 get { } //Length: 8
	}

	public override DayOfWeek LegendarySundayEndDay
	{
		 get { } //Length: 8
	}

	public override TimeSpan LegendarySundayEndTime
	{
		 get { } //Length: 156
	}

	public override DayOfWeek LegendarySundayStartDay
	{
		 get { } //Length: 8
	}

	public override TimeSpan LegendarySundayStartTime
	{
		 get { } //Length: 156
	}

	public override int MaxGuildMembers
	{
		 get { } //Length: 8
	}

	public override int NameMaxCharacters
	{
		 get { } //Length: 8
	}

	public override int NameMinCharacters
	{
		 get { } //Length: 8
	}

	public ConfigGuilds() { }

	public override bool CheckRoleAction(GuildRole role, GuildRoleAction roleAction) { }

	public override int get_AnnouncementCooldown() { }

	public override int get_AnnouncementMaxCharacters() { }

	public override int get_ChangeGuildNamePrice() { }

	public override int get_ChatMaxCharacters() { }

	public override int get_ChatMessageLimit() { }

	public override IConfigGuildDonationLimits get_ConfigGuildDonationLimits() { }

	public override IConfigGuildLevel get_ConfigGuildLevel() { }

	public override IConfigGuildShop get_ConfigGuildShop() { }

	public override IConfigGuildWar get_ConfigGuildWarDefault() { }

	public override int get_CreateGuildCostGem() { }

	public override int get_DescriptionMaxCharacters() { }

	public override int get_FragmentsHelpRequestCooldown() { }

	public override int get_FragmentsHelpRequestTimeout() { }

	public override int get_FragmentsHelpRequestTimeoutMilliseconds() { }

	public override int get_FragmentsHelpSpeedUpPrice() { }

	public override ResourceType get_FragmentsHelpSpeedUpResourceType() { }

	public override IConfigGuildBosses get_GuildBosses() { }

	public override int get_GuildEditDelay() { }

	public override int get_GuildSearchLimit() { }

	public override int get_IconBackCount() { }

	public override int get_IconFrontCount() { }

	public override int get_JoinMessageMaxCharacters() { }

	public override int get_JoinRejectBanDuration() { }

	public override int get_JoinRequestTimeout() { }

	public override int get_KillBanDuration() { }

	public override DayOfWeek get_LegendarySundayEndDay() { }

	public override TimeSpan get_LegendarySundayEndTime() { }

	public override DayOfWeek get_LegendarySundayStartDay() { }

	public override TimeSpan get_LegendarySundayStartTime() { }

	public override int get_MaxGuildMembers() { }

	public override int get_NameMaxCharacters() { }

	public override int get_NameMinCharacters() { }

	public override IConfigGuildWar GetConfigGuildWar(string shard) { }

	private JObject GetConfigGuildWarObject(ConfigGuildWar configGuildWar) { }

	private ConfigGuildWarShard GetConfigGuildWarShard(string shard) { }

	public override JToken GetServerJson() { }

	public override bool IsGuildWarShardDisable(string shard) { }

	public override bool IsLegendarySundayDay(DayOfWeek currentDay) { }

	public override void UpdateConfig(bool strict) { }

}

