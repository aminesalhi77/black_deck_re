namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Infinite Scroll")]
[Nullable(0)]
[NullableContext(1)]
public class UI_InfiniteScroll : MonoBehaviour
{
	[Tooltip("If false, will Init automatically, otherwise you need to call Init() method")]
	public bool InitByUser; //Field offset: 0x20
	protected ScrollRect _scrollRect; //Field offset: 0x28
	private ContentSizeFitter _contentSizeFitter; //Field offset: 0x30
	private VerticalLayoutGroup _verticalLayoutGroup; //Field offset: 0x38
	private HorizontalLayoutGroup _horizontalLayoutGroup; //Field offset: 0x40
	private GridLayoutGroup _gridLayoutGroup; //Field offset: 0x48
	protected bool _isVertical; //Field offset: 0x50
	protected bool _isHorizontal; //Field offset: 0x51
	private float _disableMarginX; //Field offset: 0x54
	private float _disableMarginY; //Field offset: 0x58
	private bool _hasDisabledGridComponents; //Field offset: 0x5C
	protected List<RectTransform> items; //Field offset: 0x60
	private Vector2 _newAnchoredPosition; //Field offset: 0x68
	private float _threshold; //Field offset: 0x70
	private int _itemCount; //Field offset: 0x74
	private float _recordOffsetX; //Field offset: 0x78
	private float _recordOffsetY; //Field offset: 0x7C

	public UI_InfiniteScroll() { }

	protected override void Awake() { }

	private void DisableGridComponents() { }

	public void Init() { }

	public void OnScroll(Vector2 pos) { }

	private void SetItems() { }

	public override void SetNewItems(ref List<Transform>& newItems) { }

}

