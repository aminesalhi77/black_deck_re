using System.Collections.Generic;

namespace BlackDeck;

public interface ILogAutoBattle
{
	ConfigEnums.GameMode GameMode { get; }

	long GuildBossDamage { get; }

	ConfigEnums.GuildBossDifficulty GuildBossDifficulty { get; }

	int BattleResult { get; }

	int AllTurnNumber { get; }

	int StartPlayerDecPower { get; }

	int StartEnemyDecPower { get; }

	int EndPlayerDecPower { get; }

	int EndEnemyDecPower { get; }

	Dictionary<string, object> Log { get; }

	string GetAnalyticsLog();
}
