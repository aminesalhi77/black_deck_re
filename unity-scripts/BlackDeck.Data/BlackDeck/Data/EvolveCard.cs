namespace BlackDeck.Data;

internal class EvolveCard : ResourceItem, IEvolveCard, ICardBase, IResourceItem
{
	public string SpriteName { get; }

	public int Rarity { get; }

	public EvolveCard(ConfigEnums.ResourceType resourceType, int rarity, int amount, bool isMergeResource)
		: base(ConfigEnums.ResourceType.Experience, 0)
	{
	}
}
