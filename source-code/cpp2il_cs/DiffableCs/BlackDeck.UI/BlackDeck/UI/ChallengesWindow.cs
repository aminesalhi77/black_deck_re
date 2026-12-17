namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ChallengesWindow : BaseWindow, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Int32> <>9__26_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <SetupMissions>b__26_2(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public MissionType missionType; //Field offset: 0x10
		public int tier; //Field offset: 0x14
		public MissionTrigger mainMissionTrigger; //Field offset: 0x18
		[Nullable(0)]
		public ChallengesWindow <>4__this; //Field offset: 0x20

		public <>c__DisplayClass26_0() { }

		internal bool <SetupMissions>b__0(IDataModelMission m) { }

		internal bool <SetupMissions>b__1(IDataModelMission m) { }

		[NullableContext(0)]
		internal int <SetupMissions>b__3(IDataModelMission m) { }

	}

	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	protected TabsPanel tabPanel; //Field offset: 0x120
	[SerializeField]
	protected MissionPanelList missionPanelList; //Field offset: 0x128
	[SerializeField]
	protected MissionPanel mainMissionPanel; //Field offset: 0x130
	[SerializeField]
	private MissionRefreshHelper missionRefreshHelper; //Field offset: 0x138
	[SerializeField]
	[Space]
	protected TMP_Text dungeonsLockedText; //Field offset: 0x140
	[SerializeField]
	protected TMP_Text arenaLockedText; //Field offset: 0x148
	[SerializeField]
	[Space]
	private List<AlertPanel> tabAlerts; //Field offset: 0x150
	private IFeatureMissions _featureMissions; //Field offset: 0x158
	private IFeatureRank _featureRank; //Field offset: 0x160
	private IEnumerable<IDataModelMission> _missionsRaw; //Field offset: 0x168
	private bool _resetScroll; //Field offset: 0x170

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ChallengesWindow() { }

	[CompilerGenerated]
	[NullableContext(2)]
	private IBaseWindow <OnCloseButton>b__20_0() { }

	protected virtual void AfterOpen() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private List<MissionPanel> GetMissionPanels() { }

	private void HideOtherWindows() { }

	public void OnCloseButton() { }

	private void OnMissionsChanged() { }

	protected virtual void OnOpen() { }

	private void OnTabSelected(TabInfo tabInfo) { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	public void SelectTab(int tabIndex) { }

	private void SelectTabWithAlert() { }

	private void SetupMission(MissionPanel missionPanel, IDataModelMission mission) { }

	private void SetupMissions(int tabIndex, bool isAnimation = false, bool resetScroll = false) { }

	private void SetupMissions(List<IDataModelMission> missions) { }

}

