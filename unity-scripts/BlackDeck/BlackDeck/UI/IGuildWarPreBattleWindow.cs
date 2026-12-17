namespace BlackDeck.UI;

public interface IGuildWarPreBattleWindow
{
	bool IsMatchingChampion(string championId, int position);

	void UpdateEnemyDeck(NetworkGuildWarChampion championDefender);
}
