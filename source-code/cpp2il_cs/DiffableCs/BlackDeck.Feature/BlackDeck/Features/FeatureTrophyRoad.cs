namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureTrophyRoad : FeatureBase, IFeatureTrophyRoad, IFeature, ILocalizable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__50_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__57_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelMission, Int32> <>9__58_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IConfigMission, Boolean> <>9__61_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<Boolean> <>9__67_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetBonusMissionIndex>b__61_0(IConfigMission m) { }

		[NullableContext(0)]
		internal bool <GetNextRewardMission>b__50_0(IDataModelMission reward) { }

		[NullableContext(0)]
		internal int <GetPointsToComplete>b__58_0(IDataModelMission level) { }

		[NullableContext(0)]
		internal bool <GetUncollectedMissions>b__57_0(IDataModelMission m) { }

		internal bool <PrepareConfigs>b__67_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		[Nullable(0)]
		public string rewardId; //Field offset: 0x10

		public <>c__DisplayClass49_0() { }

		[NullableContext(0)]
		internal bool <GetRewardLevel>b__0(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		public int index; //Field offset: 0x10

		public <>c__DisplayClass54_0() { }

		[NullableContext(0)]
		internal bool <GetUncompletedSpecialRewardMissions>b__0(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private struct <ClaimBonusRewards>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTrophyRoad <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string trophyRoadId; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataTrophyRoadClaimBonusRequest> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ClaimReward>d__37 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTrophyRoad <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public IDataModelMission reward; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(0)]
		private Awaiter<IReadOnlyList<IDataModelItem>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PrepareConfigs>d__67 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureTrophyRoad <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string CollectedLocalizeKey = "PopUps.TrophyRoad.CollectedReward"; //Field offset: 0x0
	private const string AlternativeTimerLocalizeKey = "Windows.TrophyRoad.Timer.AlternativeText"; //Field offset: 0x0
	private const string TimerLocalizeKey = "Windows.TrophyRoad.Timer.Text"; //Field offset: 0x0
	private const string TooltipsLocalizeKey = "PopUps.TrophyRoad.FindPopUp"; //Field offset: 0x0
	private const string RewardLocalizeKey = "PopUps.TrophyRoad.ClaimRewardPopUp"; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Action<String> OnScoreChanged; //Field offset: 0x10
	[Nullable(2)]
	private IUI _ui; //Field offset: 0x18
	[Nullable(2)]
	private IData _data; //Field offset: 0x20
	[Nullable(2)]
	private IAssets _assets; //Field offset: 0x28
	[Nullable(2)]
	private ILocalization _localization; //Field offset: 0x30
	[Nullable(2)]
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x38
	[Nullable(2)]
	private IFeatureRewards _featureRewards; //Field offset: 0x40
	[Nullable(2)]
	private IFeatureMissions _featureMissions; //Field offset: 0x48
	[Nullable(2)]
	private IFeaturePlayer _featurePlayer; //Field offset: 0x50
	[Nullable(2)]
	private IFeatureTimer _featureTimer; //Field offset: 0x58
	private DataFeatureTrophyRoad _dataFeatureTrophyRoad; //Field offset: 0x60
	[Nullable(2)]
	private ITrophyRoadPlayerDataModel _playerDataModel; //Field offset: 0x68
	[Nullable(2)]
	private ITrophyRoadConfigProvider _configProvider; //Field offset: 0x70
	private bool _isInitialized; //Field offset: 0x78

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override event Action<String> OnScoreChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	private static string CollectedRewardInfoKey
	{
		private get { } //Length: 64
	}

	private static string CollectedRewardLabelKey
	{
		private get { } //Length: 64
	}

	private static string FindPopUpInfoKey
	{
		private get { } //Length: 64
	}

	private static string FindPopUpLabelKey
	{
		private get { } //Length: 64
	}

	private Dictionary<String, IConfigLiveOpsEvent> ProgressCurrencyToConfigMap
	{
		private get { } //Length: 28
	}

	private static string RewardPopUpTitleKey
	{
		private get { } //Length: 64
	}

	public FeatureTrophyRoad() { }

	[CompilerGenerated]
	private void <ClaimBonusRewards>b__36_0() { }

	[CompilerGenerated]
	public override void add_OnScoreChanged(Action<String> value) { }

	[AsyncStateMachine(typeof(<ClaimBonusRewards>d__36))]
	public override UniTask ClaimBonusRewards(string trophyRoadId, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ClaimReward>d__37))]
	public override UniTask ClaimReward(IDataModelMission reward, CancellationToken token) { }

	private static string get_CollectedRewardInfoKey() { }

	private static string get_CollectedRewardLabelKey() { }

	private static string get_FindPopUpInfoKey() { }

	private static string get_FindPopUpLabelKey() { }

	private Dictionary<String, IConfigLiveOpsEvent> get_ProgressCurrencyToConfigMap() { }

	private static string get_RewardPopUpTitleKey() { }

	public override int GetAlertCount(string trophyRoadId) { }

	public override List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs() { }

	public override string GetAlternativeTimeText(string trophyRoadId) { }

	private IDataModelMission GetBonusLevel(string trophyRoadId) { }

	private int GetBonusMissionIndex(string trophyRoadId) { }

	public override int GetBonusRewardsCount(string trophyRoadId) { }

	private int GetEventPoints(string trophyRoadId) { }

	public override float GetEventProgress(string trophyRoadId) { }

	public override int GetHoursToEnd(string trophyRoadId) { }

	public override string GetLastTimeText(string trophyRoadId) { }

	public override int GetNextLevel(string trophyRoadId) { }

	public override IDataModelMission GetNextRewardMission(string trophyRoadId) { }

	private int GetPointsToComplete(string trophyRoadId) { }

	public override int GetRewardLevel(string trophyRoadId, string rewardId) { }

	public override IReadOnlyList<IDataModelMission> GetRewardMissions(string trophyRoadId) { }

	public override string GetTrophyRoadBySoftCurrency(string softCurrencyId) { }

	private IReadOnlyList<IDataModelMission> GetUncollectedMissions(string trophyRoadId) { }

	public override List<IDataModelMission> GetUncompletedSpecialRewardMissions(string trophyRoadId) { }

	public override bool IsCompleted(string trophyRoadId) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	private void OnMissionComplete(IEventBase baseEvent) { }

	private void OnMissionStatusChanged(IConfigMission missionConfig) { }

	private void OnMissionStatusChanged(DataModelMission missionModel) { }

	private void OnMissionStatusChanged(IEventBase baseEvent) { }

	private void OnSoftCurrencyChanged(IEventBase baseEvent) { }

	public override void OpenWindow(string trophyRoadId, Action onInfoButtonClick, Action onShopButtonClick, IConfigLiveOpsEvent shopEventConfig) { }

	[AsyncStateMachine(typeof(<PrepareConfigs>d__67))]
	private UniTask PrepareConfigs() { }

	[CompilerGenerated]
	public override void remove_OnScoreChanged(Action<String> value) { }

	public override void ShowBonusRewardPopUp(string trophyRoadId) { }

	public override void ShowCollectedPopUp(string trophyRoadId, RectTransform rectTransform) { }

	public override void ShowLootPopUp(string trophyRoadId, IDataModelItem loot, int index) { }

	public override void ShowTransitionPopUp(string trophyRoadId) { }

	public override LocalizationValidationResult ValidateLocalizations(ILocalization localization) { }

}

