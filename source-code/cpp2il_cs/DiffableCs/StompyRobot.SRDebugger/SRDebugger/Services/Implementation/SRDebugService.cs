namespace SRDebugger.Services.Implementation;

[Nullable(0)]
[NullableContext(1)]
[Service(typeof(IDebugService))]
public class SRDebugService : IDebugService
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass51_0
	{
		[Nullable(0)]
		public ActionCompleteCallback onComplete; //Field offset: 0x10

		public <>c__DisplayClass51_0() { }

		internal void <ShowBugReportSheet>b__0(bool succeed, string message) { }

	}

	[CompilerGenerated]
	private VisibilityChangedDelegate PanelVisibilityChanged; //Field offset: 0x10
	[CompilerGenerated]
	private PinnedUiCanvasCreated PinnedUiCanvasCreated; //Field offset: 0x18
	private readonly IDebugPanelService _debugPanelService; //Field offset: 0x20
	private readonly IDebugTriggerService _debugTrigger; //Field offset: 0x28
	private readonly ISystemInformationService _informationService; //Field offset: 0x30
	private readonly IOptionsService _optionsService; //Field offset: 0x38
	private readonly IPinnedUIService _pinnedUiService; //Field offset: 0x40
	private IConsoleFilterState _consoleFilterState; //Field offset: 0x48
	private Nullable<EntryCode> _entryCode; //Field offset: 0x50
	private bool _hasAuthorised; //Field offset: 0x64
	private Nullable<DefaultTabs> _queuedTab; //Field offset: 0x68
	private RectTransform _worldSpaceTransform; //Field offset: 0x70
	private DynamicOptionContainer _looseOptionContainer; //Field offset: 0x78

	public override event VisibilityChangedDelegate PanelVisibilityChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override event PinnedUiCanvasCreated PinnedUiCanvasCreated
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override IConsoleFilterState ConsoleFilter
	{
		 get { } //Length: 136
	}

	public override IDockConsoleService DockConsole
	{
		 get { } //Length: 4
	}

	public override bool IsDebugPanelVisible
	{
		 get { } //Length: 164
	}

	public override bool IsProfilerDocked
	{
		 get { } //Length: 156
		 set { } //Length: 172
	}

	public override bool IsTriggerEnabled
	{
		 get { } //Length: 160
		 set { } //Length: 172
	}

	public override bool IsTriggerErrorNotificationEnabled
	{
		 get { } //Length: 164
		 set { } //Length: 172
	}

	public override Settings Settings
	{
		 get { } //Length: 8
	}

	public SRDebugService() { }

	[CompilerGenerated]
	private void <.ctor>b__21_0(RectTransform transform) { }

	[CompilerGenerated]
	private void <PromptEntryCode>b__53_0(bool entered) { }

	[CompilerGenerated]
	public override void add_PanelVisibilityChanged(VisibilityChangedDelegate value) { }

	[CompilerGenerated]
	public override void add_PinnedUiCanvasCreated(PinnedUiCanvasCreated value) { }

	public override void AddOption(OptionDefinition option) { }

	public override void AddOptionContainer(object container) { }

	public override void AddSystemInfo(InfoEntry entry, string category = "Default") { }

	public override void ClearPinnedOptions() { }

	private void DebugPanelServiceOnVisibilityChanged(IDebugPanelService debugPanelService, bool b) { }

	public override void DestroyDebugPanel() { }

	public override void DisableEntryCode() { }

	public override RectTransform EnableWorldSpaceMode() { }

	public override IConsoleFilterState get_ConsoleFilter() { }

	public override IDockConsoleService get_DockConsole() { }

	public override bool get_IsDebugPanelVisible() { }

	public override bool get_IsProfilerDocked() { }

	public override bool get_IsTriggerEnabled() { }

	public override bool get_IsTriggerErrorNotificationEnabled() { }

	public override Settings get_Settings() { }

	public override void HideDebugPanel() { }

	public override void PinAllOptions(string category) { }

	public override void PinOption(string name) { }

	private void PromptEntryCode() { }

	[CompilerGenerated]
	public override void remove_PanelVisibilityChanged(VisibilityChangedDelegate value) { }

	[CompilerGenerated]
	public override void remove_PinnedUiCanvasCreated(PinnedUiCanvasCreated value) { }

	public override bool RemoveOption(OptionDefinition option) { }

	public override void RemoveOptionContainer(object container) { }

	public override void set_IsProfilerDocked(bool value) { }

	public override void set_IsTriggerEnabled(bool value) { }

	public override void set_IsTriggerErrorNotificationEnabled(bool value) { }

	public override void SetBugReporterHandler(IBugReporterHandler bugReporterHandler) { }

	public override void SetEntryCode(EntryCode newCode) { }

	public override void ShowBugReportSheet(ActionCompleteCallback onComplete = null, bool takeScreenshot = true, string descriptionContent = null) { }

	public override void ShowDebugPanel(bool requireEntryCode = true) { }

	public override void ShowDebugPanel(DefaultTabs tab, bool requireEntryCode = true) { }

	public override void UnpinAllOptions(string category) { }

	public override void UnpinOption(string name) { }

}

