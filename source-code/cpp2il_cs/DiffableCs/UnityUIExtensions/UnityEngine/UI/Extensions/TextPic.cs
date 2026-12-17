namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/TextPic")]
[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public class TextPic : Text, IPointerClickHandler, IEventSystemHandler, IPointerExitHandler, IPointerEnterHandler, ISelectHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<Image> <>9__48_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <UpdateQuadImage>b__48_0(Image image) { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal class HrefClickEvent : UnityEvent<String>
	{

		public HrefClickEvent() { }

	}

	[Nullable(0)]
	internal class HrefInfo
	{
		public int startIndex; //Field offset: 0x10
		public int endIndex; //Field offset: 0x14
		public string name; //Field offset: 0x18
		public readonly List<Rect> boxes; //Field offset: 0x20

		public HrefInfo() { }

	}

	[Nullable(0)]
	internal struct IconName
	{
		public string name; //Field offset: 0x0
		public Sprite sprite; //Field offset: 0x8
		public Vector2 offset; //Field offset: 0x10
		public Vector2 scale; //Field offset: 0x18

	}

	private static readonly Regex s_Regex; //Field offset: 0x0
	private static readonly Regex s_HrefRegex; //Field offset: 0x8
	private static readonly StringBuilder s_TextBuilder; //Field offset: 0x10
	private static readonly Regex remove_Regex; //Field offset: 0x18
	public IconName[] inspectorIconList; //Field offset: 0x108
	[Tooltip("Global scaling factor for all images")]
	public float ImageScalingFactor; //Field offset: 0x110
	public string hyperlinkColor; //Field offset: 0x118
	public Vector2 imageOffset; //Field offset: 0x120
	public bool isCreating_m_HrefInfos; //Field offset: 0x128
	[SerializeField]
	private HrefClickEvent m_OnHrefClick; //Field offset: 0x130
	private readonly List<Image> m_ImagesPool; //Field offset: 0x138
	private readonly List<GameObject> culled_ImagesPool; //Field offset: 0x140
	private bool clearImages; //Field offset: 0x148
	private object thisLock; //Field offset: 0x150
	private readonly List<Int32> m_ImagesVertexIndex; //Field offset: 0x158
	private string fixedString; //Field offset: 0x160
	private bool updateQuad; //Field offset: 0x168
	private string m_OutputText; //Field offset: 0x170
	private Button button; //Field offset: 0x178
	private bool selected; //Field offset: 0x180
	private List<Vector2> positions; //Field offset: 0x188
	private string previousText; //Field offset: 0x190
	private readonly List<HrefInfo> m_HrefInfos; //Field offset: 0x198
	private MatchCollection matches; //Field offset: 0x1A0
	private MatchCollection href_matches; //Field offset: 0x1A8
	private MatchCollection removeCharacters; //Field offset: 0x1B0
	private int picIndex; //Field offset: 0x1B8
	private int vertIndex; //Field offset: 0x1BC
	private bool usesNewRendering; //Field offset: 0x1C0
	private List<Int32> indexes; //Field offset: 0x1C8
	private int charactersRemoved; //Field offset: 0x1D0
	private int startCharactersRemoved; //Field offset: 0x1D4
	private int endCharactersRemoved; //Field offset: 0x1D8
	private int count; //Field offset: 0x1DC
	private int indexText; //Field offset: 0x1E0
	private string originalText; //Field offset: 0x1E8
	private UIVertex vert; //Field offset: 0x1F0
	private Vector2 lp; //Field offset: 0x25C

	public HrefClickEvent onHrefClick
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public bool Selected
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	private static TextPic() { }

	public TextPic() { }

	public HrefClickEvent get_onHrefClick() { }

	public bool get_Selected() { }

	protected string GetOutputText() { }

	private void LateUpdate() { }

	public void OnDeselect(BaseEventData eventData) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public override void OnHrefClick(string hrefName) { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	protected virtual void OnPopulateMesh(VertexHelper toFill) { }

	public override void OnSelect(BaseEventData eventData) { }

	private void Reset_m_HrefInfos() { }

	public void ResetIconList() { }

	public void set_onHrefClick(HrefClickEvent value) { }

	public void set_Selected(bool value) { }

	public virtual void SetVerticesDirty() { }

	private void Start() { }

	protected void UpdateQuadImage() { }

}

