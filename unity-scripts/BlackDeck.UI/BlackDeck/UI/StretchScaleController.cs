using UnityEngine;

namespace BlackDeck.UI;

public class StretchScaleController : BaseElement
{
	[SerializeField]
	private RectTransform scaleTransform;

	[SerializeField]
	private bool scaleHorizontal;

	private Vector2 _startSize;

	private Vector2 _rectSize;

	private readonly Vector3[] _corners;

	public override void OnCreate()
	{
	}

	private void OnEnable()
	{
	}

	private void OnRectTransformDimensionsChange()
	{
	}

	private void UpdateScale()
	{
	}
}
