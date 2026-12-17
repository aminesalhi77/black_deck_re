namespace BlackDeck.Data;

public sealed class DataEventCardSkinAdded : IDataEventCardSkinAdded, IDataEventBase, IEventBase, IHasSourceData
{
	public string SkinId { get; }

	public SourceData Source { get; }

	public DataEventCardSkinAdded(string skinId, SourceData source)
	{
	}
}
