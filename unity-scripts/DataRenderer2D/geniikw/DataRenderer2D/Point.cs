using System;
using UnityEngine;

namespace geniikw.DataRenderer2D;

[Serializable]
public struct Point(Vector3 pos, Vector3 next, Vector3 prev, float width = 2f)
{
	public Vector3 position = default;

	public Vector3 previousControlOffset = default;

	public Vector3 nextControlOffset = default;

	[Range(0f, 100f)]
	public float width = 0f;

	public Vector3 PreviousControlPoisition => default;

	public Vector3 NextControlPosition => default;

	public static Point Zero => default;
}
