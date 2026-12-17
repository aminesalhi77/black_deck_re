using UnityEngine;

namespace geniikw.DataRenderer2D;

public struct Vertex(Vector3 pos, Vector2 u, Color c)
{
	public Vector3 position = default;

	public Vector2 uv = default;

	public Color color = default;

	public static Vertex New(Vector3 pos, Vector2 uv, Color color)
	{
		return default;
	}

	public static Vertex New(float x, float y, float z, float u, float v, Color color)
	{
		return default;
	}
}
