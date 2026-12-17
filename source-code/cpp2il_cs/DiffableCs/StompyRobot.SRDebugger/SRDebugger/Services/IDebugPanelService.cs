namespace SRDebugger.Services;

[NullableContext(1)]
public interface IDebugPanelService
{

	public event Action<IDebugPanelService, Boolean> VisibilityChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public Nullable<DefaultTabs> ActiveTab
	{
		 get { } //Length: 0
	}

	public bool IsLoaded
	{
		 get { } //Length: 0
	}

	public bool IsVisible
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_VisibilityChanged(Action<IDebugPanelService, Boolean> value) { }

	public Nullable<DefaultTabs> get_ActiveTab() { }

	public bool get_IsLoaded() { }

	public bool get_IsVisible() { }

	public void OpenTab(DefaultTabs tab) { }

	[CompilerGenerated]
	public void remove_VisibilityChanged(Action<IDebugPanelService, Boolean> value) { }

	public void set_IsVisible(bool value) { }

	public void Unload() { }

}

