using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildBossOpenDifficultyChanged : BaseRequest<DataRequestGuildBossOpenDifficultyChanged, DataResultGuildBossOpenDifficultyChanged>
{
	public ConfigEnums.GuildBossType BossType;

	public ConfigEnums.GuildBossDifficulty OpenDifficulty;

	[JsonConstructor]
	public DataRequestGuildBossOpenDifficultyChanged()
	{
	}

	public DataRequestGuildBossOpenDifficultyChanged(ConfigEnums.GuildBossDifficulty openDifficulty, ConfigEnums.GuildBossType bossType)
	{
	}
}
