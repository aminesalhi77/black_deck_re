using System;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class ScaleElement : PoolElement
{
	[SerializeField]
	private RectTransform mainTransform;

	[SerializeField]
	private CanvasGroup canvasGroup;

	private Tween _animTween;

	public override void ResetElement()
	{
	}

	public void SetBlock(bool state)
	{
	}

	public void Show(Action onComplete, bool fast = false)
	{
	}

	public void Hide(Action onComplete, bool fast = false)
	{
	}
}
