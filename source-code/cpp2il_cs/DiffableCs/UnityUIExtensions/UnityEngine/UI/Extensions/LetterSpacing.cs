namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Letter Spacing")]
public class LetterSpacing : BaseMeshEffect
{
	[SerializeField]
	private float m_spacing; //Field offset: 0x28

	public float spacing
	{
		 get { } //Length: 8
		 set { } //Length: 196
	}

	protected LetterSpacing() { }

	public float get_spacing() { }

	[NullableContext(1)]
	public virtual void ModifyMesh(VertexHelper vh) { }

	public void set_spacing(float value) { }

}

