namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal sealed class FeatureTower : FeatureBase, IFeatureTower, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__86_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetAllLoot>b__86_1(IDataModelItem i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass110_0
	{
		[Nullable(0)]
		public ITowerCardID towerCardID; //Field offset: 0x10

		public <>c__DisplayClass110_0() { }

		internal bool <GetCageEnemies>b__0(ITowerCardID c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass85_0
	{
		[Nullable(0)]
		public ITowerBattleCheckpointUI checkpointUI; //Field offset: 0x10

		public <>c__DisplayClass85_0() { }

		internal bool <ShowConnectedLootPopUp>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass86_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public HashSet<String> sets; //Field offset: 0x10
		[Nullable(0)]
		public FeatureTower <>4__this; //Field offset: 0x18

		public <>c__DisplayClass86_0() { }

		[NullableContext(0)]
		internal bool <GetAllLoot>b__0(IDataModelItem i) { }

	}

	[CompilerGenerated]
	private struct <InitializeFields>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTower <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowConnectedLootPopUp>d__85 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTower <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitAllRewards>d__96 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTower <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string Mimic = "Mimic"; //Field offset: 0x0
	private const string GoldChest = "GoldChest"; //Field offset: 0x0
	private const string MonolithBuff = "Monolith_Buff"; //Field offset: 0x0
	private const string MonolithFire = "Monolith_Fire"; //Field offset: 0x0
	private const string MonolithHeal = "Monolith_Heal"; //Field offset: 0x0
	private const string MonolithPoison = "Monolith_Poison"; //Field offset: 0x0
	private const string GoldReward = "GoldReward"; //Field offset: 0x0
	private IFeatureBattle _featureBattle; //Field offset: 0x10
	private IFeatureRewards _featureRewards; //Field offset: 0x18
	private IFeatureTutorial _featureTutorial; //Field offset: 0x20
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x28
	private IFeaturePreBattleWindows _featurePreBattleWindows; //Field offset: 0x30
	[CompilerGenerated]
	private int <TowerStartProgress>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <LastTowerProgress>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private int <StartTowerFloor>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private int <StartTowerKills>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private int <StartTowerMax>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private int <CurrentTowerFloor>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private int <TowerMaxFloor>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private int <StartCheckPoint>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private int <LastKills>k__BackingField; //Field offset: 0x58
	private List<IDataModelItem> _cachedLootForUI; //Field offset: 0x60
	private List<ITowerCardID> _currentTowerIds; //Field offset: 0x68
	private List<IBattleCard> _startEnemiesDeck; //Field offset: 0x70
	private List<IDeckCard> _lootCards; //Field offset: 0x78
	private List<IDeckCard> _cards; //Field offset: 0x80
	private ITowerCheckpointProgress _checkpointProgress; //Field offset: 0x88
	private IDataModelTowerLoot _generatedReward; //Field offset: 0x90
	private int _towerMaxProgress; //Field offset: 0x98
	private int _towerCurrentFloor; //Field offset: 0x9C
	[CompilerGenerated]
	private bool <RewardWindowShown>k__BackingField; //Field offset: 0xA0
	private List<IDataModelItem> _chestRewards; //Field offset: 0xA8
	private IReadOnlyList<String> _monolithKeys; //Field offset: 0xB0
	private IReadOnlyList<String> _rewardKeys; //Field offset: 0xB8

	private bool CageAndTwoMonoliths
	{
		private get { } //Length: 32
	}

	public private override int CurrentTowerFloor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override int CurrentTowerProgress
	{
		 get { } //Length: 8
		private set { } //Length: 28
	}

	public override bool IsCanPlay
	{
		 get { } //Length: 384
	}

	private bool IsMimicRandom
	{
		private get { } //Length: 36
	}

	private bool IsUseChestOrGoldFirstPosition
	{
		private get { } //Length: 32
	}

	public private override int LastKills
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override int LastTowerProgress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override bool RewardWindowShown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override int StartCheckPoint
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override int StartTowerFloor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private override int StartTowerKills
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override int StartTowerMax
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override int TowerMaxFloor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override int TowerMaxProgress
	{
		 get { } //Length: 8
		private set { } //Length: 28
	}

	public private override int TowerStartProgress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public FeatureTower() { }

	[CompilerGenerated]
	private void <CreateCheckpointClearedRequest>b__83_0(TowerCheckpointClearedRequest r) { }

	public override void AddTowerEnemyKill() { }

	private int CalculateLastTowerProgress() { }

	public override List<ITowerCardID> CardIdsOnCheckpoint(int checkPointID, bool canGenerateBoss = true) { }

	public override TowerCheckpointClearedRequest CreateCheckpointClearedRequest(int checkPoint) { }

	public override TowerFinishBattleRequest CreateFinishRequest(int checkPoint) { }

	private void GenerateCheckPointLoot() { }

	private bool GenerateFirstPosition(ref List<Int32>& pos) { }

	private void GenerateSecondPosition(ref List<Int32>& pos, bool useChestOrGold) { }

	private bool get_CageAndTwoMonoliths() { }

	[CompilerGenerated]
	public override int get_CurrentTowerFloor() { }

	public override int get_CurrentTowerProgress() { }

	public override bool get_IsCanPlay() { }

	private bool get_IsMimicRandom() { }

	private bool get_IsUseChestOrGoldFirstPosition() { }

	[CompilerGenerated]
	public override int get_LastKills() { }

	[CompilerGenerated]
	public override int get_LastTowerProgress() { }

	[CompilerGenerated]
	public override bool get_RewardWindowShown() { }

	[CompilerGenerated]
	public override int get_StartCheckPoint() { }

	[CompilerGenerated]
	public override int get_StartTowerFloor() { }

	[CompilerGenerated]
	public override int get_StartTowerKills() { }

	[CompilerGenerated]
	public override int get_StartTowerMax() { }

	[CompilerGenerated]
	public override int get_TowerMaxFloor() { }

	public override int get_TowerMaxProgress() { }

	[CompilerGenerated]
	public override int get_TowerStartProgress() { }

	public override IReadOnlyList<IDataModelItem> GetAllLoot() { }

	private List<IDeckCard> GetCageEnemies(int count) { }

	private IDeckCard GetCageEnemy() { }

	public override int GetCardCategory(string inId) { }

	public override int GetCardTowerLevel(int checkPointId, int floorNum, string cardId) { }

	public override IEventTowerCheckPoint GetCheckPoint(int num) { }

	public override List<IDataModelItem> GetChestFinalReward() { }

	public override IEventTowerFloor GetEventTowerFloor(int num) { }

	private IEnumerable<String> GetIdsWithBucketShift(int bucketShift, CardTypes cardType) { }

	private int GetNumberOfUnitsOnFloor(int floor) { }

	private IDeckCard GetRewardOrEnemy(bool isReward) { }

	public override List<IDeckCard> GetTowerDeckCards(bool generateNew) { }

	private void GoldRewardOrChestDestroyed(ref IBattleCard card, CancellationToken token) { }

	[AsyncStateMachine(typeof(<InitializeFields>d__6))]
	public override UniTask InitializeFields(CancellationToken token) { }

	private bool IsGoldChest(string cardId) { }

	private bool IsGoldReward(string cardId) { }

	public override void OnCardDestroyed(IBattleCard card, CancellationToken token) { }

	public override void OnCloseRewardWindow() { }

	public override void OnEnemyCardAddedOnField(ref IBattleCard card) { }

	public virtual void OnInitialized() { }

	public override void OnTowerLevelWillStart(int towerFloor) { }

	public override int ProgressToTowerFloor(int inProgress) { }

	private int RandomZeroToInt(int maxCount) { }

	[CompilerGenerated]
	private void set_CurrentTowerFloor(int value) { }

	private void set_CurrentTowerProgress(int value) { }

	[CompilerGenerated]
	private void set_LastKills(int value) { }

	[CompilerGenerated]
	private void set_LastTowerProgress(int value) { }

	[CompilerGenerated]
	private void set_RewardWindowShown(bool value) { }

	[CompilerGenerated]
	private void set_StartCheckPoint(int value) { }

	[CompilerGenerated]
	public override void set_StartTowerFloor(int value) { }

	[CompilerGenerated]
	private void set_StartTowerKills(int value) { }

	[CompilerGenerated]
	private void set_StartTowerMax(int value) { }

	[CompilerGenerated]
	private void set_TowerMaxFloor(int value) { }

	private void set_TowerMaxProgress(int value) { }

	[CompilerGenerated]
	private void set_TowerStartProgress(int value) { }

	public override void SetGeneratedReward(IDataModelTowerLoot inRewards) { }

	public override void SetStartEnemyDeck(IEnumerable<IBattleCard> inDeck) { }

	public override void SetupNewTowerEvent() { }

	[AsyncStateMachine(typeof(<ShowConnectedLootPopUp>d__85))]
	public override UniTask ShowConnectedLootPopUp(CancellationToken token) { }

	public override int TowerFloorToProgress(int floor) { }

	[AsyncStateMachine(typeof(<WaitAllRewards>d__96))]
	private UniTask WaitAllRewards() { }

}

