using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class HighlightAnimation : BaseElement
{
	[SerializeField]
	private Transform startPosition;

	[SerializeField]
	private Transform endPosition;

	[SerializeField]
	private Transform highlight;

	[SerializeField]
	private CanvasGroup highlightCanvasGroup;

	[SerializeField]
	private float maxPositionFade;

	[SerializeField]
	private float startFade;

	[SerializeField]
	private float maxFade;

	[SerializeField]
	private float endFade;

	[SerializeField]
	private float duration;

	[SerializeField]
	private float delay;

	private Tween _moveTween;

	private Tween _fadeTween;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void StartAnimation()
	{
	}

	private void EndFadeAnimation()
	{
	}

	private void ResetAnimation()
	{
	}
}
