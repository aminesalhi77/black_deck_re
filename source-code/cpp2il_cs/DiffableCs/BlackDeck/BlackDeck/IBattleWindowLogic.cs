namespace BlackDeck;

[NullableContext(1)]
public interface IBattleWindowLogic
{

	public void DisableBackgroundFade() { }

	public void GiveCard(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault, BattleTeamType cardTeamType, Action onStart = null, Action onFinish = null) { }

	public void GiveCardGods(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault, BattleTeamType cardTeamType, Action onStart = null, Action onFinish = null) { }

	public void GiveCardGuildBoss(Vector3 startPosition, IBattleCardUI cardUI, Action onStart, Action onFinish) { }

	public void GiveStealthCard(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault) { }

	public void HideAutoplay(bool animation) { }

	public void HideCardsPosition(BattleTeamType team, Action action) { }

	public void HideXSpeed(bool animation) { }

	public void SetBackground(string spriteName) { }

	public void SetupAutoplayBlock() { }

	public void SetupAutoplayDefault() { }

	public void ShowAutoplay(bool animation) { }

	public void ShowCardsPosition(BattleTeamType team, Action action) { }

	public void ShowEnemyArenaUser(IDataModelArenaPlayer arenaPlayer) { }

	public void ShowXSpeed(bool animation) { }

	public void UpdateDeckCardCount(int count, BattleTeamType team) { }

	public void UpdateTextBarByTurn(BattleTeamType currentTeamTurnFirst, BattleTeamType currentTeamTurnSecond) { }

}

