namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Scrollrect Occlusion")]
[Nullable(0)]
[NullableContext(1)]
public class UI_ScrollRectOcclusion : MonoBehaviour
{
	public bool InitByUser; //Field offset: 0x20
	private bool _initialised; //Field offset: 0x21
	private ScrollRect _scrollRect; //Field offset: 0x28
	private ContentSizeFitter _contentSizeFitter; //Field offset: 0x30
	private VerticalLayoutGroup _verticalLayoutGroup; //Field offset: 0x38
	private HorizontalLayoutGroup _horizontalLayoutGroup; //Field offset: 0x40
	private GridLayoutGroup _gridLayoutGroup; //Field offset: 0x48
	private bool _isVertical; //Field offset: 0x50
	private bool _isHorizontal; //Field offset: 0x51
	private float _disableMarginX; //Field offset: 0x54
	private float _disableMarginY; //Field offset: 0x58
	private bool _hasDisabledGridComponents; //Field offset: 0x5C
	private List<RectTransform> _items; //Field offset: 0x60
	private bool _reset; //Field offset: 0x68

	public UI_ScrollRectOcclusion() { }

	private void Awake() { }

	public void Init() { }

	private void LateUpdate() { }

	public void OnScroll(Vector2 pos) { }

	public void SetDirty() { }

	private void ToggleGridComponents(bool toggle) { }

}

