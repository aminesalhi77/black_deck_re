namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public class SuperellipsePoints : MonoBehaviour
{
	public float xLimits; //Field offset: 0x20
	public float yLimits; //Field offset: 0x24
	[Range(1, 96)]
	public float superness; //Field offset: 0x28
	private float lastXLim; //Field offset: 0x2C
	private float lastYLim; //Field offset: 0x30
	private float lastSuper; //Field offset: 0x34
	[Range(1, 32)]
	[Space]
	public int levelOfDetail; //Field offset: 0x38
	private int lastLoD; //Field offset: 0x3C
	[Space]
	public Material material; //Field offset: 0x40
	private List<Vector2> pointList; //Field offset: 0x48

	public SuperellipsePoints() { }

	private void RecalculateSuperellipse() { }

	private void Start() { }

	private float Superellipse(float a, float b, float x, float n) { }

	private void Update() { }

}

