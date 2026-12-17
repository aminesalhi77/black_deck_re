namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureRewards : IFeature
{

	public event Action OnActivityRewardReady
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnActivityRewardTimerChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnClaimActivityReward
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnClaimDailyReward
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnResetActivityRewards
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public IReadOnlyList<IActivityRewardConfig> ActivityRewardConfigs
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelRewardActivity> ActivityRewards
	{
		 get { } //Length: 0
	}

	public int CurrentDailyRewardDay
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelRewardDaily> DailyRewards
	{
		 get { } //Length: 0
	}

	public int DailyRewardsBlockDays
	{
		 get { } //Length: 0
	}

	public int DailyRewardsLineDays
	{
		 get { } //Length: 0
	}

	public bool IsAvailableDailyReward
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnActivityRewardReady(Action value) { }

	[CompilerGenerated]
	public void add_OnActivityRewardTimerChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnClaimActivityReward(Action value) { }

	[CompilerGenerated]
	public void add_OnClaimDailyReward(Action value) { }

	[CompilerGenerated]
	public void add_OnResetActivityRewards(Action value) { }

	public UniTask<IReadOnlyList`1<IDataModelItem>> ClaimActivityReward(int index, CancellationToken token) { }

	public UniTask<IReadOnlyList`1<IDataModelItem>> ClaimActivityRewardNow(int index, CancellationToken token) { }

	public UniTask<IReadOnlyList`1<IDataModelItem>> ClaimDailyReward(CancellationToken token) { }

	public IReadOnlyList<IDataModelItem> GenerateLoot(IReadOnlyList<IDataLootConfig> configs) { }

	public IReadOnlyList<IActivityRewardConfig> get_ActivityRewardConfigs() { }

	public IReadOnlyList<IDataModelRewardActivity> get_ActivityRewards() { }

	public int get_CurrentDailyRewardDay() { }

	public IReadOnlyList<IDataModelRewardDaily> get_DailyRewards() { }

	public int get_DailyRewardsBlockDays() { }

	public int get_DailyRewardsLineDays() { }

	public bool get_IsAvailableDailyReward() { }

	public int GetActivityRewardCount() { }

	public TimeSpan GetActivityRewardNextTime() { }

	public DateTime GetActivityRewardsResetTime() { }

	public IReadOnlyList<IDataModelItem> GetRewardRankUp(int rank) { }

	public bool IsAvailableActivityReward(int index) { }

	public IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards) { }

	[CompilerGenerated]
	public void remove_OnActivityRewardReady(Action value) { }

	[CompilerGenerated]
	public void remove_OnActivityRewardTimerChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnClaimActivityReward(Action value) { }

	[CompilerGenerated]
	public void remove_OnClaimDailyReward(Action value) { }

	[CompilerGenerated]
	public void remove_OnResetActivityRewards(Action value) { }

	public IReadOnlyList<IDataModelItem> RemoveDisableInterstitialAds(IReadOnlyList<IDataModelItem> rewards) { }

	public IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards) { }

}

