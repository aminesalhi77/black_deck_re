namespace BlackDeck;

public interface IConfigArenaLeagueDp
{
	DataTypes.Leagues League { get; }

	int[] DeckPower { get; }

	int[] Cups { get; }

	int DailyLossesCount { get; }
}
