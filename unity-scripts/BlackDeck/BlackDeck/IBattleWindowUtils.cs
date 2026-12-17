namespace BlackDeck;

public interface IBattleWindowUtils
{
	void SetPowersInfoDebug(bool isPowersInfoDebug);

	void SetMoveInfoDebug(bool isMoveInfoDebug);

	void ShowBalanceInfoDebug();

	void HideBalanceInfoDebug();

	void ShowTurnBasedDebug();

	void HideTurnBasedDebug();

	void ClearDebug();
}
