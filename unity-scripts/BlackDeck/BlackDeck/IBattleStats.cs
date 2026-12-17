namespace BlackDeck;

public interface IBattleStats
{
	int TurnEntered { get; }

	int Attacked { get; }

	int WasAttacked { get; }

	bool CardWasDead { get; }

	int TurnWhenDied { get; }
}
