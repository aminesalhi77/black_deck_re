namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Gradient")]
[Nullable(0)]
[NullableContext(1)]
public class Gradient : BaseMeshEffect
{
	[SerializeField]
	private GradientMode _gradientMode; //Field offset: 0x28
	[SerializeField]
	private GradientDir _gradientDir; //Field offset: 0x2C
	[SerializeField]
	private bool _overwriteAllColor; //Field offset: 0x30
	[SerializeField]
	private Color _vertex1; //Field offset: 0x34
	[SerializeField]
	private Color _vertex2; //Field offset: 0x44
	private Graphic targetGraphic; //Field offset: 0x58

	public GradientDir GradientDir
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public GradientMode GradientMode
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public bool OverwriteAllColor
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public Color Vertex1
	{
		 get { } //Length: 12
		 set { } //Length: 48
	}

	public Color Vertex2
	{
		 get { } //Length: 12
		 set { } //Length: 48
	}

	public Gradient() { }

	protected virtual void Awake() { }

	private bool CompareCarefully(Color col1, Color col2) { }

	public GradientDir get_GradientDir() { }

	public GradientMode get_GradientMode() { }

	public bool get_OverwriteAllColor() { }

	public Color get_Vertex1() { }

	public Color get_Vertex2() { }

	public virtual void ModifyMesh(VertexHelper vh) { }

	public void set_GradientDir(GradientDir value) { }

	public void set_GradientMode(GradientMode value) { }

	public void set_OverwriteAllColor(bool value) { }

	public void set_Vertex1(Color value) { }

	public void set_Vertex2(Color value) { }

}

