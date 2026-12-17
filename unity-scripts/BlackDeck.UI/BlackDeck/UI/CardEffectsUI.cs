using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

[RequireComponent(typeof(CanvasGroup))]
public class CardEffectsUI : PoolElement
{
	private readonly Dictionary<ConfigEnums.CardParticleEffectsType, ParticlePlay> _particleByEnum;

	private readonly Dictionary<ConfigEnums.CardCanvasEffectsType, CanvasGroup> _canvasByEnum;

	private readonly Dictionary<ConfigEnums.CardCanvasEffectsType, RectTransform> _canvasRectByEnum;

	private readonly Dictionary<ConfigEnums.CardAnimationEffectsType, BattleAnimationEffect> _cardAnimationByEnum;

	private readonly List<CardEffectUIData> _data;

	private const float StateSwitchTime = 0.25f;

	private CanvasGroup _mainCanvasGroup;

	private Tween _showTween;

	private bool IsShow { get; set; }

	public bool IsInPool { get; private set; }

	public override void OnCreate()
	{
	}

	private void Setup(ConfigEnums.CardParticleEffectsType type)
	{
	}

	private void Setup(ConfigEnums.CardCanvasEffectsType type)
	{
	}

	private void Setup(ConfigEnums.CardAnimationEffectsType type)
	{
	}

	private CardEffectUIData? GetFXData(ConfigEnums.CardParticleEffectsType type)
	{
		return null;
	}

	private CardEffectUIData? GetFXData(ConfigEnums.CardCanvasEffectsType type)
	{
		return null;
	}

	private CardEffectUIData? GetFXData(ConfigEnums.CardAnimationEffectsType type)
	{
		return null;
	}

	private void Play(RectTransform target, Action? callback = null, Action? animationCallback = null)
	{
	}

	public void Play(ConfigEnums.CardParticleEffectsType type, RectTransform target, Action? callback)
	{
	}

	public void Play(ConfigEnums.CardCanvasEffectsType type, RectTransform target)
	{
	}

	public void Play(ConfigEnums.CardAnimationEffectsType type, RectTransform target, Action? callback, Action? animationCallback)
	{
	}

	public void Stop(ConfigEnums.CardCanvasEffectsType type)
	{
	}

	public void StopAll()
	{
	}

	private void Release(CardEffectUIData data)
	{
	}

	private void UpdateState()
	{
	}

	private void ToFollowUp(CardEffectUIData data, RectTransform target)
	{
	}

	private void StopFollowing(CardEffectUIData data)
	{
	}

	public void Show()
	{
	}

	public void Hide()
	{
	}

	private void StopShow()
	{
	}

	private void ResetShow()
	{
	}

	public override void ResetElement()
	{
	}

	public override void OnReturnToPool()
	{
	}

	public override void OnGetInPool()
	{
	}
}
