namespace BlackDeck;

public interface IEvolveCard : ICardBase, IResourceItem
{
	int Rarity { get; }
}
