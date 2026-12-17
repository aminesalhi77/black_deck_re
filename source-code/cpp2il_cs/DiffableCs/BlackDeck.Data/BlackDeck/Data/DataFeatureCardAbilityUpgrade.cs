namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureCardAbilityUpgrade : DataFeatureBase
{

	public DataFeatureCardAbilityUpgrade() { }

	public bool CheckAbilityUpgradePrice(IDeckCard card, int sacrificeCount) { }

	public IAbilityCard GetAbilityCard(ResourceType resourceType, int rarity, int amount, bool isMergeResource) { }

	public List<Int32> GetAbilityUpgradableSlots(IDeckCard card) { }

	public int GetAbilityUpgradePrice(IDeckCard card, int sacrificeCount) { }

	public ResourceType GetAbilityUpgradePriceResourceType() { }

	public int GetCardAbilityUpgradeCountAvailable(IDeckCard card) { }

	public int GetCardAbilityUpgradeCountAvailableForSlot(AbilitySlot slot, IDeckCard card) { }

}

