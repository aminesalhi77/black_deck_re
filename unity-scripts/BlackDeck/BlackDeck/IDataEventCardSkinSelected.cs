namespace BlackDeck;

public interface IDataEventCardSkinSelected : IDataEventBase, IEventBase
{
	string CardId { get; }

	string SkinIdBefore { get; }

	string SkinIdAfter { get; }
}
