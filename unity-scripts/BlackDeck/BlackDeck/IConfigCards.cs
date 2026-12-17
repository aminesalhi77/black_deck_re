using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCards
{
	IReadOnlyList<IConfigCard> GetCardsConfigs { get; }
}
