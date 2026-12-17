namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Nicer Outline")]
[Nullable(0)]
[NullableContext(1)]
public class NicerOutline : BaseMeshEffect
{
	[SerializeField]
	private Color m_EffectColor; //Field offset: 0x28
	[SerializeField]
	private Vector2 m_EffectDistance; //Field offset: 0x38
	[SerializeField]
	private bool m_UseGraphicAlpha; //Field offset: 0x40
	private List<UIVertex> m_Verts; //Field offset: 0x48

	public Color effectColor
	{
		 get { } //Length: 12
		 set { } //Length: 212
	}

	public Vector2 effectDistance
	{
		 get { } //Length: 8
		 set { } //Length: 260
	}

	public bool useGraphicAlpha
	{
		 get { } //Length: 8
		 set { } //Length: 184
	}

	public NicerOutline() { }

	protected void ApplyShadow(List<UIVertex> verts, Color32 color, int start, int end, float x, float y) { }

	protected void ApplyShadowZeroAlloc(List<UIVertex> verts, Color32 color, int start, int end, float x, float y) { }

	public Color get_effectColor() { }

	public Vector2 get_effectDistance() { }

	public bool get_useGraphicAlpha() { }

	public virtual void ModifyMesh(VertexHelper vh) { }

	public void set_effectColor(Color value) { }

	public void set_effectDistance(Vector2 value) { }

	public void set_useGraphicAlpha(bool value) { }

}

