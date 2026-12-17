using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelOffersSegments
{
	IReadOnlyCollection<string> Segments { get; }
}
