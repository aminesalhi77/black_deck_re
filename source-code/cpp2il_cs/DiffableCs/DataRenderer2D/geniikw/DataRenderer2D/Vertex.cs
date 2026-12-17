namespace geniikw.DataRenderer2D;

public struct Vertex
{
	public Vector3 position; //Field offset: 0x0
	public Vector2 uv; //Field offset: 0xC
	public Color color; //Field offset: 0x14

	public Vertex(Vector3 pos, Vector2 u, Color c) { }

	public static Vertex New(Vector3 pos, Vector2 uv, Color color) { }

	public static Vertex New(float x, float y, float z, float u, float v, Color color) { }

}

