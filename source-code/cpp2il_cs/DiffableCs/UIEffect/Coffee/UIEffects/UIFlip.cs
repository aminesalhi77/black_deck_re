namespace Coffee.UIEffects;

[AddComponentMenu("UI/UIEffects/UIFlip", 102)]
[DisallowMultipleComponent]
public class UIFlip : BaseMeshEffect
{
	[SerializeField]
	[Tooltip("Flip horizontally.")]
	private bool m_Horizontal; //Field offset: 0x40
	[SerializeField]
	[Tooltip("Flip vertically.")]
	private bool m_Veritical; //Field offset: 0x41

	public bool horizontal
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	public bool vertical
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	public UIFlip() { }

	public bool get_horizontal() { }

	public bool get_vertical() { }

	[NullableContext(1)]
	public virtual void ModifyMesh(VertexHelper vh, Graphic graphic) { }

	public void set_horizontal(bool value) { }

	public void set_vertical(bool value) { }

}

