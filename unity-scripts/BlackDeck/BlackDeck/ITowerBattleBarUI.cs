namespace BlackDeck;

public interface ITowerBattleBarUI
{
	void SetTowerPanel(int currentFloor, int nextFloor, int unitsCount);

	void OnCardDestroyed();
}
