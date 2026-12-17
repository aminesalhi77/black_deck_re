using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TutorialTooltip : PoolElement
{
	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private Canvas canvas;

	[SerializeField]
	private CanvasGroup canvasGroup;

	private int _order;

	private Tween _scaleTween;

	private Tween _tween;

	public void Setup(RectTransform targetTransform, IConfigTutorialStep step, int order, Vector3 scale)
	{
	}

	public void Show(float duration)
	{
	}

	private void StartScaleAnim()
	{
	}

	private void StopScaleAnim()
	{
	}

	private void StopTween()
	{
	}
}
