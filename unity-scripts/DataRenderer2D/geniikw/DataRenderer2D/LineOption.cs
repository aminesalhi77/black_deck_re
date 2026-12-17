using System;
using UnityEngine;

namespace geniikw.DataRenderer2D;

[Serializable]
public struct LineOption
{
	public enum Mode
	{
		Normal = 0,
		Loop = 1,
		RoundEdge = 2
	}

	public enum LineJointOption
	{
		round = 0,
		intersect = 1
	}

	[Range(0f, 1f)]
	public float startRatio;

	[Range(0f, 1f)]
	public float endRatio;

	public Mode mode;

	[Range(0.1f, 100f)]
	public float divideLength;

	[Range(5f, 180f)]
	public float divideAngle;

	public Gradient color;

	public LineJointOption jointOption;

	public float DivideAngle => 0f;

	public float DivideLength => 0f;

	public static LineOption Default => default;
}
