namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UILineTextureRenderer")]
[Nullable(0)]
[NullableContext(1)]
public class UILineTextureRenderer : UIPrimitiveBase
{
	[SerializeField]
	private Rect m_UVRect; //Field offset: 0x100
	[SerializeField]
	private Vector2[] m_points; //Field offset: 0x110
	public float LineThickness; //Field offset: 0x118
	public bool UseMargins; //Field offset: 0x11C
	public Vector2 Margin; //Field offset: 0x120
	public bool relativeSize; //Field offset: 0x128

	public Vector2[] Points
	{
		 get { } //Length: 8
		 set { } //Length: 64
	}

	public Rect uvRect
	{
		 get { } //Length: 20
		 set { } //Length: 84
	}

	public UILineTextureRenderer() { }

	public Vector2[] get_Points() { }

	public Rect get_uvRect() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, Vector3 angles) { }

	public void set_Points(Vector2[] value) { }

	public void set_uvRect(Rect value) { }

}

