using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackDeck.UI;

public class TwoPageSwapScroll : BaseElement
{
	[CompilerGenerated]
	private Action<int> m_OnPageChanged;

	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private RectTransform page1Pos;

	[SerializeField]
	private RectTransform page2Pos;

	[SerializeField]
	private RectTransform buttonPage1Transform;

	[SerializeField]
	private RectTransform buttonPage2Transform;

	[SerializeField]
	private CanvasGroup buttonPage1CanvasGroup;

	[SerializeField]
	private CanvasGroup buttonPage2CanvasGroup;

	[SerializeField]
	private RectTransform windowRect;

	[SerializeField]
	[Space]
	private float swipeDeltaThreshold;

	[SerializeField]
	private float buttonAnimHideTime;

	[SerializeField]
	private float buttonAnimBounceTime;

	[SerializeField]
	private float buttonAnimDelay;

	private Tween _page1Button;

	private Tween _buttonPage1Anim;

	private Tween _page2Button;

	private Tween _buttonPage2Anim;

	private Vector2 _page1Pos;

	private Vector2 _page2Pos;

	private Vector2 _startContentPosition;

	private Vector2 _startTouchPosition;

	private int _swipeAvailable;

	private readonly Vector2[] _touchPositions;

	private readonly Vector3 _closeButtonScale;

	private Tween _contentTween;

	private bool _isActive;

	public RectTransform Content => null;

	public event Action<int> OnPageChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	public void SetActive(bool isActive)
	{
	}

	public void SetPage1()
	{
	}

	public void SetPage2()
	{
	}

	public void SetPage1Anim()
	{
	}

	public void SetPage2Anim()
	{
	}

	public void StartButtonPage1Anim()
	{
	}

	public void StopButtonPage1Anim()
	{
	}

	public void ButtonPage1Show(bool anim, Action onComplete)
	{
	}

	public void ButtonPage1Hide(bool anim, Action onComplete)
	{
	}

	public void StartButtonPage2Anim()
	{
	}

	public void StopButtonPage2Anim()
	{
	}

	public void ButtonPage2Show(bool anim, Action onComplete)
	{
	}

	public void ButtonPage2Hide(bool anim, Action onComplete)
	{
	}

	public void ResetDrag(BaseEventData data)
	{
	}

	public void InitializeDrag(BaseEventData data)
	{
	}

	public void BeginDrag(BaseEventData data)
	{
	}

	public void Drag(BaseEventData data)
	{
	}

	public void EndDrag(BaseEventData data)
	{
	}
}
