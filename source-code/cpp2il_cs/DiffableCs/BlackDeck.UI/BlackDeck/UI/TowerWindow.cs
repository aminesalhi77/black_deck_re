namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TowerWindow : BaseWindow, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		[Nullable(0)]
		public IDataModelItem item; //Field offset: 0x10

		public <>c__DisplayClass48_0() { }

		[NullableContext(0)]
		internal bool <SetupLoot>b__0(IDataModelItem targetItem) { }

		[NullableContext(0)]
		internal bool <SetupLoot>b__1(IDataModelItem targetItem) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_1
	{
		[Nullable(0)]
		public IDataModelItem item; //Field offset: 0x10

		public <>c__DisplayClass48_1() { }

		internal void <SetupLoot>b__2(LevelSelectLoot l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_2
	{
		[Nullable(0)]
		public IDataModelItem resource; //Field offset: 0x10

		public <>c__DisplayClass48_2() { }

		internal void <SetupLoot>b__3(LevelSelectLoot l) { }

	}

	[CompilerGenerated]
	private struct <GoToTargetFloor>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int floor; //Field offset: 0x18
		[Nullable(0)]
		public TowerWindow <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		public float offset; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetupAsync>d__49 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public TowerWindow <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdateLayoutGroups>d__38 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TowerWindow <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float FloorSize = 692; //Field offset: 0x0
	[SerializeField]
	[Space]
	private ImageTarget blockTap; //Field offset: 0x118
	[SerializeField]
	[Space]
	private RectTransform floorRoot; //Field offset: 0x120
	[SerializeField]
	private RectTransform linesRect; //Field offset: 0x128
	[SerializeField]
	[Space]
	private ScrollRect scroll; //Field offset: 0x130
	[SerializeField]
	private RectTransform scrollRect; //Field offset: 0x138
	[SerializeField]
	[Space]
	private EffectScroll scrollLoot; //Field offset: 0x140
	[SerializeField]
	[Space]
	private RectTransform cache; //Field offset: 0x148
	[SerializeField]
	[Space]
	private ParticlePlay doorLightFX; //Field offset: 0x150
	[SerializeField]
	private RectTransform doorLightRect; //Field offset: 0x158
	[SerializeField]
	[Space]
	private RectTransform lightRect; //Field offset: 0x160
	[SerializeField]
	private RectTransform vignetteRect; //Field offset: 0x168
	[SerializeField]
	[Space]
	private List<UIBehaviour> layoutGroups; //Field offset: 0x170
	[SerializeField]
	[Space]
	private TopPanel topPanel; //Field offset: 0x178
	[SerializeField]
	[Space]
	private GrowthFundWidget growthFundWidget; //Field offset: 0x180
	private int _floor; //Field offset: 0x188
	private IFeatureTower _featureTower; //Field offset: 0x190
	private IFeatureAlerts _featureAlerts; //Field offset: 0x198
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x1A0
	private TowerFirstFloor _fistFloor; //Field offset: 0x1A8
	private readonly List<TowerFloor> _floors; //Field offset: 0x1B0
	private readonly List<TowerFloorLine> _lines; //Field offset: 0x1B8
	private readonly List<TowerFloor> _fakeFloors; //Field offset: 0x1C0
	private readonly List<TowerFloorLine> _fakeLines; //Field offset: 0x1C8
	private readonly List<LevelSelectLootBar> _lootBars; //Field offset: 0x1D0
	private readonly List<LevelSelectLoot> _lootType; //Field offset: 0x1D8
	private Vector2 _centerPosition; //Field offset: 0x1E0
	private bool _scrollControl; //Field offset: 0x1E8
	private bool _configured; //Field offset: 0x1E9

	public override ITopPanel TopPanel
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public TowerWindow() { }

	private void ClearLootBar() { }

	public override ITopPanel get_TopPanel() { }

	public virtual WindowType get_WindowType() { }

	[AsyncStateMachine(typeof(<GoToTargetFloor>d__39))]
	private UniTask GoToTargetFloor(int floor, float offset, CancellationToken token) { }

	public void OnBackClick() { }

	public virtual void OnCreate() { }

	public void OnInfoClick(RectTransform rectTransform) { }

	protected virtual void OnOpen() { }

	public void RefreshWindow() { }

	private void ResetFloors() { }

	protected virtual void ResetWindow() { }

	private void SetState1(int currentFloor) { }

	private void SetState2(int currentFloor) { }

	[AsyncStateMachine(typeof(<SetupAsync>d__49))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

	private void SetupFakeFloors() { }

	private void SetupFloor(TowerFloor towerFloor, int floor, bool ignoreLayout = false) { }

	private void SetupLoot() { }

	private void SpawnFirstFloors() { }

	private void SpawnFloor() { }

	private void SpawnLine() { }

	private void Update() { }

	[AsyncStateMachine(typeof(<UpdateLayoutGroups>d__38))]
	private UniTaskVoid UpdateLayoutGroups(CancellationToken token) { }

}

