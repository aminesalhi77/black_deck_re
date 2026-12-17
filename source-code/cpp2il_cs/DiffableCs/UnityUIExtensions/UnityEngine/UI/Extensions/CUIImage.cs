namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Curly UI Image")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Image))]
public class CUIImage : CUIGraphic
{
	public static int SlicedImageCornerRefVertexIdx; //Field offset: 0x0
	public static int FilledImageCornerRefVertexIdx; //Field offset: 0x4
	[HideInInspector]
	[SerializeField]
	[Tooltip("For changing the size of the corner for tiled or sliced Image")]
	public Vector2 cornerPosRatio; //Field offset: 0x60
	[HideInInspector]
	[SerializeField]
	protected Vector2 oriCornerPosRatio; //Field offset: 0x68

	public Vector2 OriCornerPosRatio
	{
		 get { } //Length: 8
	}

	public Image UIImage
	{
		 get { } //Length: 120
	}

	private static CUIImage() { }

	public CUIImage() { }

	public Vector2 get_OriCornerPosRatio() { }

	public Image get_UIImage() { }

	public static int ImageTypeCornerRefVertexIdx(Type _type) { }

	protected virtual void modifyVertices(List<UIVertex> _verts) { }

	public virtual void ReportSet() { }

}

