namespace BlackDeck;

public interface IDataEventCardSkinAdded : IDataEventBase, IEventBase
{
	string SkinId { get; }

	SourceData Source { get; }
}
