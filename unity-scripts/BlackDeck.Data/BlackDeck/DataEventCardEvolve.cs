using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataEventCardEvolve : IDataEventCardEvolve, IDataEventBase, IEventBase
{
	public IDeckCard Card { get; }

	public IDeckCard OldCard { get; }

	public List<ICardBase> Sacrifices { get; }

	public List<IDeckCard> SacrificesCards { get; }

	public DataEventCardEvolve(IDeckCard card, IDeckCard oldCard, List<ICardBase> sacrifices, List<IDeckCard> sacrificesCards)
	{
	}
}
