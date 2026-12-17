using Newtonsoft.Json;

namespace BlackDeck;

public class DataRequestGuildBossChestClaim : BaseRequest<DataRequestGuildBossChestClaim, DataResultGuildBossChestClaim>
{
	public ConfigEnums.GuildBossType BossType;

	public ConfigEnums.GuildBossDifficulty BossDifficulty;

	public string BossName;

	[JsonConstructor]
	public DataRequestGuildBossChestClaim()
	{
	}

	public DataRequestGuildBossChestClaim(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty bossDifficulty, string bossName)
	{
	}
}
