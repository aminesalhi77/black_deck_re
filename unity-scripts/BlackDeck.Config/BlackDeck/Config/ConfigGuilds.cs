using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuilds", menuName = "ScriptableObject/Guilds/ConfigGuilds", order = 103)]
public class ConfigGuilds : BaseConfig, IConfigGuilds, IAutoConfigurable, IConfigServer
{
	[SerializeField]
	[JsonProperty("Roles")]
	internal List<ConfigGuildRole> roles;

	[SerializeField]
	internal int maxGuildMembers;

	[SerializeField]
	internal int createGuildCostGem;

	[SerializeField]
	internal int iconBackCount;

	[SerializeField]
	internal int iconFrontCount;

	[SerializeField]
	internal int nameMaxCharacters;

	[SerializeField]
	internal int nameMixCharacters;

	[SerializeField]
	internal int changeGuildNamePrice;

	[SerializeField]
	internal int descriptionMaxCharacters;

	[SerializeField]
	internal int joinMessageMaxCharacters;

	[SerializeField]
	internal int announcementMaxCharacters;

	[SerializeField]
	internal int chatMaxCharacters;

	[SerializeField]
	internal int announcementCooldown;

	[SerializeField]
	internal int joinRejectBanDuration;

	[SerializeField]
	internal int killBanDuration;

	[SerializeField]
	internal int chatMessageLimit;

	[SerializeField]
	internal int guildSearchLimit;

	[SerializeField]
	internal int guildEditDelay;

	[SerializeField]
	internal int joinRequestTimeout;

	[Header("Fragments Help")]
	[SerializeField]
	internal int fragmentsHelpRequestCooldown;

	[SerializeField]
	internal int fragmentsHelpRequestTimeout;

	[SerializeField]
	internal int fragmentsHelpSpeedUpPrice;

	[SerializeField]
	internal ConfigEnums.ResourceType fragmentsHelpSpeedUpResourceType;

	[Header("Legendary Sunday Event")]
	[SerializeField]
	internal string legendarySundayStartTimeString;

	[SerializeField]
	internal string legendarySundayEndTimeString;

	[SerializeField]
	internal DayOfWeek legendarySundayStartDay;

	[SerializeField]
	internal DayOfWeek legendarySundayEndDay;

	[Header("Guild Donation Limits")]
	[SerializeField]
	internal ConfigGuildDonationLimits configGuildDonationLimits;

	[Header("Guild Shop")]
	[SerializeField]
	internal ConfigGuildShop configGuildShop;

	[SerializeField]
	[Header("Guild Bosses")]
	internal ConfigGuildBosses guildBosses;

	[Header("Guild Level")]
	[SerializeField]
	internal ConfigGuildLevel configGuildLevel;

	[Header("Guild War")]
	[SerializeField]
	internal ConfigGuildWar configGuildWarDefault;

	[SerializeField]
	internal List<ConfigGuildWarShard> configGuildWarShards;

	private Dictionary<GuildRole, List<ConfigEnums.GuildRoleAction>> _rolesDictionary;

	private Dictionary<string, ConfigGuildWarShard> _configGuildWarShardsCache;

	private TimeSpan _legendarySundayStartTime;

	private TimeSpan _legendarySundayEndTime;

	public int MaxGuildMembers => 0;

	public int CreateGuildCostGem => 0;

	public int IconBackCount => 0;

	public int IconFrontCount => 0;

	public int NameMaxCharacters => 0;

	public int NameMinCharacters => 0;

	public int ChangeGuildNamePrice => 0;

	public int DescriptionMaxCharacters => 0;

	public int JoinMessageMaxCharacters => 0;

	public int AnnouncementMaxCharacters => 0;

	public int ChatMaxCharacters => 0;

	public int JoinRejectBanDuration => 0;

	public int AnnouncementCooldown => 0;

	public int KillBanDuration => 0;

	public int ChatMessageLimit => 0;

	public int GuildSearchLimit => 0;

	public int GuildEditDelay => 0;

	public int JoinRequestTimeout => 0;

	public int FragmentsHelpRequestCooldown => 0;

	public int FragmentsHelpSpeedUpPrice => 0;

	public ConfigEnums.ResourceType FragmentsHelpSpeedUpResourceType => ConfigEnums.ResourceType.Experience;

	public int FragmentsHelpRequestTimeout => 0;

	public int FragmentsHelpRequestTimeoutMilliseconds => 0;

	public TimeSpan LegendarySundayStartTime => default;

	public TimeSpan LegendarySundayEndTime => default;

	public DayOfWeek LegendarySundayStartDay => DayOfWeek.Sunday;

	public DayOfWeek LegendarySundayEndDay => DayOfWeek.Sunday;

	public IConfigGuildBosses GuildBosses => null;

	public IConfigGuildLevel ConfigGuildLevel => null;

	public IConfigGuildShop ConfigGuildShop => null;

	public IConfigGuildDonationLimits ConfigGuildDonationLimits => null;

	public IConfigGuildWar ConfigGuildWarDefault => null;

	public IConfigGuildWar GetConfigGuildWar(string shard)
	{
		return null;
	}

	public bool IsGuildWarShardDisable(string shard)
	{
		return false;
	}

	public bool CheckRoleAction(GuildRole role, ConfigEnums.GuildRoleAction roleAction)
	{
		return false;
	}

	public bool IsLegendarySundayDay(DayOfWeek currentDay)
	{
		return false;
	}

	private ConfigGuildWarShard GetConfigGuildWarShard(string shard)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}

	public JToken GetServerJson()
	{
		return null;
	}

	private JObject GetConfigGuildWarObject(ConfigGuildWar configGuildWar)
	{
		return null;
	}
}
