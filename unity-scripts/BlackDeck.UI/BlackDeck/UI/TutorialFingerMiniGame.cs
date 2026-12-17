using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class TutorialFingerMiniGame : PoolElement
{
	[SerializeField]
	private RectTransform _rootImage;

	[SerializeField]
	private CanvasGroup _canvasGroupImage;

	private Tween _animation;

	private Tween _animationFade;

	private Vector3 _startRootImageLocalPosition;

	private float _startGroupImageAlpha;

	private const float DURATION = 0.7f;

	public override void OnCreate()
	{
	}

	public void Setup(ITutorialDataMiniGame target)
	{
	}

	public override void ResetElement()
	{
	}

	public void Show()
	{
	}

	private void Hide()
	{
	}

	private void PlayAnim()
	{
	}
}
