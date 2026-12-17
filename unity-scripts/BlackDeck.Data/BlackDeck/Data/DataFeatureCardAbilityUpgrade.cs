using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureCardAbilityUpgrade : DataFeatureBase
{
	public IAbilityCard GetAbilityCard(ConfigEnums.ResourceType resourceType, int rarity, int amount, bool isMergeResource)
	{
		return null;
	}

	public int GetCardAbilityUpgradeCountAvailable(IDeckCard card)
	{
		return 0;
	}

	public int GetCardAbilityUpgradeCountAvailableForSlot(ConfigEnums.AbilitySlot slot, IDeckCard card)
	{
		return 0;
	}

	public int GetAbilityUpgradePrice(IDeckCard card, int sacrificeCount)
	{
		return 0;
	}

	public bool CheckAbilityUpgradePrice(IDeckCard card, int sacrificeCount)
	{
		return false;
	}

	public List<int> GetAbilityUpgradableSlots(IDeckCard card)
	{
		return null;
	}

	public ConfigEnums.ResourceType GetAbilityUpgradePriceResourceType()
	{
		return ConfigEnums.ResourceType.Experience;
	}
}
