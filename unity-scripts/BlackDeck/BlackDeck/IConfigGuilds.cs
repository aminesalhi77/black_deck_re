using System;

namespace BlackDeck;

public interface IConfigGuilds
{
	int MaxGuildMembers { get; }

	int CreateGuildCostGem { get; }

	int IconBackCount { get; }

	int IconFrontCount { get; }

	int NameMaxCharacters { get; }

	int NameMinCharacters { get; }

	int ChangeGuildNamePrice { get; }

	int DescriptionMaxCharacters { get; }

	int JoinMessageMaxCharacters { get; }

	int AnnouncementMaxCharacters { get; }

	int ChatMaxCharacters { get; }

	int AnnouncementCooldown { get; }

	int JoinRejectBanDuration { get; }

	int KillBanDuration { get; }

	int ChatMessageLimit { get; }

	int GuildSearchLimit { get; }

	int GuildEditDelay { get; }

	int JoinRequestTimeout { get; }

	int FragmentsHelpRequestCooldown { get; }

	int FragmentsHelpSpeedUpPrice { get; }

	ConfigEnums.ResourceType FragmentsHelpSpeedUpResourceType { get; }

	int FragmentsHelpRequestTimeout { get; }

	int FragmentsHelpRequestTimeoutMilliseconds { get; }

	TimeSpan LegendarySundayStartTime { get; }

	TimeSpan LegendarySundayEndTime { get; }

	DayOfWeek LegendarySundayStartDay { get; }

	DayOfWeek LegendarySundayEndDay { get; }

	IConfigGuildLevel ConfigGuildLevel { get; }

	IConfigGuildShop ConfigGuildShop { get; }

	IConfigGuildDonationLimits ConfigGuildDonationLimits { get; }

	IConfigGuildBosses GuildBosses { get; }

	IConfigGuildWar ConfigGuildWarDefault { get; }

	bool CheckRoleAction(GuildRole role, ConfigEnums.GuildRoleAction roleAction);

	bool IsLegendarySundayDay(DayOfWeek currentDay);

	IConfigGuildWar GetConfigGuildWar(string shard);

	bool IsGuildWarShardDisable(string shard);
}
