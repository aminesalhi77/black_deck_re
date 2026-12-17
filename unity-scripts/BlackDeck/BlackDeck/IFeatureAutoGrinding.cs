using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureAutoGrinding : IFeature
{
	AutoGrindingState State { get; }

	bool IsActiveGrindingState { get; }

	bool DontStopFightIfDefeat { get; set; }

	bool DontStopFightIfMaxLevel { get; set; }

	bool AutoRefillStamina { get; set; }

	int BattleSettingCount { get; set; }

	int BattleCount { get; }

	int BattleCompleteCount { get; }

	int BattleWinsCount { get; }

	int BattleLosesCount { get; }

	IReadOnlyList<int> EquipmentsRankParams { get; }

	IReadOnlyList<IDeckCard> Cards { get; }

	IReadOnlyList<IDataModelItem> LevelLoot { get; }

	IReadOnlyDictionary<string, ICardLevelProgress> CardUpgradeProgresses { get; }

	bool StateEquipmentsRankParam(int param);

	void SetEquipmentsRankParams(int param);

	void SetEquipmentsRankParamsMin();

	void SetEquipmentsRankParamsMax();

	void ResetParameters();

	int GetSkipTicketCount();

	int GetStaminaCount();

	int GetStaminaCostByMode();

	int GetFullStaminaCostByMode(int battleCount);

	bool IsPossibleStart();

	UniTask<int> TryStartGrinding(bool full, bool isUI, CancellationToken token);

	void TryContinueGrinding(bool isShowStateWindow = true);

	void TryStopGrinding();

	void TryCancelGrindingOnClickAutoPlay();

	void OnBattleVictory();

	void OnBattleDefeat();

	void TryCancelGrindingOnAllCardMaxLevel();

	void SaveBattleData(IReadOnlyList<IDataModelItem> loot, CampaignFinishBattleRequest request);

	void SaveBattleData(DungeonsFinishBattleRequest request);

	UniTask InstantBattles(CancellationToken token);
}
