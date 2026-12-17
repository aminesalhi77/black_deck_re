namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class ShineEffect : MaskableGraphic
{
	[SerializeField]
	private float yoffset; //Field offset: 0xD8
	[SerializeField]
	private float width; //Field offset: 0xDC

	public float Width
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public float Yoffset
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public ShineEffect() { }

	public float get_Width() { }

	public float get_Yoffset() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void set_Width(float value) { }

	public void set_Yoffset(float value) { }

	public void Triangulate(VertexHelper vh) { }

}

