using System;

namespace BlackDeck.Battle;

[Serializable]
public class BattleMoveResult : IBattleMoveResult
{
	private BigNumber _attackBalanceStart;

	private BigNumber _targetBalanceStart;

	private float _targetAggressiveness;

	public BigNumber Result => default;

	public BigNumber AttackBalanceDiff => default;

	public BigNumber TargetBalanceDiff => default;

	public BigNumber AttackBalanceResult { get; set; }

	public BigNumber TargetBalanceResult { get; set; }

	public IBattleCard AttackCard { get; private set; }

	public IBattleCard TargetCard { get; private set; }

	public BattleMoveResult(IBattleCard attackCard, IBattleCard targetCard)
	{
	}

	public BattleMoveResult(BigNumber attackBalanceStart, BigNumber targetBalanceStart, IBattleCard attackCard, IBattleCard targetCard, float targetAggressiveness)
	{
	}
}
