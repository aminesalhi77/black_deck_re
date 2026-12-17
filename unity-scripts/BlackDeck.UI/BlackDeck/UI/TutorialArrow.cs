using System;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class TutorialArrow : PoolElement
{
	[SerializeField]
	private Canvas canvas;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private RectTransform arrowRect;

	private int _order;

	private Sequence _arrowAnimation;

	private Tween _tween;

	public void Setup(Camera mainCamera, RectTransform main, RectTransform targetTransform, IConfigTutorialItem item, int order, Vector3 scale)
	{
	}

	private void SetPosition(Camera mainCamera, RectTransform tutorialRect, RectTransform targetRect, IConfigTutorialItem item)
	{
	}

	public void Show(float duration, Action action)
	{
	}

	private void StopTween()
	{
	}
}
