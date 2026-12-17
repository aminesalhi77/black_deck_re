namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildQuestsWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Int32> <>9__24_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <SetupMissions>b__24_2(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public MissionType missionType; //Field offset: 0x10
		public MissionTrigger mainMissionTrigger; //Field offset: 0x14
		[Nullable(0)]
		public GuildQuestsWindow <>4__this; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		internal bool <SetupMissions>b__0(IDataModelMission m) { }

		internal bool <SetupMissions>b__1(IDataModelMission m) { }

		[NullableContext(0)]
		internal int <SetupMissions>b__3(IDataModelMission m) { }

	}

	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x120
	[SerializeField]
	private TabsPanel tabsPanel; //Field offset: 0x128
	[SerializeField]
	private RectTransform weeklyQuestsTabRect; //Field offset: 0x130
	[SerializeField]
	[Space]
	private MissionPanelList missionPanelList; //Field offset: 0x138
	[SerializeField]
	private MissionPanel mainMissionPanel; //Field offset: 0x140
	[SerializeField]
	private MissionRefreshHelper missionRefreshHelper; //Field offset: 0x148
	[SerializeField]
	[Space]
	private GuildIcon guildIcon; //Field offset: 0x150
	private IFeatureMissions _featureMissions; //Field offset: 0x158
	private IFeatureGuilds _featureGuilds; //Field offset: 0x160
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

	public GuildQuestsWindow() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private List<MissionPanel> GetMissionPanels() { }

	public virtual void OnCreate() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	public void OnGuildTap() { }

	private void OnMissionsChanged() { }

	protected virtual void OnOpen() { }

	public void OnWeeklyQuestsTabTap() { }

	protected virtual void ResetWindow() { }

	private void SetupMission(MissionPanel missionPanel, IDataModelMission mission) { }

	private void SetupMissions(bool isAnimation = false, bool resetScroll = false) { }

	private void SetupMissions(List<IDataModelMission> missions) { }

	private void UpdateGuildInfo() { }

}

