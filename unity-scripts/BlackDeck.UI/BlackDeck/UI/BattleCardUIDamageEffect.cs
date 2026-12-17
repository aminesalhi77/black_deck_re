using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

[Serializable]
public class BattleCardUIDamageEffect : BaseElement
{
	[SerializeField]
	private BattleCardUIDamageEffectType type;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private TMP_Text text;

	private Tween _tweenScale;

	private Tween _tweenAlpha;

	private Action? _tweenCallback;

	private Vector3 _defaultScale;

	private RectTransform? _targetRect;

	public BattleCardUIDamageEffectType Type => BattleCardUIDamageEffectType.None;

	public void Setup(RectTransform target, BigNumber damage, Action callback)
	{
	}

	public override void ResetElement()
	{
	}

	private void ResetTween()
	{
	}

	private void TweenCallback()
	{
	}

	private void UpdateState()
	{
	}
}
