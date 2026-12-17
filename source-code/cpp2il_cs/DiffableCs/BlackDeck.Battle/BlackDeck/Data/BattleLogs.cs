namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class BattleLogs : IBattleLogs
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__32_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<BigNumber, IBattleCard, BigNumber> <>9__42_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<BigNumber, IBattleCard, BigNumber> <>9__42_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__44_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<KeyValuePair`2<IBattleCard, BattleStats>, Boolean> <>9__47_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<KeyValuePair`2<IBattleCard, BattleStats>, Boolean> <>9__47_1; //Field offset: 0x30
		[Nullable(0)]
		public static Func<KeyValuePair`2<IBattleCard, BattleStats>, Boolean> <>9__48_0; //Field offset: 0x38
		[Nullable(0)]
		public static Func<KeyValuePair`2<IBattleCard, BattleStats>, Boolean> <>9__48_1; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <.ctor>b__32_0(IBattleCard card) { }

		[NullableContext(0)]
		internal bool <CreateCardsDeckObject>b__44_0(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <FoilCards>b__48_0(KeyValuePair<IBattleCard, BattleStats> card) { }

		[NullableContext(0)]
		internal bool <FoilCards>b__48_1(KeyValuePair<IBattleCard, BattleStats> card) { }

		internal BigNumber <GenerateBattleLog>b__42_0(BigNumber current, IBattleCard friendCard) { }

		internal BigNumber <GenerateBattleLog>b__42_1(BigNumber current, IBattleCard enemyCard) { }

		[NullableContext(0)]
		internal bool <HaveDeadCards>b__47_0(KeyValuePair<IBattleCard, BattleStats> card) { }

		[NullableContext(0)]
		internal bool <HaveDeadCards>b__47_1(KeyValuePair<IBattleCard, BattleStats> card) { }

	}

	[Nullable(0)]
	private class BattleStats : IBattleStats
	{
		[CompilerGenerated]
		private int <TurnEntered>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private int <Attacked>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private int <WasAttacked>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private bool <CardWasDead>k__BackingField; //Field offset: 0x1C
		[CompilerGenerated]
		private bool <WasRevived>k__BackingField; //Field offset: 0x1D
		[CompilerGenerated]
		private int <TurnWhenDied>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private List<String> <LastAttackingCardTags>k__BackingField; //Field offset: 0x28

		public override int Attacked
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public override bool CardWasDead
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 12
		}

		public List<String> LastAttackingCardTags
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public override int TurnEntered
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public override int TurnWhenDied
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public override int WasAttacked
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public bool WasRevived
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 12
		}

		public BattleStats() { }

		[CompilerGenerated]
		public override int get_Attacked() { }

		[CompilerGenerated]
		public override bool get_CardWasDead() { }

		[CompilerGenerated]
		public List<String> get_LastAttackingCardTags() { }

		[CompilerGenerated]
		public override int get_TurnEntered() { }

		[CompilerGenerated]
		public override int get_TurnWhenDied() { }

		[CompilerGenerated]
		public override int get_WasAttacked() { }

		[CompilerGenerated]
		public bool get_WasRevived() { }

		[CompilerGenerated]
		public void set_Attacked(int value) { }

		[CompilerGenerated]
		public void set_CardWasDead(bool value) { }

		[CompilerGenerated]
		public void set_LastAttackingCardTags(List<String> value) { }

		[CompilerGenerated]
		public void set_TurnEntered(int value) { }

		[CompilerGenerated]
		public void set_TurnWhenDied(int value) { }

		[CompilerGenerated]
		public void set_WasAttacked(int value) { }

		[CompilerGenerated]
		public void set_WasRevived(bool value) { }

	}

	[Nullable(0)]
	private class DeadResult : IBattleDataDeadResult
	{
		[CompilerGenerated]
		private string <CardConfigId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private IReadOnlyList<String> <LastAttackingCardTags>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private int <TurnWhenDied>k__BackingField; //Field offset: 0x20

		public override string CardConfigId
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public override IReadOnlyList<String> LastAttackingCardTags
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public override int TurnWhenDied
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public DeadResult(IBattleCard card, IReadOnlyList<String> lastAttackingCardTags, int turnWhenDied) { }

		[CompilerGenerated]
		public override string get_CardConfigId() { }

		[CompilerGenerated]
		public override IReadOnlyList<String> get_LastAttackingCardTags() { }

		[CompilerGenerated]
		public override int get_TurnWhenDied() { }

		[CompilerGenerated]
		public void set_CardConfigId(string value) { }

		[CompilerGenerated]
		public void set_LastAttackingCardTags(IReadOnlyList<String> value) { }

		[CompilerGenerated]
		public void set_TurnWhenDied(int value) { }

	}

	private readonly DateTime _battleStartTime; //Field offset: 0x10
	private readonly Dictionary<IBattleCard, BattleStats> _friendsCardsStats; //Field offset: 0x18
	private readonly Dictionary<IBattleCard, BattleStats> _enemiesCardsStats; //Field offset: 0x20
	private readonly List<IBattleCardEffect> _appliedEffect; //Field offset: 0x28
	private GameMode _gameMode; //Field offset: 0x30
	private BigNumber _allDeckBasePower; //Field offset: 0x38
	[CompilerGenerated]
	private bool <BossInLevel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private BigNumber <StartDeckPowerAlly>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private BigNumber <StartDeckPowerEnemy>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly int <AllyDeckCardsCount>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly int <AllyDeckEquipedCardsCount>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private readonly int <AllyDeckEquipAmount>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly double <AllyDeckNonEquipPower>k__BackingField; //Field offset: 0x80

	public override double AllyDeckBasePower
	{
		 get { } //Length: 88
	}

	public override int AllyDeckCardsCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int AllyDeckEquipAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int AllyDeckEquipedCardsCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override double AllyDeckNonEquipPower
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool BossInLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override BigNumber StartDeckPowerAlly
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public override BigNumber StartDeckPowerEnemy
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public BattleLogs(IReadOnlyList<IBattleCard> startCardsAlly, IReadOnlyList<IBattleCard> startCardsEnemy, bool sendAnalytics, GameMode mode) { }

	public override void AddGuildBossCard(IBattleCard card) { }

	public override void AddStartGuildBossCards(IReadOnlyList<IBattleCard> startCards) { }

	private JObject CreateCardObject(Dictionary<IBattleCard, BattleStats> cardsInDeck, IBattleCard card) { }

	private JObject CreateCardsDeckObject(Dictionary<IBattleCard, BattleStats> cardsInDeck) { }

	public override int FoilCards(BattleTeamType teamType) { }

	public override Dictionary<String, Object> GenerateBattleLog(IReadOnlyList<IBattleCard> friendsCards, IReadOnlyList<IBattleCard> enemiesCards) { }

	public override double get_AllyDeckBasePower() { }

	[CompilerGenerated]
	public override int get_AllyDeckCardsCount() { }

	[CompilerGenerated]
	public override int get_AllyDeckEquipAmount() { }

	[CompilerGenerated]
	public override int get_AllyDeckEquipedCardsCount() { }

	[CompilerGenerated]
	public override double get_AllyDeckNonEquipPower() { }

	[CompilerGenerated]
	public override bool get_BossInLevel() { }

	[CompilerGenerated]
	public override BigNumber get_StartDeckPowerAlly() { }

	[CompilerGenerated]
	public override BigNumber get_StartDeckPowerEnemy() { }

	public override IReadOnlyList<IBattleCardEffect> GetCardsAppliedEffects() { }

	public override JObject GetCardsDeckObject(BattleTeamType battleTeamType) { }

	public override IReadOnlyList<IBattleDataDeadResult> GetDeadEnemyCards() { }

	public override bool HaveDeadCards(BattleTeamType teamType) { }

	public override int MinimumCardLevel(BattleTeamType teamType) { }

	public override void OnCardApplyEffect(IBattleCardEffect effect) { }

	public override void OnCardAttack(IBattleCard attackCard, IBattleCard defendCard) { }

	public override void OnCardDead(IBattleCard card, int turnNumber) { }

	public override void OnCardRevived(IBattleCard card) { }

	[CompilerGenerated]
	public override void set_BossInLevel(bool value) { }

	[CompilerGenerated]
	public override void set_StartDeckPowerAlly(BigNumber value) { }

	[CompilerGenerated]
	public override void set_StartDeckPowerEnemy(BigNumber value) { }

	public override void SetTurnEntered(IBattleCard inCard, BattleTeamType team, int turn) { }

}

