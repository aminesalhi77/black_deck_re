namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsWindow : BaseWindow, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<LiveOpsTabItem, Boolean> <>9__30_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <UpdateTabItems>b__30_1(LiveOpsTabItem t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		[Nullable(0)]
		public IConfigLiveOpsGroup group; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		[NullableContext(0)]
		internal bool <SetupEventsGroup>b__0(LiveOpsTabItem t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public int index; //Field offset: 0x10
		[Nullable(0)]
		public LiveOpsWindow <>4__this; //Field offset: 0x18

		public <>c__DisplayClass25_0() { }

		internal void <SetupTabs>b__0() { }

	}

	private const string defaultBackground = "Back_1"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x120
	[SerializeField]
	[Space]
	private DynamicTabsPanel dynamicTabsPanel; //Field offset: 0x128
	[SerializeField]
	private Transform buttonsParent; //Field offset: 0x130
	[SerializeField]
	private Transform panelsParent; //Field offset: 0x138
	private IAssets _assets; //Field offset: 0x140
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x148
	private IFeaturePlayer _featurePlayer; //Field offset: 0x150
	private IFeatureResources _featureResources; //Field offset: 0x158
	private IConfigLiveOps _configLiveOps; //Field offset: 0x160
	private readonly List<LiveOpsTabItem> _liveOpsTabs; //Field offset: 0x168
	private readonly List<Tab> _tabs; //Field offset: 0x170

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LiveOpsWindow() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <UpdateTabItems>b__30_0(LiveOpsTabItem tab) { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private LiveOpsTabItem GetPriorityTab() { }

	private void Hide() { }

	public virtual void OnCreate() { }

	private void OnLiveOpsStatusChanged(string id) { }

	protected virtual void OnOpen() { }

	private void OnPlayerIsBannedChanged() { }

	private void OnTabSelected(TabInfo tabInfo) { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	private void SetupBackgroundImage(LiveOpsTabItem tab) { }

	private void SetupEvents() { }

	private void SetupEventsGroup(IConfigLiveOpsGroup group) { }

	private void SetupTabs() { }

	private void UpdateTabItems() { }

}

