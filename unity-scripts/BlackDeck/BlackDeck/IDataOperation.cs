using System.Collections.Generic;

namespace BlackDeck;

public interface IDataOperation
{
	string Id { get; }

	IReadOnlyDictionary<string, long> Values { get; }
}
