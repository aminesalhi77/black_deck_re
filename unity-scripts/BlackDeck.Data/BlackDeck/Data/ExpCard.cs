namespace BlackDeck.Data;

internal class ExpCard : ResourceItem, IExpCard, ICardBase, IResourceItem
{
	public string SpriteName { get; }

	public ExpCard(ConfigEnums.ResourceType resourceType, int amount, bool isMergeResource)
		: base(ConfigEnums.ResourceType.Experience, 0)
	{
	}
}
