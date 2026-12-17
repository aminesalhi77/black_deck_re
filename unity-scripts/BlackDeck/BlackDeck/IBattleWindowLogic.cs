using System;
using UnityEngine;

namespace BlackDeck;

public interface IBattleWindowLogic
{
	void UpdateTextBarByTurn(ConfigEnums.BattleTeamType currentTeamTurnFirst, ConfigEnums.BattleTeamType currentTeamTurnSecond);

	void UpdateDeckCardCount(int count, ConfigEnums.BattleTeamType team);

	void GiveStealthCard(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault);

	void GiveCard(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault, ConfigEnums.BattleTeamType cardTeamType, Action onStart = null, Action onFinish = null);

	void GiveCardGods(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault, ConfigEnums.BattleTeamType cardTeamType, Action onStart = null, Action onFinish = null);

	void DisableBackgroundFade();

	void ShowCardsPosition(ConfigEnums.BattleTeamType team, Action action);

	void HideCardsPosition(ConfigEnums.BattleTeamType team, Action action);

	void SetBackground(string spriteName);

	void ShowEnemyArenaUser(IDataModelArenaPlayer arenaPlayer);

	void SetupAutoplayDefault();

	void SetupAutoplayBlock();

	void ShowAutoplay(bool animation);

	void ShowXSpeed(bool animation);

	void HideAutoplay(bool animation);

	void HideXSpeed(bool animation);

	void GiveCardGuildBoss(Vector3 startPosition, IBattleCardUI cardUI, Action onStart, Action onFinish);
}
