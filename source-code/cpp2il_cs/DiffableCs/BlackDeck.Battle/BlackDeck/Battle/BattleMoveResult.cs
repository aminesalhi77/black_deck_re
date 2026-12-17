namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleMoveResult : IBattleMoveResult
{
	private BigNumber _attackBalanceStart; //Field offset: 0x10
	[CompilerGenerated]
	private BigNumber <AttackBalanceResult>k__BackingField; //Field offset: 0x20
	private BigNumber _targetBalanceStart; //Field offset: 0x30
	[CompilerGenerated]
	private BigNumber <TargetBalanceResult>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private IBattleCard <AttackCard>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private IBattleCard <TargetCard>k__BackingField; //Field offset: 0x58
	private float _targetAggressiveness; //Field offset: 0x60

	public override BigNumber AttackBalanceDiff
	{
		 get { } //Length: 116
	}

	public override BigNumber AttackBalanceResult
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public private override IBattleCard AttackCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override BigNumber Result
	{
		 get { } //Length: 164
	}

	public override BigNumber TargetBalanceDiff
	{
		 get { } //Length: 116
	}

	public override BigNumber TargetBalanceResult
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public private override IBattleCard TargetCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public BattleMoveResult(IBattleCard attackCard, IBattleCard targetCard) { }

	public BattleMoveResult(BigNumber attackBalanceStart, BigNumber targetBalanceStart, IBattleCard attackCard, IBattleCard targetCard, float targetAggressiveness) { }

	public override BigNumber get_AttackBalanceDiff() { }

	[CompilerGenerated]
	public override BigNumber get_AttackBalanceResult() { }

	[CompilerGenerated]
	public override IBattleCard get_AttackCard() { }

	public override BigNumber get_Result() { }

	public override BigNumber get_TargetBalanceDiff() { }

	[CompilerGenerated]
	public override BigNumber get_TargetBalanceResult() { }

	[CompilerGenerated]
	public override IBattleCard get_TargetCard() { }

	[CompilerGenerated]
	public void set_AttackBalanceResult(BigNumber value) { }

	[CompilerGenerated]
	private void set_AttackCard(IBattleCard value) { }

	[CompilerGenerated]
	public void set_TargetBalanceResult(BigNumber value) { }

	[CompilerGenerated]
	private void set_TargetCard(IBattleCard value) { }

}

