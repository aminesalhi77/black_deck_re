namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureAutoGrinding : IFeature
{

	public bool AutoRefillStamina
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int BattleCompleteCount
	{
		 get { } //Length: 0
	}

	public int BattleCount
	{
		 get { } //Length: 0
	}

	public int BattleLosesCount
	{
		 get { } //Length: 0
	}

	public int BattleSettingCount
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int BattleWinsCount
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDeckCard> Cards
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, ICardLevelProgress> CardUpgradeProgresses
	{
		 get { } //Length: 0
	}

	public bool DontStopFightIfDefeat
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool DontStopFightIfMaxLevel
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IReadOnlyList<Int32> EquipmentsRankParams
	{
		 get { } //Length: 0
	}

	public bool IsActiveGrindingState
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelItem> LevelLoot
	{
		 get { } //Length: 0
	}

	public AutoGrindingState State
	{
		 get { } //Length: 0
	}

	public bool get_AutoRefillStamina() { }

	public int get_BattleCompleteCount() { }

	public int get_BattleCount() { }

	public int get_BattleLosesCount() { }

	public int get_BattleSettingCount() { }

	public int get_BattleWinsCount() { }

	public IReadOnlyList<IDeckCard> get_Cards() { }

	public IReadOnlyDictionary<String, ICardLevelProgress> get_CardUpgradeProgresses() { }

	public bool get_DontStopFightIfDefeat() { }

	public bool get_DontStopFightIfMaxLevel() { }

	public IReadOnlyList<Int32> get_EquipmentsRankParams() { }

	public bool get_IsActiveGrindingState() { }

	public IReadOnlyList<IDataModelItem> get_LevelLoot() { }

	public AutoGrindingState get_State() { }

	public int GetFullStaminaCostByMode(int battleCount) { }

	public int GetSkipTicketCount() { }

	public int GetStaminaCostByMode() { }

	public int GetStaminaCount() { }

	public UniTask InstantBattles(CancellationToken token) { }

	public bool IsPossibleStart() { }

	public void OnBattleDefeat() { }

	public void OnBattleVictory() { }

	public void ResetParameters() { }

	public void SaveBattleData(IReadOnlyList<IDataModelItem> loot, CampaignFinishBattleRequest request) { }

	public void SaveBattleData(DungeonsFinishBattleRequest request) { }

	public void set_AutoRefillStamina(bool value) { }

	public void set_BattleSettingCount(int value) { }

	public void set_DontStopFightIfDefeat(bool value) { }

	public void set_DontStopFightIfMaxLevel(bool value) { }

	public void SetEquipmentsRankParams(int param) { }

	public void SetEquipmentsRankParamsMax() { }

	public void SetEquipmentsRankParamsMin() { }

	public bool StateEquipmentsRankParam(int param) { }

	public void TryCancelGrindingOnAllCardMaxLevel() { }

	public void TryCancelGrindingOnClickAutoPlay() { }

	public void TryContinueGrinding(bool isShowStateWindow = true) { }

	[NullableContext(0)]
	public UniTask<Int32> TryStartGrinding(bool full, bool isUI, CancellationToken token) { }

	public void TryStopGrinding() { }

}

