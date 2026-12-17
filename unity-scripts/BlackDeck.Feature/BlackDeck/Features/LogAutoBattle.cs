using System.Collections.Generic;

namespace BlackDeck.Features;

public class LogAutoBattle : ILogAutoBattle
{
	public ConfigEnums.GameMode GameMode { get; }

	public long GuildBossDamage { get; }

	public ConfigEnums.GuildBossDifficulty GuildBossDifficulty { get; }

	public int BattleResult { get; }

	public int AllTurnNumber { get; }

	public int StartPlayerDecPower { get; }

	public int StartEnemyDecPower { get; }

	public int EndPlayerDecPower { get; }

	public int EndEnemyDecPower { get; }

	public Dictionary<string, object> Log { get; }

	public LogAutoBattle(ConfigEnums.GameMode gameMode, IBattleLogics battleLogics)
	{
	}

	public string GetAnalyticsLog()
	{
		return null;
	}
}
