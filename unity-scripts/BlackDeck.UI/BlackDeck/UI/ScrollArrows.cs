using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

[RequireComponent(typeof(ScrollRect))]
public class ScrollArrows : BaseElement
{
	[SerializeField]
	private CanvasGroup arrowUpState;

	[SerializeField]
	private CanvasGroup arrowDownState;

	private ScrollRect _scroll;

	private bool _isArrowUp;

	private bool _isArrowDown;

	private bool _isTargetPosition;

	private Vector2 _targetPosition;

	private Tween _arrowUpTween;

	private Tween _arrowDownTween;

	private readonly Vector3[] _viewportCorners;

	private Rect _viewportRect;

	public override void OnCreate()
	{
	}

	public void SetTargetPosition(Vector2 targetPosition)
	{
	}

	public void OnArrowTap()
	{
	}

	private void SetArrowUpState(bool isArrowUpState)
	{
	}

	private void SetArrowDownState(bool isArrowDownState)
	{
	}

	private void Update()
	{
	}

	private void OnRectTransformDimensionsChange()
	{
	}

	public override void ResetElement()
	{
	}
}
