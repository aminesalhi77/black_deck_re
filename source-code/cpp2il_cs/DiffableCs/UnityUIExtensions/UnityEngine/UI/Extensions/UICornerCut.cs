namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/Cut Corners")]
[Nullable(0)]
[NullableContext(1)]
public class UICornerCut : UIPrimitiveBase
{
	public Vector2 cornerSize; //Field offset: 0x100
	[Header("Corners to cut")]
	[SerializeField]
	private bool m_cutUL; //Field offset: 0x108
	[SerializeField]
	private bool m_cutUR; //Field offset: 0x109
	[SerializeField]
	private bool m_cutLL; //Field offset: 0x10A
	[SerializeField]
	private bool m_cutLR; //Field offset: 0x10B
	[SerializeField]
	[Tooltip("Up-Down colors become Left-Right colors")]
	private bool m_makeColumns; //Field offset: 0x10C
	[Header("Color the cut bars differently")]
	[SerializeField]
	private bool m_useColorUp; //Field offset: 0x10D
	[SerializeField]
	private Color32 m_colorUp; //Field offset: 0x110
	[SerializeField]
	private bool m_useColorDown; //Field offset: 0x114
	[SerializeField]
	private Color32 m_colorDown; //Field offset: 0x118

	public Color32 ColorDown
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Color32 ColorUp
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool CutLL
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public bool CutLR
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public bool CutUL
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public bool CutUR
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public bool MakeColumns
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public bool UseColorDown
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public bool UseColorUp
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public UICornerCut() { }

	private static void AddSquare(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Rect rectUV, Color32 color32, VertexHelper vh) { }

	private static void AddSquare(Rect rect, Rect rectUV, Color32 color32, VertexHelper vh) { }

	private static int AddVert(float x, float y, Rect area, Color32 color32, VertexHelper vh) { }

	public Color32 get_ColorDown() { }

	public Color32 get_ColorUp() { }

	public bool get_CutLL() { }

	public bool get_CutLR() { }

	public bool get_CutUL() { }

	public bool get_CutUR() { }

	public bool get_MakeColumns() { }

	public bool get_UseColorDown() { }

	public bool get_UseColorUp() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void set_ColorDown(Color32 value) { }

	public void set_ColorUp(Color32 value) { }

	public void set_CutLL(bool value) { }

	public void set_CutLR(bool value) { }

	public void set_CutUL(bool value) { }

	public void set_CutUR(bool value) { }

	public void set_MakeColumns(bool value) { }

	public void set_UseColorDown(bool value) { }

	public void set_UseColorUp(bool value) { }

}

