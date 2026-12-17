namespace BlackDeck;

public interface IEvolveClassPointsBonus
{
	ConfigEnums.RarityType RarityType { get; }

	int GetBonus(int rank);
}
