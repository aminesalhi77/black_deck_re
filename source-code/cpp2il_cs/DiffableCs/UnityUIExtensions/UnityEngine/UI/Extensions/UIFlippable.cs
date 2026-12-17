namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Flippable")]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(Graphic))]
public class UIFlippable : BaseMeshEffect
{
	[SerializeField]
	private bool m_Horizontal; //Field offset: 0x28
	[SerializeField]
	private bool m_Veritical; //Field offset: 0x29

	public bool horizontal
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public bool vertical
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public UIFlippable() { }

	public bool get_horizontal() { }

	public bool get_vertical() { }

	[NullableContext(1)]
	public virtual void ModifyMesh(VertexHelper verts) { }

	public void set_horizontal(bool value) { }

	public void set_vertical(bool value) { }

}

