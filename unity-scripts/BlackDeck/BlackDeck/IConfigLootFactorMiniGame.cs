namespace BlackDeck;

public interface IConfigLootFactorMiniGame
{
	LootFactorType FactorType { get; }

	int FactorValue { get; }
}
