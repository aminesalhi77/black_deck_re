namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Radial Layout")]
public class RadialLayout : LayoutGroup
{
	public float fDistance; //Field offset: 0x60
	[Range(0, 360)]
	public float MinAngle; //Field offset: 0x64
	[Range(0, 360)]
	public float MaxAngle; //Field offset: 0x68
	[Range(0, 360)]
	public float StartAngle; //Field offset: 0x6C
	public bool OnlyLayoutVisible; //Field offset: 0x70

	public RadialLayout() { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public virtual void CalculateLayoutInputVertical() { }

	private void CalculateRadial() { }

	protected virtual void OnEnable() { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

}

