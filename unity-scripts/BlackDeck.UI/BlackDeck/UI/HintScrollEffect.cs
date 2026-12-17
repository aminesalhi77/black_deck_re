using DG.Tweening;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace BlackDeck.UI;

public class HintScrollEffect : BaseElement
{
	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private ScrollSnapBase scrollSnap;

	[SerializeField]
	private RectTransform fingerTransform;

	[SerializeField]
	private CanvasGroup fingerCanvasGroup;

	private Sequence _hintTween;

	private bool _isNotEndDrag;

	public bool IsHint { get; set; }

	public bool IsLeft { get; set; }

	public override void ResetElement()
	{
	}

	private void LateUpdate()
	{
	}

	private void SetHintEffect()
	{
	}

	private void ResetHintEffect(bool isCheckPosition)
	{
	}

	private void ResetScrollSnap()
	{
	}
}
