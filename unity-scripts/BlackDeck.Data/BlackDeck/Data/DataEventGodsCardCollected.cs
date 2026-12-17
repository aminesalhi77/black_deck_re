namespace BlackDeck.Data;

public sealed class DataEventGodsCardCollected : IDataEventGodsCardCollected, IDataEventBase, IEventBase, IHasSourceData
{
	public string CardName { get; }

	public SourceData Source { get; }

	public DataEventGodsCardCollected(string cardName, SourceData source)
	{
	}
}
