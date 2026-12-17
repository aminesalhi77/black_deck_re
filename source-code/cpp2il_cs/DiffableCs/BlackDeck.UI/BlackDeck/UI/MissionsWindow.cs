namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MissionsWindow : BaseWindow, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Int32> <>9__23_2; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DynamicElement`2<MissionPanel, IDataModelMission>, MissionPanel> <>9__26_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal MissionPanel <GetMissionPanels>b__26_0(DynamicElement<MissionPanel, IDataModelMission> e) { }

		[NullableContext(0)]
		internal int <SetupMissions>b__23_2(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public int tier; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<IDataModelMission> unsortedMissions; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		internal bool <SetupMissions>b__0(IDataModelMission m) { }

		internal bool <SetupMissions>b__1(IDataModelMission m) { }

		[NullableContext(0)]
		internal int <SetupMissions>b__3(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public string id; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		[NullableContext(0)]
		internal bool <ScrollTo>b__0(DynamicElement<MissionPanel, IDataModelMission> i) { }

	}

	[CompilerGenerated]
	private struct <ScrollTo>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public string id; //Field offset: 0x18
		[Nullable(0)]
		public MissionsWindow <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private <>c__DisplayClass27_0 <>8__1; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TopPanel topPanel; //Field offset: 0x118
	[SerializeField]
	private MissionPanel milestoneMissionPanel; //Field offset: 0x120
	[SerializeField]
	private MissionsDynamicGrid missionPanelList; //Field offset: 0x128
	[SerializeField]
	private ScrollRect scrollRect; //Field offset: 0x130
	[SerializeField]
	private MissionRefreshHelper missionRefreshHelper; //Field offset: 0x138
	private IFeatureMissions _featureMissions; //Field offset: 0x140
	private IFeatureTutorial _featureTutorial; //Field offset: 0x148
	private bool _resetScroll; //Field offset: 0x150
	private bool _inAfterOpen; //Field offset: 0x151
	private bool _tutorialScrolling; //Field offset: 0x152

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public MissionsWindow() { }

	[CompilerGenerated]
	[NullableContext(2)]
	private IBaseWindow <OnCloseButton>b__17_0() { }

	protected virtual void AfterClose() { }

	protected virtual void AfterOpen() { }

	private void CheckTutorialScroll(IFeatureTutorialStep step) { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	private List<MissionPanel> GetMissionPanels() { }

	private void HideOtherWindows() { }

	public void OnCloseButton() { }

	public virtual void OnCreate() { }

	private void OnMissionsChanged() { }

	protected virtual void OnOpen() { }

	private void OnStepStart(IFeatureTutorialStep step) { }

	public virtual void OnVisible() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<ScrollTo>d__27))]
	private UniTask ScrollTo(string id, CancellationToken token) { }

	private void SetupMission(MissionPanel missionPanel, IDataModelMission mission) { }

	private void SetupMissions(bool isAnimation = false, bool resetScroll = false) { }

	private void SetupMissions(List<IDataModelMission> missions) { }

}

