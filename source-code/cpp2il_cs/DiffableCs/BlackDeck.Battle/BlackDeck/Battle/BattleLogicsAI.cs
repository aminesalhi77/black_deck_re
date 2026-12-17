namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleLogicsAI : IBattleLogicsAI
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<BattleMoveResult, BigNumber> <>9__20_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<BattleMoveResult, BigNumber> <>9__20_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__21_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<BattleMoveResult, Boolean> <>9__22_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__23_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__23_1; //Field offset: 0x30
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__23_2; //Field offset: 0x38
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__23_3; //Field offset: 0x40
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__23_6; //Field offset: 0x48
		[Nullable(0)]
		public static Func<IBattleCard, Boolean> <>9__23_7; //Field offset: 0x50
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__26_0; //Field offset: 0x58
		[Nullable(0)]
		public static Func<IBattleCard, BigNumber> <>9__27_0; //Field offset: 0x60

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal BigNumber <CalculateAttackBalance>b__27_0(IBattleCard card) { }

		[NullableContext(0)]
		internal BigNumber <CalculateTargetBalance>b__26_0(IBattleCard card) { }

		[NullableContext(0)]
		internal BigNumber <ChoiceMove>b__20_0(BattleMoveResult x) { }

		[NullableContext(0)]
		internal BigNumber <ChoiceMove>b__20_1(BattleMoveResult x) { }

		[NullableContext(0)]
		internal BigNumber <GenerateBaseMoveResult>b__23_0(IBattleCard c) { }

		[NullableContext(0)]
		internal BigNumber <GenerateBaseMoveResult>b__23_1(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <GenerateBaseMoveResult>b__23_2(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <GenerateBaseMoveResult>b__23_3(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <GenerateBaseMoveResult>b__23_6(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <GenerateBaseMoveResult>b__23_7(IBattleCard c) { }

		[NullableContext(0)]
		internal bool <UpdateCards>b__21_0(IBattleCard item) { }

		[NullableContext(0)]
		internal bool <UpdateVariation>b__22_0(BattleMoveResult moveResult) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public BattleLogicsAI <>4__this; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<String> where; //Field offset: 0x18
		[Nullable(0)]
		public IBattleCardAbilityBase ability; //Field offset: 0x20

		public <>c__DisplayClass27_0() { }

		[NullableContext(0)]
		internal bool <CalculateAttackBalance>b__1(IBattleCardEffect c) { }

	}

	private readonly BattleLogics _controller; //Field offset: 0x10
	private List<BattleMoveResult> _moveResults; //Field offset: 0x18
	private List<IBattleCard> _attackCards; //Field offset: 0x20
	private List<IBattleCard> _targetCards; //Field offset: 0x28
	[CompilerGenerated]
	private IDataAI <ConfigBot>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private IDataAI <ConfigPlayer>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private IBattleMoveResult <BestMove>k__BackingField; //Field offset: 0x40

	public override IReadOnlyList<IBattleMoveResult> AllMoves
	{
		 get { } //Length: 8
	}

	public private override IBattleMoveResult BestMove
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override IDataAI ConfigBot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IDataAI ConfigPlayer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public BattleLogicsAI(BattleLogics controller) { }

	[CompilerGenerated]
	private bool <ChoiceMove>b__20_2(BattleMoveResult item) { }

	[CompilerGenerated]
	private bool <ChoiceMove>b__20_3(BattleMoveResult item) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GenerateBaseMoveResult>b__23_4(IBattleCard c) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GenerateBaseMoveResult>b__23_5(IBattleCard c) { }

	private void CalculateAttackBalance(BattleMoveResult result) { }

	public override void CalculateMoves(BattleTeamType team, int turnNumber) { }

	private void CalculateTargetBalance(BattleMoveResult result) { }

	private void CalculationVariation(BattleMoveResult result) { }

	private IBattleMoveResult ChoiceMove(IDataAI config, int turnNumber) { }

	private void GenerateBaseMoveResult(BattleTeamType team) { }

	public override IReadOnlyList<IBattleMoveResult> get_AllMoves() { }

	[CompilerGenerated]
	public override IBattleMoveResult get_BestMove() { }

	[CompilerGenerated]
	public override IDataAI get_ConfigBot() { }

	[CompilerGenerated]
	public override IDataAI get_ConfigPlayer() { }

	private BigNumber GetCardsBalance(IEnumerable<IBattleCard> cards, BigNumber minHp) { }

	[CompilerGenerated]
	private void set_BestMove(IBattleMoveResult value) { }

	[CompilerGenerated]
	public override void set_ConfigBot(IDataAI value) { }

	[CompilerGenerated]
	public override void set_ConfigPlayer(IDataAI value) { }

	private void UpdateCards(BattleTeamType team) { }

	private void UpdateVariation(BattleTeamType team) { }

}

