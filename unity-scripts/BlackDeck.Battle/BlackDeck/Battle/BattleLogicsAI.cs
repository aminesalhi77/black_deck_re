using System.Collections.Generic;

namespace BlackDeck.Battle;

public class BattleLogicsAI : IBattleLogicsAI
{
	private readonly BattleLogics _controller;

	private List<BattleMoveResult> _moveResults;

	private List<IBattleCard> _attackCards;

	private List<IBattleCard> _targetCards;

	public IDataAI ConfigBot { get; set; }

	public IDataAI ConfigPlayer { get; set; }

	public IBattleMoveResult BestMove { get; private set; }

	public IReadOnlyList<IBattleMoveResult> AllMoves => null;

	public BattleLogicsAI(BattleLogics controller)
	{
	}

	public void CalculateMoves(ConfigEnums.BattleTeamType team, int turnNumber)
	{
	}

	private IBattleMoveResult ChoiceMove(IDataAI config, int turnNumber)
	{
		return null;
	}

	private void UpdateCards(ConfigEnums.BattleTeamType team)
	{
	}

	private void UpdateVariation(ConfigEnums.BattleTeamType team)
	{
	}

	private void GenerateBaseMoveResult(ConfigEnums.BattleTeamType team)
	{
	}

	private BigNumber GetCardsBalance(IEnumerable<IBattleCard> cards, BigNumber minHp)
	{
		return default;
	}

	private void CalculationVariation(BattleMoveResult result)
	{
	}

	private void CalculateTargetBalance(BattleMoveResult result)
	{
	}

	private void CalculateAttackBalance(BattleMoveResult result)
	{
	}
}
