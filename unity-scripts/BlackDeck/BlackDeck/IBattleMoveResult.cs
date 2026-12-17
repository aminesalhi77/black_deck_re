namespace BlackDeck;

public interface IBattleMoveResult
{
	IBattleCard AttackCard { get; }

	IBattleCard TargetCard { get; }

	BigNumber Result { get; }

	BigNumber AttackBalanceDiff { get; }

	BigNumber AttackBalanceResult { get; }

	BigNumber TargetBalanceDiff { get; }

	BigNumber TargetBalanceResult { get; }
}
