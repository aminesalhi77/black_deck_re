namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UI Circle")]
[Nullable(0)]
[NullableContext(1)]
public class UICircle : UIPrimitiveBase
{
	[Tooltip("The Arc Invert property will invert the construction of the Arc.")]
	public bool ArcInvert; //Field offset: 0xFD
	[Range(0, 1)]
	[Tooltip("The Arc property is a percentage of the entire circumference of the circle.")]
	public float Arc; //Field offset: 0x100
	[Range(0, 1000)]
	[Tooltip("The Arc Steps property defines the number of segments that the Arc will be divided into.")]
	public int ArcSteps; //Field offset: 0x104
	[Range(0, 360)]
	[Tooltip("The Arc Rotation property permits adjusting the geometry orientation around the Z axis.")]
	public int ArcRotation; //Field offset: 0x108
	[Range(0, 1)]
	[Tooltip("The Progress property allows the primitive to be used as a progression indicator.")]
	public float Progress; //Field offset: 0x10C
	private float _progress; //Field offset: 0x110
	public Color ProgressColor; //Field offset: 0x114
	public bool Fill; //Field offset: 0x124
	public float Thickness; //Field offset: 0x128
	public int Padding; //Field offset: 0x12C
	private List<Int32> indices; //Field offset: 0x130
	private List<UIVertex> vertices; //Field offset: 0x138
	private Vector2 uvCenter; //Field offset: 0x140

	public UICircle() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void SetArcRotation(int rotation) { }

	public void SetArcSteps(int steps) { }

	public void SetBaseColor(Color color) { }

	public void SetFill(bool fill) { }

	public void SetInvertArc(bool invert) { }

	public void SetPadding(int padding) { }

	public void SetProgress(float progress) { }

	public void SetProgressColor(Color color) { }

	public void SetThickness(int thickness) { }

	public void UpdateBaseAlpha(float value) { }

	public void UpdateProgressAlpha(float value) { }

}

