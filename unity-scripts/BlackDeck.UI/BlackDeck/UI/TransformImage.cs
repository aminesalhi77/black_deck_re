using System;
using UnityEngine;

namespace BlackDeck.UI;

[Serializable]
public class TransformImage
{
	[SerializeField]
	private RectTransform rect;

	[SerializeField]
	private bool scaleX;

	[SerializeField]
	private bool scaleY;

	[SerializeField]
	private float coefficient;

	public float StartScaleX { get; set; }

	public float StartScaleY { get; set; }

	public RectTransform Rect => null;

	public bool ScaleX => false;

	public bool ScaleY => false;

	public float Coefficient => 0f;
}
