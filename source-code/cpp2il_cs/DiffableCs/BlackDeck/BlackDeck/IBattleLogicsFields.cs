namespace BlackDeck;

[NullableContext(1)]
public interface IBattleLogicsFields
{

	public IBattleCard AllyAltar
	{
		 get { } //Length: 0
	}

	public int AllyAltarHP
	{
		 get { } //Length: 0
	}

	public int AllyAltarResultHP
	{
		 get { } //Length: 0
	}

	public int AllyAltarStartHP
	{
		 get { } //Length: 0
	}

	public IBattleCard EnemyAltar
	{
		 get { } //Length: 0
	}

	public int EnemyAltarHP
	{
		 get { } //Length: 0
	}

	public int EnemyAltarStartFullHp
	{
		 get { } //Length: 0
	}

	public int EnemyAltarStartHp
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IBattleCard> GetAlliesCards
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IBattleCard> GetEnemiesCards
	{
		 get { } //Length: 0
	}

	public IConfigGuildBoss GuildBoss
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IBattleCard GuildBossCard
	{
		 get { } //Length: 0
	}

	public long GuildBossDamage
	{
		 get { } //Length: 0
	}

	public IConfigGuildBossDifficulty GuildBossDifficulty
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public long GuildBossStartDamage
	{
		 get { } //Length: 0
	}

	public void AddCards(IReadOnlyList<IDeckCard> cards, BattleTeamType team) { }

	public void AllyAltarHPNull() { }

	public void CardResurrect(IBattleCard battleCard) { }

	public void ChangeControl(IBattleCard source, Vector3 sourcePosition, IBattleCard target, Vector3 targetPosition) { }

	public void ChangeControl(IBattleCard battleCard, Vector3 startPosition) { }

	public void ChangeGodsAbilityCooldown(BattleTeamType teamType, int amount) { }

	public void ClearDeck(BattleTeamType team) { }

	public void ClearPosition(IBattleCard card) { }

	public void DestroySpecialCard(IBattleCard card) { }

	public IReadOnlyList<IBattleCard> GenerateSpecialCards(IReadOnlyList<IDeckCard> cards) { }

	public IBattleCard get_AllyAltar() { }

	public int get_AllyAltarHP() { }

	public int get_AllyAltarResultHP() { }

	public int get_AllyAltarStartHP() { }

	public IBattleCard get_EnemyAltar() { }

	public int get_EnemyAltarHP() { }

	public int get_EnemyAltarStartFullHp() { }

	public int get_EnemyAltarStartHp() { }

	public IReadOnlyList<IBattleCard> get_GetAlliesCards() { }

	public IReadOnlyList<IBattleCard> get_GetEnemiesCards() { }

	public IConfigGuildBoss get_GuildBoss() { }

	public IBattleCard get_GuildBossCard() { }

	public long get_GuildBossDamage() { }

	public IConfigGuildBossDifficulty get_GuildBossDifficulty() { }

	public long get_GuildBossStartDamage() { }

	public IReadOnlyList<IBattleCard> GetAllCardsOnDesk() { }

	public int GetAltarTakenDamage(BattleTeamType teamType) { }

	public IReadOnlyList<IBattleCard> GetCardsByAttackPattern(AttackPattern attackPattern, IBattleCard targetCard, int targetsCount) { }

	public IReadOnlyList<IBattleCard> GetCardsByAttackPattern(IBattleCard attackCard, IBattleCard targetCard) { }

	public IReadOnlyList<IBattleCard> GetCardsInDeck(BattleTeamType team) { }

	public int GetCardsInDeckCount(BattleTeamType team) { }

	public IReadOnlyList<IBattleCard> GetCardsOnCache(BattleTeamType team) { }

	public IReadOnlyList<IBattleCard> GetCardsOnDesk(BattleTeamType team) { }

	public IReadOnlyDictionary<String, IBattleCard> GetCardsStarted(BattleTeamType team) { }

	public int GetFreePositionCount(BattleTeamType team) { }

	public int GetGodsAbilityCooldown(BattleTeamType teamType) { }

	public int GetGodsAbilityStep(BattleTeamType teamType) { }

	public int GetGuildBossAbilityCooldown() { }

	public int GetGuildBossAbilityStep() { }

	public IReadOnlyList<IBattleCard> GetGuildBossCards() { }

	public IReadOnlyList<IBattleCard> GetKilledCards(BattleTeamType team) { }

	public int GetMaxPossibleAttackedCards(IBattleCard attackCard) { }

	public int GetNotReadyCardsCount() { }

	public IReadOnlyList<IBattleCard> GetRemainingCard(BattleTeamType team) { }

	public List<IBattleCard> GetTargets(IBattleCardAbilityBase ability, List<IBattleCard> targets, bool isTrigger) { }

	[NullableContext(0)]
	public UniTask<Boolean> GiveCardGuildBoss(IBattleCard battleCard, bool isForceOnDeskState = false) { }

	public void HealAltar(BattleTeamType teamType, int heal) { }

	public void HideAdResurrectCard() { }

	public bool IsCardSquare(IBattleCard card) { }

	public bool IsGodsAbilityAvailable(BattleTeamType teamType) { }

	public void ResetGodsAbilityStep(BattleTeamType teamType, AbilityTriggerType triggerType) { }

	public void set_GuildBoss(IConfigGuildBoss value) { }

	public void set_GuildBossDifficulty(IConfigGuildBossDifficulty value) { }

	public UniTask Summoning(IBattleCardEffect effect, BattleTeamType teamType) { }

	public BattleTeamType SwapTeam(BattleTeamType team) { }

	public void TryAddGodsDamage(IBattleCard card, BigNumber damage, bool isRetaliate = false) { }

	public bool TryAddGuildBossDamage(IBattleCard card, BigNumber damage) { }

	public bool TryPlaceAdResurrectCard(float delay) { }

	public void ValidateGodsAbilityStepAlly() { }

}

