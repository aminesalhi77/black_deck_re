using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

public interface IBattleWindowFields
{
	IReadOnlyList<IRectTransformArray> EnemiesCardsPosition { get; }

	IReadOnlyList<IRectTransformArray> AlliesCardsPosition { get; }

	GameObject EnemyDeck { get; }

	GameObject TowerBarObject { get; }

	ITowerBattleBarUI TowerBarUI { get; }

	ITowerBattleCheckpointUI TowerBattleCheckpointUI { get; }

	RectTransform GuildBossRect { get; }

	RectTransform EnemyAltarRect { get; }

	RectTransform AllyAltarRect { get; }

	RectTransform DeckPosition(ConfigEnums.BattleTeamType teamType);

	void SetBarText(string text);

	void SetBattleSpeedText(int speed);

	UniTask ShowLuckAnimation(ConfigEnums.BattleTeamType teamType, CancellationToken token);

	void ResetLuckAnimation();

	RectTransform TransformCard(ConfigEnums.BattleTeamType teamType);

	void HideRedealButton();

	void SetStateLeaveButtonCanvas(bool state);

	void SetStateMainButtons(bool state);

	void SetAutoplayButton(bool state);

	void StartZoomAnimation();

	void UpdateGuildBossProgressChests(IConfigGuildBossReward rewardConfig, long score);

	void SetEnemyAltarHp(int value, int maxValue);

	void SetAllyAltarHp(int value, int maxValue);

	void UpdateEnemyAltarHp(int value, int maxValue);

	void UpdateAllyAltarHp(int value, int maxValue);
}
