namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
public class DockConsoleController : SRMonoBehaviourEx, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public const float NonFocusOpacity = 0.65; //Field offset: 0x0
	private bool _isDirty; //Field offset: 0x30
	private bool _isDragging; //Field offset: 0x31
	private int _pointersOver; //Field offset: 0x34
	[Import]
	public IConsoleFilterState FilterState; //Field offset: 0x38
	[RequiredField]
	public GameObject BottomHandle; //Field offset: 0x40
	[RequiredField]
	public CanvasGroup CanvasGroup; //Field offset: 0x48
	[RequiredField]
	public ConsoleLogControl Console; //Field offset: 0x50
	[RequiredField]
	public GameObject Dropdown; //Field offset: 0x58
	[RequiredField]
	public Image DropdownToggleSprite; //Field offset: 0x60
	[RequiredField]
	public Text TextErrors; //Field offset: 0x68
	[RequiredField]
	public Text TextInfo; //Field offset: 0x70
	[RequiredField]
	public Text TextWarnings; //Field offset: 0x78
	[RequiredField]
	public Toggle ToggleErrors; //Field offset: 0x80
	[RequiredField]
	public Toggle ToggleInfo; //Field offset: 0x88
	[RequiredField]
	public Toggle ToggleWarnings; //Field offset: 0x90
	[RequiredField]
	public GameObject TopBar; //Field offset: 0x98
	[RequiredField]
	public GameObject TopHandle; //Field offset: 0xA0
	[RequiredField]
	public GameObject TopSafeAreaSpacer; //Field offset: 0xA8
	[RequiredField]
	public GameObject BottomSafeAreaSpacer; //Field offset: 0xB0

	public bool IsVisible
	{
		 get { } //Length: 32
		 set { } //Length: 40
	}

	public DockConsoleController() { }

	[CompilerGenerated]
	private void <Start>b__23_0(bool isOn) { }

	[CompilerGenerated]
	private void <Start>b__23_1(bool isOn) { }

	[CompilerGenerated]
	private void <Start>b__23_2(bool isOn) { }

	public void ClearButtonPressed() { }

	private void ConsoleOnUpdated(IConsoleService console) { }

	public bool get_IsVisible() { }

	public void MenuButtonPressed() { }

	public void OnBeginDrag() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void OnEndDrag() { }

	private void OnFilterStateChange(LogType logType, bool newState) { }

	public override void OnPointerEnter(PointerEventData e) { }

	public override void OnPointerExit(PointerEventData e) { }

	private void Refresh() { }

	private void RefreshAlpha() { }

	public void set_IsVisible(bool value) { }

	public void SetAlignmentMode(ConsoleAlignment alignment) { }

	public void SetDropdownVisibility(bool visible) { }

	protected virtual void Start() { }

	public void ToggleDropdownVisible() { }

	public void TogglesUpdated() { }

	protected virtual void Update() { }

}

