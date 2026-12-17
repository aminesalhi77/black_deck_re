namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(CanvasRenderer))]
public class UIPrimitiveBase : MaskableGraphic, ILayoutElement, ICanvasRaycastFilter
{
	protected static Material s_ETC1DefaultUI; //Field offset: 0x0
	private List<Vector2> outputList; //Field offset: 0xD8
	[SerializeField]
	private Sprite m_Sprite; //Field offset: 0xE0
	private Sprite m_OverrideSprite; //Field offset: 0xE8
	internal float m_EventAlphaThreshold; //Field offset: 0xF0
	[SerializeField]
	private ResolutionMode m_improveResolution; //Field offset: 0xF4
	[SerializeField]
	protected float m_Resolution; //Field offset: 0xF8
	[SerializeField]
	private bool m_useNativeSize; //Field offset: 0xFC

	protected Sprite activeSprite
	{
		 get { } //Length: 120
	}

	public static Material defaultETC1GraphicMaterial
	{
		 get { } //Length: 176
	}

	public float eventAlphaThreshold
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override float flexibleHeight
	{
		 get { } //Length: 8
	}

	public override float flexibleWidth
	{
		 get { } //Length: 8
	}

	public bool hasBorder
	{
		 get { } //Length: 184
	}

	public ResolutionMode ImproveResolution
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public override int layoutPriority
	{
		 get { } //Length: 8
	}

	public virtual Texture mainTexture
	{
		 get { } //Length: 376
	}

	public virtual Material material
	{
		 get { } //Length: 264
		 set { } //Length: 8
	}

	public override float minHeight
	{
		 get { } //Length: 8
	}

	public override float minWidth
	{
		 get { } //Length: 8
	}

	public Sprite overrideSprite
	{
		 get { } //Length: 4
		 set { } //Length: 132
	}

	public float pixelsPerUnit
	{
		 get { } //Length: 252
	}

	public override float preferredHeight
	{
		 get { } //Length: 168
	}

	public override float preferredWidth
	{
		 get { } //Length: 168
	}

	public float Resolution
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public Sprite sprite
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	public bool UseNativeSize
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	protected UIPrimitiveBase() { }

	public override void CalculateLayoutInputHorizontal() { }

	public override void CalculateLayoutInputVertical() { }

	protected override void GeneratedUVs() { }

	protected Sprite get_activeSprite() { }

	public static Material get_defaultETC1GraphicMaterial() { }

	public float get_eventAlphaThreshold() { }

	public override float get_flexibleHeight() { }

	public override float get_flexibleWidth() { }

	public bool get_hasBorder() { }

	public ResolutionMode get_ImproveResolution() { }

	public override int get_layoutPriority() { }

	public virtual Texture get_mainTexture() { }

	public virtual Material get_material() { }

	public override float get_minHeight() { }

	public override float get_minWidth() { }

	public Sprite get_overrideSprite() { }

	public float get_pixelsPerUnit() { }

	public override float get_preferredHeight() { }

	public override float get_preferredWidth() { }

	public float get_Resolution() { }

	public Sprite get_sprite() { }

	public bool get_UseNativeSize() { }

	private Vector4 GetAdjustedBorders(Vector4 border, Rect rect) { }

	protected List<Vector2> IncreaseResolution(List<Vector2> input) { }

	protected Vector2[] IncreaseResolution(Vector2[] input) { }

	public override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) { }

	private Vector2 MapCoordinate(Vector2 local, Rect rect) { }

	protected virtual void OnEnable() { }

	protected override void ResolutionToNativeSize(float distance) { }

	public void set_eventAlphaThreshold(float value) { }

	public void set_ImproveResolution(ResolutionMode value) { }

	public virtual void set_material(Material value) { }

	public void set_overrideSprite(Sprite value) { }

	public void set_Resolution(float value) { }

	public void set_sprite(Sprite value) { }

	public void set_UseNativeSize(bool value) { }

	protected UIVertex[] SetVbo(Vector2[] vertices, Vector2[] uvs) { }

}

