namespace BlackDeck;

public interface IAbilityCard : ICardBase, IResourceItem
{
	int Rarity { get; }
}
