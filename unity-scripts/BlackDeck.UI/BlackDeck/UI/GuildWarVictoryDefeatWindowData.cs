using System.Collections.Generic;

namespace BlackDeck.UI;

public class GuildWarVictoryDefeatWindowData : VictoryDefeatWindowData
{
	public string WarId;

	public List<IDeckCard> EnemyDeckCards { get; }

	public GuildWarVictoryDefeatWindowData(bool isVictory, string warId, List<IDeckCard> enemyDeckCards, Dictionary<string, ICardLevelProgress> cardProgresses)
	{
	}
}
