using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelFragmentSummon
{
	IReadOnlyDictionary<string, int> Shards { get; }

	IReadOnlyDictionary<string, int> Limit { get; }
}
