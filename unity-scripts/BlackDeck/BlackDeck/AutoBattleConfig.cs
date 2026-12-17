using System.Collections.Generic;

namespace BlackDeck;

public struct AutoBattleConfig
{
	public bool isUi;

	public ConfigEnums.GameMode gameMode;

	public IConfigGuildBoss guildBoss;

	public IConfigGuildBossDifficulty guildBossDifficulty;

	public IEnumerable<IDataModelCard> playerCards;

	public IEnumerable<IDataModelCard> enemiesCards;
}
