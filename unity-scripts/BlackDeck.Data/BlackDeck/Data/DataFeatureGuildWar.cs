using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureGuildWar : DataFeatureBase
{
	public IGuildWarDayliReward GenerateDailyReward(string warId, string guildId, NetworkGuildWars guildWars, NetworkGuildWarMetadataLeaderboard currentLeague, NetworkGuildWarMetadataLeaderboard previousLeague)
	{
		return null;
	}

	public IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId, NetworkGuildWars? guildWars)
	{
		return null;
	}

	private List<IDataModelItem> GenerateDailyMvpLoot(ConfigEnums.GuildWarLeague league, bool isAttack, int position)
	{
		return null;
	}

	private List<IDataModelItem> GenerateDailyLoot(ConfigEnums.GuildWarLeague league, ConfigEnums.GuildWarReward rewardType)
	{
		return null;
	}

	public Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopDefenders(string warId, string guildId, NetworkGuildWars guildWars)
	{
		return null;
	}

	public Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopAttackers(string warId, string guildId, NetworkGuildWars guildWars)
	{
		return null;
	}

	public (int, int) GetGuildWarScore(string warId, string guildId, NetworkGuildWars guildWars)
	{
		return default;
	}

	public IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId, NetworkGuildWars guildWars)
	{
		return null;
	}

	public NetworkGuildWarChampion GetChampion(string warId, string userId, NetworkGuildWars guildWars)
	{
		return null;
	}
}
