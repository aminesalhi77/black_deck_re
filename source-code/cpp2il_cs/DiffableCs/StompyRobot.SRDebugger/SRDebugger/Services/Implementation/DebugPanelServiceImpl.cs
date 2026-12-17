namespace SRDebugger.Services.Implementation;

[Nullable(0)]
[NullableContext(1)]
[Service(typeof(IDebugPanelService))]
public class DebugPanelServiceImpl : ScriptableObject, IDebugPanelService, IDisposable
{
	private DebugPanelRoot _debugPanelRootObject; //Field offset: 0x18
	[CompilerGenerated]
	private Action<IDebugPanelService, Boolean> VisibilityChanged; //Field offset: 0x20
	private bool _isVisible; //Field offset: 0x28
	private Nullable<Boolean> _cursorWasVisible; //Field offset: 0x29
	private Nullable<CursorLockMode> _cursorLockMode; //Field offset: 0x2C

	public override event Action<IDebugPanelService, Boolean> VisibilityChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override Nullable<DefaultTabs> ActiveTab
	{
		 get { } //Length: 140
	}

	public override bool IsLoaded
	{
		 get { } //Length: 96
	}

	public override bool IsVisible
	{
		 get { } //Length: 44
		 set { } //Length: 828
	}

	public DebugPanelRoot RootObject
	{
		 get { } //Length: 8
	}

	public DebugPanelServiceImpl() { }

	[CompilerGenerated]
	public override void add_VisibilityChanged(Action<IDebugPanelService, Boolean> value) { }

	public override void Dispose() { }

	public override Nullable<DefaultTabs> get_ActiveTab() { }

	public override bool get_IsLoaded() { }

	public override bool get_IsVisible() { }

	public DebugPanelRoot get_RootObject() { }

	private void Load() { }

	public override void OpenTab(DefaultTabs tab) { }

	[CompilerGenerated]
	public override void remove_VisibilityChanged(Action<IDebugPanelService, Boolean> value) { }

	public override void set_IsVisible(bool value) { }

	public override void Unload() { }

}

