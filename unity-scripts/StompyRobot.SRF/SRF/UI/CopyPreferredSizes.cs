using System;
using UnityEngine;
using UnityEngine.UI;

namespace SRF.UI;

[RequireComponent(typeof(RectTransform))]
[ExecuteInEditMode]
[AddComponentMenu("SRF/UI/Copy Preferred Size (Multiple)")]
public class CopyPreferredSizes : LayoutElement
{
	public enum Operations
	{
		Max = 0,
		Min = 1
	}

	[Serializable]
	public class CopySource
	{
		public RectTransform Rect;

		public float PaddingHeight;

		public float PaddingWidth;
	}

	public CopySource[] CopySources;

	public Operations Operation;

	public override float preferredWidth => 0f;

	public override float preferredHeight => 0f;

	public override int layoutPriority => 0;
}
