namespace SRDebugger.Services;

[NullableContext(1)]
public interface IDebugService
{

	public event VisibilityChangedDelegate PanelVisibilityChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event PinnedUiCanvasCreated PinnedUiCanvasCreated
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IConsoleFilterState ConsoleFilter
	{
		 get { } //Length: 0
	}

	public IDockConsoleService DockConsole
	{
		 get { } //Length: 0
	}

	public bool IsDebugPanelVisible
	{
		 get { } //Length: 0
	}

	public bool IsProfilerDocked
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsTriggerEnabled
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsTriggerErrorNotificationEnabled
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Settings Settings
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_PanelVisibilityChanged(VisibilityChangedDelegate value) { }

	[CompilerGenerated]
	public void add_PinnedUiCanvasCreated(PinnedUiCanvasCreated value) { }

	public void AddOption(OptionDefinition option) { }

	public void AddOptionContainer(object container) { }

	public void AddSystemInfo(InfoEntry entry, string category = "Default") { }

	public void ClearPinnedOptions() { }

	public void DestroyDebugPanel() { }

	public void DisableEntryCode() { }

	public RectTransform EnableWorldSpaceMode() { }

	public IConsoleFilterState get_ConsoleFilter() { }

	public IDockConsoleService get_DockConsole() { }

	public bool get_IsDebugPanelVisible() { }

	public bool get_IsProfilerDocked() { }

	public bool get_IsTriggerEnabled() { }

	public bool get_IsTriggerErrorNotificationEnabled() { }

	public Settings get_Settings() { }

	public void HideDebugPanel() { }

	public void PinAllOptions(string category) { }

	public void PinOption(string name) { }

	[CompilerGenerated]
	public void remove_PanelVisibilityChanged(VisibilityChangedDelegate value) { }

	[CompilerGenerated]
	public void remove_PinnedUiCanvasCreated(PinnedUiCanvasCreated value) { }

	public bool RemoveOption(OptionDefinition option) { }

	public void RemoveOptionContainer(object container) { }

	public void set_IsProfilerDocked(bool value) { }

	public void set_IsTriggerEnabled(bool value) { }

	public void set_IsTriggerErrorNotificationEnabled(bool value) { }

	public void SetBugReporterHandler(IBugReporterHandler bugReporterHandler) { }

	public void SetEntryCode(EntryCode newCode) { }

	public void ShowBugReportSheet(ActionCompleteCallback onComplete = null, bool takeScreenshot = true, string descriptionContent = null) { }

	public void ShowDebugPanel(bool requireEntryCode = true) { }

	public void ShowDebugPanel(DefaultTabs tab, bool requireEntryCode = true) { }

	public void UnpinAllOptions(string category) { }

	public void UnpinOption(string name) { }

}

