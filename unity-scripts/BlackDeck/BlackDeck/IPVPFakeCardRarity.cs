namespace BlackDeck;

public interface IPVPFakeCardRarity
{
	ConfigEnums.RarityType Rarity { get; }

	int Weight { get; }
}
