namespace SRDebugger.Services.Implementation;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
[Service(typeof(IPinnedUIService))]
public class PinnedUIServiceImpl : SRServiceBase<IPinnedUIService>, IPinnedUIService
{
	private readonly List<OptionsControlBase> _controlList; //Field offset: 0x30
	private readonly Dictionary<OptionDefinition, OptionsControlBase> _pinnedObjects; //Field offset: 0x38
	private bool _queueRefresh; //Field offset: 0x40
	private PinnedUIRoot _uiRoot; //Field offset: 0x48
	[CompilerGenerated]
	private Action<OptionDefinition, Boolean> OptionPinStateChanged; //Field offset: 0x50
	[CompilerGenerated]
	private Action<RectTransform> OptionsCanvasCreated; //Field offset: 0x58

	public override event Action<OptionDefinition, Boolean> OptionPinStateChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override event Action<RectTransform> OptionsCanvasCreated
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public DockConsoleController DockConsoleController
	{
		 get { } //Length: 128
	}

	public override bool IsProfilerPinned
	{
		 get { } //Length: 144
		 set { } //Length: 152
	}

	public PinnedUIServiceImpl() { }

	[CompilerGenerated]
	public override void add_OptionPinStateChanged(Action<OptionDefinition, Boolean> value) { }

	[CompilerGenerated]
	public override void add_OptionsCanvasCreated(Action<RectTransform> value) { }

	protected virtual void Awake() { }

	public DockConsoleController get_DockConsoleController() { }

	public override bool get_IsProfilerPinned() { }

	public override bool HasPinned(OptionDefinition option) { }

	private void Load() { }

	private void OnDebugPanelVisibilityChanged(bool isVisible) { }

	private void OnOptionsUpdated(object sender, EventArgs eventArgs) { }

	private void OnPinnedStateChanged(OptionDefinition option, bool isPinned) { }

	public override void Pin(OptionDefinition obj, int order = -1) { }

	private void Refresh() { }

	[CompilerGenerated]
	public override void remove_OptionPinStateChanged(Action<OptionDefinition, Boolean> value) { }

	[CompilerGenerated]
	public override void remove_OptionsCanvasCreated(Action<RectTransform> value) { }

	public override void set_IsProfilerPinned(bool value) { }

	public override void Unpin(OptionDefinition obj) { }

	public override void UnpinAll() { }

	protected virtual void Update() { }

	private void UpdateAnchors() { }

}

