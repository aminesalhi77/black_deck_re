using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleWindowLogic : IBattleWindowLogic
{
	private Tween _deckTweenAlly;

	private Tween _deckTweenEnemy;

	private Tween _deckBackgroundFadeAlly;

	private Tween _deckBackgroundFadeEnemy;

	private Tween _cardsPositionFadeAlly;

	private Tween _cardsPositionFadeEnemy;

	private Tween _enemyPanelTween;

	private static Tween _tweenAutoplay;

	private static Tween _tweenAutoplayLight;

	private static Tween _tweenX2;

	private static Tween _tweenX2Light;

	public BattleWindowFields Fields { private get; set; }

	public BattleWindowAnimation Animation { private get; set; }

	public BattleWindowFX FX { private get; set; }

	public void ResetElement()
	{
	}

	public void UpdateTextBarByTurn(ConfigEnums.BattleTeamType currentTeamTurnFirst, ConfigEnums.BattleTeamType currentTeamTurnSecond)
	{
	}

	public void UpdateDeckCardCount(int count, ConfigEnums.BattleTeamType team)
	{
	}

	public void SetCardOrderDefault(IBattleCardUI cardUI, ConfigEnums.BattleTeamType teamType)
	{
	}

	public void SetCardOrderOverhead(IBattleCardUI cardUI)
	{
	}

	public void GiveStealthCard(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault)
	{
	}

	public void GiveCard(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault, ConfigEnums.BattleTeamType cardTeamType, Action onStart = null, Action onFinish = null)
	{
	}

	public void SetBackgroundFade(ConfigEnums.BattleTeamType team)
	{
	}

	public void DisableBackgroundFade()
	{
	}

	public void ShowCardsPosition(ConfigEnums.BattleTeamType team, Action action)
	{
	}

	public void HideCardsPosition(ConfigEnums.BattleTeamType team, Action action)
	{
	}

	public void SetBackground(string spriteName)
	{
	}

	private void StopTween(Tween tween)
	{
	}

	public void ShowEnemyArenaUser(IDataModelArenaPlayer arenaPlayer)
	{
	}

	public void SetupAutoplayDefault()
	{
	}

	public void SetupAutoplayBlock()
	{
	}

	public void ShowAutoplay(bool animation)
	{
	}

	public void ShowXSpeed(bool animation)
	{
	}

	public void HideAutoplay(bool animation)
	{
	}

	public void HideXSpeed(bool animation)
	{
	}

	private void Show(ref Tween tween, Image image, Transform rectTransform, ref Tween tweenLight, CanvasGroup light, bool animation)
	{
	}

	private void Hide(ref Tween tween, Image image, Transform rectTransform, ref Tween tweenLight, CanvasGroup light, bool animation)
	{
	}

	private void StopLight(ref Tween tween, ref Tween tweenLight)
	{
	}

	public void GiveCardGods(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault, ConfigEnums.BattleTeamType cardTeamType, Action onStart = null, Action onFinish = null)
	{
	}

	public void GiveCardGuildBoss(Vector3 startPosition, IBattleCardUI cardUI, Action onStart, Action onFinish)
	{
	}
}
