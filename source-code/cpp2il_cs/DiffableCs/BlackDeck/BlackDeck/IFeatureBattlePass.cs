namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureBattlePass : IFeature
{

	public event Action<String> OnPassPurchased
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<String> OnSeasonFinished
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<String> OnSeasonStarted
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public int CurrentLevel
	{
		 get { } //Length: 0
	}

	public int FirstBonusLevel
	{
		 get { } //Length: 0
	}

	public bool IsDefaultPass
	{
		 get { } //Length: 0
	}

	public bool IsPremiumPass
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<Int32, List`1<IDataModelMission>> MissionsByLevel
	{
		 get { } //Length: 0
	}

	public int RewardPanelLevel
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public IConfigLiveOpsEvent SeasonConfig
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	[Nullable(2)]
	public IConfigLiveOpsEvent TournamentConfig
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnPassPurchased(Action<String> value) { }

	[CompilerGenerated]
	public void add_OnSeasonFinished(Action<String> value) { }

	[CompilerGenerated]
	public void add_OnSeasonStarted(Action<String> value) { }

	public UniTask ClaimAllProcess(CancellationToken token) { }

	public UniTask ClaimProcess(IDataModelMission mission, int level, CancellationToken token) { }

	public int get_CurrentLevel() { }

	public int get_FirstBonusLevel() { }

	public bool get_IsDefaultPass() { }

	public bool get_IsPremiumPass() { }

	public IReadOnlyDictionary<Int32, List`1<IDataModelMission>> get_MissionsByLevel() { }

	public int get_RewardPanelLevel() { }

	[NullableContext(2)]
	public IConfigLiveOpsEvent get_SeasonConfig() { }

	[NullableContext(2)]
	public IConfigLiveOpsEvent get_TournamentConfig() { }

	public int GetAlertCount() { }

	public float GetCurrentLevelProgress() { }

	public IEventTime GetEventTime() { }

	public int GetLevelPoints() { }

	public int GetLevelRewardIndex(int index) { }

	public int GetMaxLevel() { }

	public int GetNextRewardIndex() { }

	public int GetPoints() { }

	public IConfigLiveOpsEvent GetSeasonByTournamentId(string tournamentId) { }

	public string GetSeasonName() { }

	public int GetTournamentAlertCount() { }

	public IEnumerable<IDataModelMission> GetUnclaimedMissions() { }

	public void Initialize() { }

	public bool IsActive() { }

	public bool IsDisplayMode() { }

	public bool IsLootContainsCardSkin(string cardSkinId) { }

	public bool IsTournamentUnlocked() { }

	[CompilerGenerated]
	public void remove_OnPassPurchased(Action<String> value) { }

	[CompilerGenerated]
	public void remove_OnSeasonFinished(Action<String> value) { }

	[CompilerGenerated]
	public void remove_OnSeasonStarted(Action<String> value) { }

	public void ShowDefaultOfferPopUp() { }

	public void ShowPremiumOfferPopUp() { }

}

