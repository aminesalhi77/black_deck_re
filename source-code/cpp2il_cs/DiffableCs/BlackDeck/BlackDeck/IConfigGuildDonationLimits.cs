namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildDonationLimits
{

	public int GetDonationHelpLimit(RarityType rarityType, int campaingChapter) { }

	public IReadOnlyList<IDataLootConfig> GetDonationLoot(RarityType rarityType, int campaingChapter) { }

	public int GetDonationRequestLimit(RarityType rarityType, int campaingChapter) { }

}

