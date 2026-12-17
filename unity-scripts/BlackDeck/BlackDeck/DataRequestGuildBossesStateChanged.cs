using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildBossesStateChanged : BaseRequest<DataRequestGuildBossesStateChanged, DataResultGuildBossesStateChanged>
{
	public IReadOnlyList<(ConfigEnums.GuildBossType type, int revision, bool isActive, List<(ConfigEnums.GuildBossDifficulty, bool)> kills)> BossesState;

	[JsonConstructor]
	public DataRequestGuildBossesStateChanged()
	{
	}

	public DataRequestGuildBossesStateChanged(IReadOnlyList<(ConfigEnums.GuildBossType type, int revision, bool isActive, List<(ConfigEnums.GuildBossDifficulty, bool)> kills)> bossesState)
	{
	}
}
