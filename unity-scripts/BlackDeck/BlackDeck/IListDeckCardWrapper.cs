using System.Collections.Generic;

namespace BlackDeck;

public interface IListDeckCardWrapper
{
	IReadOnlyList<IDataModelCard> Cards { get; }
}
