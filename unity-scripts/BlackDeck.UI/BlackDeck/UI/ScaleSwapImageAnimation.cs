using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ScaleSwapImageAnimation : MonoBehaviour
{
	[SerializeField]
	private Sprite activeImage;

	[SerializeField]
	private Sprite inactiveImage;

	private Image _image;

	private RectTransform _rect;

	private Tween _scaleAnimation;

	private void Awake()
	{
	}

	public void SetActive(float animationTime, float delay, Action onComplete)
	{
	}

	public void SetInactive(float animationTime, float delay, Action onComplete)
	{
	}

	public void SetState(bool state)
	{
	}

	public void SetActive()
	{
	}

	public void SetInactive()
	{
	}

	private void Animation(float animationTime, float delay, Action action, float startScale, float finishScale, Action onComplete)
	{
	}

	public void ResetElement()
	{
	}
}
