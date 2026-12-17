namespace BlackDeck;

public interface IDataEventCardSkinAssigned : IDataEventBase, IEventBase
{
	string SkinId { get; }

	string CardId { get; }
}
