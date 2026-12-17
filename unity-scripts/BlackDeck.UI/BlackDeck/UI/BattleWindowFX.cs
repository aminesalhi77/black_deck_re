using System;
using System.Collections.Generic;

namespace BlackDeck.UI;

public class BattleWindowFX : IBattleWindowFX
{
	private float _scale;

	private readonly Dictionary<IBattleCardUI, CardDamageEffectsUI> _uiDamageFxByCard;

	private readonly Dictionary<IBattleCardUI, CardEffectsUI> _fxByCard;

	private readonly List<CardEffectsUI> _animationFxEffects;

	public BattleWindowFields Fields { private get; set; }

	public void ResetElement()
	{
	}

	public void SetScale(float scale)
	{
	}

	private CardEffectsUI GetEffect(IBattleCardUI card, bool create = false, bool isFront = false)
	{
		return null;
	}

	private CardEffectsUI CreateEffect(bool isFront = false)
	{
		return null;
	}

	private CardDamageEffectsUI GetUIDamageEffect(IBattleCardUI card)
	{
		return null;
	}

	public void ShowDamageBubble(IBattleCardUI cardUI, BigNumber damage, BattleCardUIDamageEffectType type)
	{
	}

	public void HideDamageBubble(IBattleCardUI cardUI)
	{
	}

	public void PlayFX(IBattleCardUI cardUI, ConfigEnums.CardParticleEffectsType type, bool isFrontFx, Action callback)
	{
	}

	public void PlayFX(IBattleCardUI cardUI, ConfigEnums.CardCanvasEffectsType type)
	{
	}

	public void PlayFX(IBattleCardUI cardUI, ConfigEnums.CardAnimationEffectsType type, Action? callback = null, Action? animationCallback = null)
	{
	}

	public void StopFX(IBattleCardUI cardUI, ConfigEnums.CardCanvasEffectsType type)
	{
	}

	public void UpdateOrder(IBattleCardUI cardUI, ConfigEnums.CardOrderEffectsType order)
	{
	}

	public void SetState(bool state, IBattleCardUI cardUI)
	{
	}
}
