using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataEventCardLevelUp : IDataEventCardLevelUp, IDataEventBase, IEventBase
{
	public string CardId { get; }

	public IDataModelCard OldCard { get; }

	public List<ICardBase> Sacrifices { get; }

	public List<IDeckCard> SacrificesCards { get; }

	public string Source { get; }

	public DataEventCardLevelUp(string cardId, IDataModelCard oldCard, List<ICardBase> sacrifices, List<IDeckCard> sacrificesCards, string source)
	{
	}

	public DataEventCardLevelUp(string cardId, string source)
	{
	}
}
