namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MissionRefreshHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<MissionPanel, Boolean> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <RefreshStart>b__14_0(MissionPanel p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public MissionRefreshHelper <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IDataModelMission refreshOneMission; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		internal void <Refresh>b__0() { }

		internal void <Refresh>b__2() { }

		[NullableContext(0)]
		internal MissionPanel <Refresh>b__3(MissionPanel p) { }

		internal List<MissionPanel> <Refresh>g__GetRefreshMissionPanels|1() { }

	}

	[CompilerGenerated]
	private struct <AnimationStart>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public MissionRefreshHelper <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public MissionPanel hidePanel; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		public MissionPanel showPanel; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<MissionPanel> missionPanels; //Field offset: 0x38
		[Nullable(0)]
		public IDataModelMission showMission; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IDataModelMission> missions; //Field offset: 0x48
		[Nullable(0)]
		private string <hideMission>5__2; //Field offset: 0x50
		private Awaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshFinish>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		public MissionRefreshHelper <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<MissionPanel> missionPanels; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<MissionPanel> <>7__wrap1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RefreshStart>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public MissionRefreshHelper <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<MissionPanel> missionPanels; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<IDataModelMission> missions; //Field offset: 0x30
		[Nullable(0)]
		public Action action; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<MissionPanel> <>7__wrap1; //Field offset: 0x40
		private Awaiter <>u__1; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private MonoBehaviour panelList; //Field offset: 0x10
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x18
	private bool _isRefreshState; //Field offset: 0x20
	private bool _isAnimationState; //Field offset: 0x21
	private readonly List<Tween> _animTweens; //Field offset: 0x28
	private MissionPanel _animationFakePanel; //Field offset: 0x30
	private Action<List`1<IDataModelMission>> _setupListCallback; //Field offset: 0x38
	private Action<MissionPanel, IDataModelMission> _setupMissionCallback; //Field offset: 0x40
	private Func<List`1<MissionPanel>> _getMissionPanelsCallback; //Field offset: 0x48

	public bool IsActiveState
	{
		 get { } //Length: 32
	}

	public MissionRefreshHelper() { }

	[AsyncStateMachine(typeof(<AnimationStart>d__16))]
	private UniTask AnimationStart(List<IDataModelMission> missions, List<MissionPanel> missionPanels, MissionPanel hidePanel, MissionPanel showPanel, IDataModelMission showMission, CancellationToken token) { }

	public bool get_IsActiveState() { }

	public void Refresh(List<IDataModelMission> missions, bool isForceRefreshAnimation = false) { }

	[AsyncStateMachine(typeof(<RefreshFinish>d__15))]
	private UniTask RefreshFinish(List<MissionPanel> missionPanels, CancellationToken token) { }

	[AsyncStateMachine(typeof(<RefreshStart>d__14))]
	private UniTask RefreshStart(List<IDataModelMission> missions, List<MissionPanel> missionPanels, Action action, CancellationToken token) { }

	public void Reset() { }

	public void Setup(Action<List`1<IDataModelMission>> setupListCallback, Action<MissionPanel, IDataModelMission> setupMissionCallback, Func<List`1<MissionPanel>> getMissionPanelsCallback) { }

}

