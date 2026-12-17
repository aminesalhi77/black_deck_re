namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/Diamond Graph")]
public class DiamondGraph : UIPrimitiveBase
{
	[SerializeField]
	private float m_a; //Field offset: 0x100
	[SerializeField]
	private float m_b; //Field offset: 0x104
	[SerializeField]
	private float m_c; //Field offset: 0x108
	[SerializeField]
	private float m_d; //Field offset: 0x10C

	public float A
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float B
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float C
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float D
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DiamondGraph() { }

	public float get_A() { }

	public float get_B() { }

	public float get_C() { }

	public float get_D() { }

	[NullableContext(1)]
	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void set_A(float value) { }

	public void set_B(float value) { }

	public void set_C(float value) { }

	public void set_D(float value) { }

}

