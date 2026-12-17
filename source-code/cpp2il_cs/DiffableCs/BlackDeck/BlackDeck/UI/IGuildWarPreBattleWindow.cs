namespace BlackDeck.UI;

[NullableContext(1)]
public interface IGuildWarPreBattleWindow
{

	public bool IsMatchingChampion(string championId, int position) { }

	public void UpdateEnemyDeck(NetworkGuildWarChampion championDefender) { }

}

