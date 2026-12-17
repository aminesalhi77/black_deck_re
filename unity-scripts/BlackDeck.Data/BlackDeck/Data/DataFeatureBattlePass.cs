using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureBattlePass : DataFeatureBase
{
	private DataFeatureLiveOps _dataFeatureLiveOps;

	private DataFeatureRank _dataFeatureRanks;

	private IDataAnalytics _analytics;

	public IReadOnlyDictionary<int, List<IDataModelMission>> MissionsByLevel;

	public IConfigLiveOpsEvent? SeasonConfig { get; set; }

	public IDataModelLiveOps? SeasonData { get; set; }

	public IConfigLiveOpsEvent? TournamentConfig { get; set; }

	public IDataModelLiveOps? TournamentData { get; set; }

	public bool IsDefaultPass { get; set; }

	public bool IsPremiumPass { get; set; }

	public int CurrentLevel { get; set; }

	public int FirstBonusLevel => 0;

	internal override void OnInitialize(IDataContext context)
	{
	}

	public IReadOnlyList<IDataModelMission> GetUncollectedMissions(string battlePassId, IDataModelLiveOps eventData, bool isDefaultPurchased, bool isPremiumPurchased)
	{
		return null;
	}

	public bool IsOfferAvailable(string offerId)
	{
		return false;
	}

	public bool IsActive()
	{
		return false;
	}

	public bool IsDisplayMode()
	{
		return false;
	}

	public bool IsCompleted()
	{
		return false;
	}

	public bool IsTournamentActive()
	{
		return false;
	}

	public int GetPoints()
	{
		return 0;
	}

	public int GetMaxLevel()
	{
		return 0;
	}

	public int GetLevelPoints()
	{
		return 0;
	}

	public void InvokeExpReceivedEvent(int count, SourceData source, IGameRandom random, out DataBattlePassTournamentUpdateRequest? battlePassTournamentUpdateRequest, out DataEventBattlePassXpReceived xpReceivedEvent)
	{
		battlePassTournamentUpdateRequest = null;
		xpReceivedEvent = null;
	}

	public int GetLevelRewardIndex(int index)
	{
		return 0;
	}

	public void UpdateTournamentData(int income, SourceData source, out DataBattlePassTournamentUpdateRequest? battlePassTournamentUpdateRequest)
	{
		battlePassTournamentUpdateRequest = null;
	}

	public bool IsTournamentUnlocked()
	{
		return false;
	}

	public void CreateMissionsDictionary(Dictionary<int, List<IDataModelMission>> missionsByLevel)
	{
	}
}
