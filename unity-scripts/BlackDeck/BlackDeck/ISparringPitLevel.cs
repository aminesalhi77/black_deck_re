namespace BlackDeck;

public interface ISparringPitLevel
{
	int UpgradePrice { get; }

	int GetSpeedByRank(int rank);

	double GetRegenTime(int rank);
}
