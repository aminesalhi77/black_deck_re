namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UI Polygon")]
[Nullable(0)]
[NullableContext(1)]
public class UIPolygon : UIPrimitiveBase
{
	public bool fill; //Field offset: 0xFD
	public float thickness; //Field offset: 0x100
	[Range(3, 360)]
	public int sides; //Field offset: 0x104
	[Range(0, 360)]
	public float rotation; //Field offset: 0x108
	[Range(0, 1)]
	public Single[] VerticesDistances; //Field offset: 0x110
	private float size; //Field offset: 0x118

	public UIPolygon() { }

	public void DrawPolygon(int _sides) { }

	public void DrawPolygon(int _sides, Single[] _VerticesDistances) { }

	public void DrawPolygon(int _sides, Single[] _VerticesDistances, float _rotation) { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	private void Update() { }

}

