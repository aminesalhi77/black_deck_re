namespace BlackDeck;

public interface IDataEventLetterChanged : IDataEventBase, IEventBase
{
	IDataModelLetter Letter { get; set; }
}
