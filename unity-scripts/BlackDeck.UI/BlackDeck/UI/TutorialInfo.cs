using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TutorialInfo : PoolElement
{
	public const int DEFAULT_FONT_SIZE = 56;

	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private Canvas canvas;

	[SerializeField]
	private CanvasGroup canvasGroup;

	private int _order;

	private Tween _tween;

	private IConfigTutorialItem _item;

	private RectTransform _main;

	private RectTransform _targetTransform;

	private Vector3 _scale;

	public void Setup(Camera activeCamera, RectTransform tutorialRect, IConfigTutorialStep configStep, TutorialItem uiItem, IConfigTutorialItem configItem, int order)
	{
	}

	public void Setup(RectTransform tutorialRect, IConfigTutorialStep configStep, int order)
	{
	}

	private void SetPosition(Camera mainCamera, RectTransform tutorialRect, RectTransform targetRect, IConfigTutorialItem configItem)
	{
	}

	public void Show(float duration, Action action)
	{
	}

	private void StopTween()
	{
	}
}
