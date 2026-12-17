namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Curved Layout")]
public class CurvedLayout : LayoutGroup
{
	public Vector3 CurveOffset; //Field offset: 0x60
	[Tooltip("axis along which to place the items, Normalized before use")]
	public Vector3 itemAxis; //Field offset: 0x6C
	[Tooltip("size of each item along the Normalized axis")]
	public float itemSize; //Field offset: 0x78
	public float centerpoint; //Field offset: 0x7C

	public CurvedLayout() { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public virtual void CalculateLayoutInputVertical() { }

	private void CalculateRadial() { }

	protected virtual void OnEnable() { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

}

