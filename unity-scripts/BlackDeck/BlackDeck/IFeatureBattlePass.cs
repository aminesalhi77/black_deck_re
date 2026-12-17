using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureBattlePass : IFeature
{
	IConfigLiveOpsEvent? SeasonConfig { get; }

	IConfigLiveOpsEvent? TournamentConfig { get; }

	int CurrentLevel { get; }

	int FirstBonusLevel { get; }

	int RewardPanelLevel { get; }

	bool IsDefaultPass { get; }

	bool IsPremiumPass { get; }

	IReadOnlyDictionary<int, List<IDataModelMission>> MissionsByLevel { get; }

	event Action<string> OnPassPurchased;

	event Action<string> OnSeasonStarted;

	event Action<string> OnSeasonFinished;

	bool IsTournamentUnlocked();

	void Initialize();

	bool IsActive();

	IEventTime GetEventTime();

	bool IsDisplayMode();

	int GetPoints();

	int GetLevelPoints();

	int GetMaxLevel();

	int GetNextRewardIndex();

	int GetLevelRewardIndex(int index);

	float GetCurrentLevelProgress();

	void ShowPremiumOfferPopUp();

	void ShowDefaultOfferPopUp();

	string GetSeasonName();

	UniTask ClaimProcess(IDataModelMission mission, int level, CancellationToken token);

	UniTask ClaimAllProcess(CancellationToken token);

	IEnumerable<IDataModelMission> GetUnclaimedMissions();

	IConfigLiveOpsEvent GetSeasonByTournamentId(string tournamentId);

	bool IsLootContainsCardSkin(string cardSkinId);

	int GetAlertCount();

	int GetTournamentAlertCount();
}
