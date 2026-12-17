namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureTrophyRoad : IFeature
{

	public event Action<String> OnScoreChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnScoreChanged(Action<String> value) { }

	public UniTask ClaimBonusRewards(string trophyRoadId, CancellationToken token) { }

	public UniTask ClaimReward(IDataModelMission reward, CancellationToken token) { }

	public int GetAlertCount(string trophyRoadId) { }

	public List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs() { }

	public string GetAlternativeTimeText(string trophyRoadId) { }

	public int GetBonusRewardsCount(string trophyRoadId) { }

	public float GetEventProgress(string trophyRoadId) { }

	public int GetHoursToEnd(string trophyRoadId) { }

	public string GetLastTimeText(string trophyRoadId) { }

	public int GetNextLevel(string trophyRoadId) { }

	public IDataModelMission GetNextRewardMission(string trophyRoadId) { }

	public int GetRewardLevel(string trophyRoadId, string rewardId) { }

	public IReadOnlyList<IDataModelMission> GetRewardMissions(string trophyRoadId) { }

	public string GetTrophyRoadBySoftCurrency(string softCurrencyId) { }

	public List<IDataModelMission> GetUncompletedSpecialRewardMissions(string trophyRoadId) { }

	public bool IsCompleted(string trophyRoadId) { }

	[NullableContext(2)]
	public void OpenWindow(string trophyRoadId, Action onInfoButtonClick, Action onShopButtonClick, IConfigLiveOpsEvent shopEventConfig) { }

	[CompilerGenerated]
	public void remove_OnScoreChanged(Action<String> value) { }

	public void ShowBonusRewardPopUp(string trophyRoadId) { }

	public void ShowCollectedPopUp(string trophyRoadId, RectTransform rectTransform) { }

	public void ShowLootPopUp(string trophyRoadId, IDataModelItem loot, int index) { }

	public void ShowTransitionPopUp(string trophyRoadId) { }

}

