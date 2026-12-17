namespace BlackDeck.Data;

internal class AbilityCard : ResourceItem, IAbilityCard, ICardBase, IResourceItem
{
	public int Rarity { get; }

	public string SpriteName { get; }

	public AbilityCard(ConfigEnums.ResourceType resourceType, int rarity, int amount, bool isMergeResource)
		: base(ConfigEnums.ResourceType.Experience, 0)
	{
	}
}
