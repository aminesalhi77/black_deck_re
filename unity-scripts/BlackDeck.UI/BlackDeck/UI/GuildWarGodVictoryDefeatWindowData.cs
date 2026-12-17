using System.Collections.Generic;

namespace BlackDeck.UI;

public class GuildWarGodVictoryDefeatWindowData : VictoryDefeatWindowData
{
	public string WarId { get; }

	public IReadOnlyList<IDeckCard> EnemyDeckCards { get; }

	public int AltarTotalDamage { get; }

	public int EnemyAltarStartHp { get; }

	public int ReceivedPoints { get; }

	public GuildWarGodVictoryDefeatWindowData(bool isVictory, string warId, IReadOnlyList<IDeckCard> enemyDeckCards, int altarTotalDamage, int receivedPoints, int enemyAltarStartHp)
	{
	}
}
