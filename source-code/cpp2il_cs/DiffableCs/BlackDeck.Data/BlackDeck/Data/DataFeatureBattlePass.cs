namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(2)]
public class DataFeatureBattlePass : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigMission, Int32> <>9__42_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <GetMaxLevel>b__42_0(IConfigMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		[Nullable(0)]
		public IDataModelLiveOps eventData; //Field offset: 0x10

		public <>c__DisplayClass35_0() { }

		[NullableContext(0)]
		internal bool <GetUncollectedMissions>b__0(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <GetUncollectedMissions>b__1(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <GetUncollectedMissions>b__2(IDataModelMission m) { }

	}

	[Nullable(1)]
	private DataFeatureLiveOps _dataFeatureLiveOps; //Field offset: 0x20
	[Nullable(1)]
	private DataFeatureRank _dataFeatureRanks; //Field offset: 0x28
	[Nullable(1)]
	private IDataAnalytics _analytics; //Field offset: 0x30
	[CompilerGenerated]
	private IConfigLiveOpsEvent <SeasonConfig>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private IDataModelLiveOps <SeasonData>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private IConfigLiveOpsEvent <TournamentConfig>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private IDataModelLiveOps <TournamentData>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IsDefaultPass>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsPremiumPass>k__BackingField; //Field offset: 0x59
	[CompilerGenerated]
	private int <CurrentLevel>k__BackingField; //Field offset: 0x5C
	[Nullable(1)]
	public IReadOnlyDictionary<Int32, List`1<IDataModelMission>> MissionsByLevel; //Field offset: 0x60

	public int CurrentLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int FirstBonusLevel
	{
		 get { } //Length: 300
	}

	public bool IsDefaultPass
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool IsPremiumPass
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public IConfigLiveOpsEvent SeasonConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IDataModelLiveOps SeasonData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IConfigLiveOpsEvent TournamentConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IDataModelLiveOps TournamentData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DataFeatureBattlePass() { }

	[NullableContext(1)]
	public void CreateMissionsDictionary(Dictionary<Int32, List`1<IDataModelMission>> missionsByLevel) { }

	[CompilerGenerated]
	public int get_CurrentLevel() { }

	public int get_FirstBonusLevel() { }

	[CompilerGenerated]
	public bool get_IsDefaultPass() { }

	[CompilerGenerated]
	public bool get_IsPremiumPass() { }

	[CompilerGenerated]
	public IConfigLiveOpsEvent get_SeasonConfig() { }

	[CompilerGenerated]
	public IDataModelLiveOps get_SeasonData() { }

	[CompilerGenerated]
	public IConfigLiveOpsEvent get_TournamentConfig() { }

	[CompilerGenerated]
	public IDataModelLiveOps get_TournamentData() { }

	public int GetLevelPoints() { }

	public int GetLevelRewardIndex(int index) { }

	public int GetMaxLevel() { }

	public int GetPoints() { }

	[NullableContext(1)]
	public IReadOnlyList<IDataModelMission> GetUncollectedMissions(string battlePassId, IDataModelLiveOps eventData, bool isDefaultPurchased, bool isPremiumPurchased) { }

	[NullableContext(1)]
	public void InvokeExpReceivedEvent(int count, SourceData source, IGameRandom random, out DataBattlePassTournamentUpdateRequest battlePassTournamentUpdateRequest, out DataEventBattlePassXpReceived xpReceivedEvent) { }

	public bool IsActive() { }

	public bool IsCompleted() { }

	public bool IsDisplayMode() { }

	[NullableContext(1)]
	public bool IsOfferAvailable(string offerId) { }

	public bool IsTournamentActive() { }

	public bool IsTournamentUnlocked() { }

	[NullableContext(1)]
	internal virtual void OnInitialize(IDataContext context) { }

	[CompilerGenerated]
	public void set_CurrentLevel(int value) { }

	[CompilerGenerated]
	public void set_IsDefaultPass(bool value) { }

	[CompilerGenerated]
	public void set_IsPremiumPass(bool value) { }

	[CompilerGenerated]
	public void set_SeasonConfig(IConfigLiveOpsEvent value) { }

	[CompilerGenerated]
	public void set_SeasonData(IDataModelLiveOps value) { }

	[CompilerGenerated]
	public void set_TournamentConfig(IConfigLiveOpsEvent value) { }

	[CompilerGenerated]
	public void set_TournamentData(IDataModelLiveOps value) { }

	public void UpdateTournamentData(int income, SourceData source, out DataBattlePassTournamentUpdateRequest battlePassTournamentUpdateRequest) { }

}

