namespace BlackDeck.Network;

public class MaxBattleCountReached : NotFatalError
{

	[NullableContext(1)]
	public MaxBattleCountReached(string description) { }

}

