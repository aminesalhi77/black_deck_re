using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGuildDonationLimits
{
	int GetDonationHelpLimit(ConfigEnums.RarityType rarityType, int campaingChapter);

	int GetDonationRequestLimit(ConfigEnums.RarityType rarityType, int campaingChapter);

	IReadOnlyList<IDataLootConfig> GetDonationLoot(ConfigEnums.RarityType rarityType, int campaingChapter);
}
