namespace BlackDeck.Data;

public sealed class DataEventLetterChanged : IDataEventLetterChanged, IDataEventBase, IEventBase
{
	public IDataModelLetter Letter { get; set; }
}
