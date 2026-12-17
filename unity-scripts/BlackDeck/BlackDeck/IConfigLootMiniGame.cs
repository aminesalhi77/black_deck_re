namespace BlackDeck;

public interface IConfigLootMiniGame
{
	string LootImage { get; }

	string TransformationImage { get; }

	IConfigLootFactorMiniGame LootFactor { get; }
}
