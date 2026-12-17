namespace BlackDeck;

[NullableContext(1)]
public interface IBattleMoveResult
{

	public BigNumber AttackBalanceDiff
	{
		 get { } //Length: 0
	}

	public BigNumber AttackBalanceResult
	{
		 get { } //Length: 0
	}

	public IBattleCard AttackCard
	{
		 get { } //Length: 0
	}

	public BigNumber Result
	{
		 get { } //Length: 0
	}

	public BigNumber TargetBalanceDiff
	{
		 get { } //Length: 0
	}

	public BigNumber TargetBalanceResult
	{
		 get { } //Length: 0
	}

	public IBattleCard TargetCard
	{
		 get { } //Length: 0
	}

	public BigNumber get_AttackBalanceDiff() { }

	public BigNumber get_AttackBalanceResult() { }

	public IBattleCard get_AttackCard() { }

	public BigNumber get_Result() { }

	public BigNumber get_TargetBalanceDiff() { }

	public BigNumber get_TargetBalanceResult() { }

	public IBattleCard get_TargetCard() { }

}

