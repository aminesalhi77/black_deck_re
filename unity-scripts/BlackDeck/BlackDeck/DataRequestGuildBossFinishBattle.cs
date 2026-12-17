using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataRequestGuildBossFinishBattle : BaseRequest<DataRequestGuildBossFinishBattle, DataResultGuildBossFinishBattle>
{
	public ConfigEnums.GuildBossType BossType;

	public ConfigEnums.GuildBossDifficulty BossDifficulty;

	public IReadOnlyDictionary<string, int> AllyCardsCausedDamage;

	public long UserDamage;

	public bool IsWin;
}
