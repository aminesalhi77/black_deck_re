using UnityEngine;

namespace Coffee.UIEffects;

public struct Matrix2x3(Rect rect, float cos, float sin)
{
	public float m00 = 0f;

	public float m01 = 0f;

	public float m02 = 0f;

	public float m10 = 0f;

	public float m11 = 0f;

	public float m12 = 0f;

	public static Vector2 operator *(Matrix2x3 m, Vector2 v)
	{
		return default;
	}
}
