using System.Collections.Generic;

namespace BlackDeck;

public interface IBattleLogicsAI
{
	IDataAI ConfigBot { get; set; }

	IDataAI ConfigPlayer { get; set; }

	IBattleMoveResult BestMove { get; }

	IReadOnlyList<IBattleMoveResult> AllMoves { get; }

	void CalculateMoves(ConfigEnums.BattleTeamType team, int turnNumber);
}
