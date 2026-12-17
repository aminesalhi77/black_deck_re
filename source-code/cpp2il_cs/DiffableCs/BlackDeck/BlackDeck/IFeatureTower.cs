namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureTower : IFeature
{

	public int CurrentTowerFloor
	{
		 get { } //Length: 0
	}

	public int CurrentTowerProgress
	{
		 get { } //Length: 0
	}

	public bool IsCanPlay
	{
		 get { } //Length: 0
	}

	public int LastKills
	{
		 get { } //Length: 0
	}

	public int LastTowerProgress
	{
		 get { } //Length: 0
	}

	public bool RewardWindowShown
	{
		 get { } //Length: 0
	}

	public int StartCheckPoint
	{
		 get { } //Length: 0
	}

	public int StartTowerFloor
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int StartTowerKills
	{
		 get { } //Length: 0
	}

	public int StartTowerMax
	{
		 get { } //Length: 0
	}

	public int TowerMaxFloor
	{
		 get { } //Length: 0
	}

	public int TowerMaxProgress
	{
		 get { } //Length: 0
	}

	public int TowerStartProgress
	{
		 get { } //Length: 0
	}

	public void AddTowerEnemyKill() { }

	public List<ITowerCardID> CardIdsOnCheckpoint(int checkPointID, bool canGenerateBoss = true) { }

	public TowerCheckpointClearedRequest CreateCheckpointClearedRequest(int checkPoint) { }

	public TowerFinishBattleRequest CreateFinishRequest(int checkPoint) { }

	public int get_CurrentTowerFloor() { }

	public int get_CurrentTowerProgress() { }

	public bool get_IsCanPlay() { }

	public int get_LastKills() { }

	public int get_LastTowerProgress() { }

	public bool get_RewardWindowShown() { }

	public int get_StartCheckPoint() { }

	public int get_StartTowerFloor() { }

	public int get_StartTowerKills() { }

	public int get_StartTowerMax() { }

	public int get_TowerMaxFloor() { }

	public int get_TowerMaxProgress() { }

	public int get_TowerStartProgress() { }

	public IReadOnlyList<IDataModelItem> GetAllLoot() { }

	public int GetCardCategory(string inId) { }

	public int GetCardTowerLevel(int checkPointId, int floorNum, string cardId) { }

	public IEventTowerCheckPoint GetCheckPoint(int num) { }

	public List<IDataModelItem> GetChestFinalReward() { }

	public IEventTowerFloor GetEventTowerFloor(int num) { }

	public List<IDeckCard> GetTowerDeckCards(bool generateNew) { }

	public UniTask InitializeFields(CancellationToken token) { }

	public void OnCardDestroyed(IBattleCard card, CancellationToken token) { }

	public void OnCloseRewardWindow() { }

	public void OnEnemyCardAddedOnField(ref IBattleCard card) { }

	public void OnTowerLevelWillStart(int towerFloor) { }

	public int ProgressToTowerFloor(int inProgress) { }

	public void set_StartTowerFloor(int value) { }

	public void SetGeneratedReward(IDataModelTowerLoot inRewards) { }

	public void SetStartEnemyDeck(IEnumerable<IBattleCard> inDeck) { }

	public void SetupNewTowerEvent() { }

	public UniTask ShowConnectedLootPopUp(CancellationToken token) { }

	public int TowerFloorToProgress(int floor) { }

}

