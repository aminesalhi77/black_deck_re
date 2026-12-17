using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class ScaleController : MonoBehaviour
{
	[SerializeField]
	private RectTransform rect;

	[SerializeField]
	private Vector2 startSize;

	[SerializeField]
	private List<TransformImage> childs;

	private bool _isInit;

	private Vector2 _save;

	private void Init()
	{
	}

	private void OnEnable()
	{
	}

	private void OnRectTransformDimensionsChange()
	{
	}

	private void Update()
	{
	}

	private void UpdateScale()
	{
	}

	private void SetScale(float scale)
	{
	}

	private float GetScaleTotal(float scale, float startScale, float coefficient)
	{
		return 0f;
	}
}
