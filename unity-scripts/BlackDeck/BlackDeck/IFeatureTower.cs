using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureTower : IFeature
{
	int TowerStartProgress { get; }

	int CurrentTowerFloor { get; }

	int TowerMaxFloor { get; }

	int TowerMaxProgress { get; }

	int StartTowerFloor { get; set; }

	int StartTowerKills { get; }

	int CurrentTowerProgress { get; }

	int StartTowerMax { get; }

	int StartCheckPoint { get; }

	bool IsCanPlay { get; }

	int LastTowerProgress { get; }

	int LastKills { get; }

	bool RewardWindowShown { get; }

	UniTask InitializeFields(CancellationToken token);

	int ProgressToTowerFloor(int inProgress);

	int TowerFloorToProgress(int floor);

	void OnTowerLevelWillStart(int towerFloor);

	void AddTowerEnemyKill();

	List<ITowerCardID> CardIdsOnCheckpoint(int checkPointID, bool canGenerateBoss = true);

	IEventTowerCheckPoint GetCheckPoint(int num);

	int GetCardCategory(string inId);

	IEventTowerFloor GetEventTowerFloor(int num);

	int GetCardTowerLevel(int checkPointId, int floorNum, string cardId);

	void SetGeneratedReward(IDataModelTowerLoot inRewards);

	void SetupNewTowerEvent();

	void SetStartEnemyDeck(IEnumerable<IBattleCard> inDeck);

	List<IDeckCard> GetTowerDeckCards(bool generateNew);

	void OnCardDestroyed(IBattleCard card, CancellationToken token);

	void OnEnemyCardAddedOnField(ref IBattleCard card);

	TowerFinishBattleRequest CreateFinishRequest(int checkPoint);

	TowerCheckpointClearedRequest CreateCheckpointClearedRequest(int checkPoint);

	List<IDataModelItem> GetChestFinalReward();

	UniTask ShowConnectedLootPopUp(CancellationToken token);

	IReadOnlyList<IDataModelItem> GetAllLoot();

	void OnCloseRewardWindow();
}
