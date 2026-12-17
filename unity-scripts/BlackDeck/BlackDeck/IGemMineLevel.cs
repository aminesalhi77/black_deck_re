namespace BlackDeck;

public interface IGemMineLevel
{
	int UpgradePrice { get; }

	int ResourceCap { get; }

	double GetRegenTime();
}
