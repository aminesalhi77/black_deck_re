namespace BlackDeck;

[NullableContext(1)]
public interface IBattleLogs
{

	public double AllyDeckBasePower
	{
		 get { } //Length: 0
	}

	public int AllyDeckCardsCount
	{
		 get { } //Length: 0
	}

	public int AllyDeckEquipAmount
	{
		 get { } //Length: 0
	}

	public int AllyDeckEquipedCardsCount
	{
		 get { } //Length: 0
	}

	public double AllyDeckNonEquipPower
	{
		 get { } //Length: 0
	}

	public bool BossInLevel
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public BigNumber StartDeckPowerAlly
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public BigNumber StartDeckPowerEnemy
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void AddGuildBossCard(IBattleCard card) { }

	public void AddStartGuildBossCards(IReadOnlyList<IBattleCard> startCards) { }

	public int FoilCards(BattleTeamType teamType) { }

	public Dictionary<String, Object> GenerateBattleLog(IReadOnlyList<IBattleCard> friendsCards, IReadOnlyList<IBattleCard> enemiesCards) { }

	public double get_AllyDeckBasePower() { }

	public int get_AllyDeckCardsCount() { }

	public int get_AllyDeckEquipAmount() { }

	public int get_AllyDeckEquipedCardsCount() { }

	public double get_AllyDeckNonEquipPower() { }

	public bool get_BossInLevel() { }

	public BigNumber get_StartDeckPowerAlly() { }

	public BigNumber get_StartDeckPowerEnemy() { }

	public IReadOnlyList<IBattleCardEffect> GetCardsAppliedEffects() { }

	public JObject GetCardsDeckObject(BattleTeamType battleTeamType) { }

	public IReadOnlyList<IBattleDataDeadResult> GetDeadEnemyCards() { }

	public bool HaveDeadCards(BattleTeamType teamType) { }

	public int MinimumCardLevel(BattleTeamType teamType) { }

	public void OnCardApplyEffect(IBattleCardEffect effect) { }

	public void OnCardAttack(IBattleCard attackCard, IBattleCard defendCard) { }

	public void OnCardDead(IBattleCard card, int turnNumber) { }

	public void OnCardRevived(IBattleCard card) { }

	public void set_BossInLevel(bool value) { }

	public void set_StartDeckPowerAlly(BigNumber value) { }

	public void set_StartDeckPowerEnemy(BigNumber value) { }

	public void SetTurnEntered(IBattleCard inCard, BattleTeamType team, int turn) { }

}

