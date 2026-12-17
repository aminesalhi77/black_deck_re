namespace BlackDeck;

public interface IConfigGuildBossCard
{
	IStageCardsConfig Card { get; }

	int Weight { get; }

	int Limit { get; }
}
