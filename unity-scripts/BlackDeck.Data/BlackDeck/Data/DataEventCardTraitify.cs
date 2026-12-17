using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataEventCardTraitify : IDataEventCardTraitify, IDataEventBase, IEventBase
{
	public string CardId { get; }

	public List<ICardBase> Sacrifices { get; }

	public List<IDeckCard> SacrificesCards { get; }

	public DataEventCardTraitify(string oldCardId, List<ICardBase> sacrifices, List<IDeckCard> sacrificesCards)
	{
	}
}
