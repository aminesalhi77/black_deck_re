namespace BlackDeck;

[NullableContext(1)]
public interface IBattleLogicsAI
{

	public IReadOnlyList<IBattleMoveResult> AllMoves
	{
		 get { } //Length: 0
	}

	public IBattleMoveResult BestMove
	{
		 get { } //Length: 0
	}

	public IDataAI ConfigBot
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDataAI ConfigPlayer
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void CalculateMoves(BattleTeamType team, int turnNumber) { }

	public IReadOnlyList<IBattleMoveResult> get_AllMoves() { }

	public IBattleMoveResult get_BestMove() { }

	public IDataAI get_ConfigBot() { }

	public IDataAI get_ConfigPlayer() { }

	public void set_ConfigBot(IDataAI value) { }

	public void set_ConfigPlayer(IDataAI value) { }

}

