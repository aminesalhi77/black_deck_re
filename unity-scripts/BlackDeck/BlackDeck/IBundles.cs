using System.Collections.Generic;

namespace BlackDeck;

public interface IBundles
{
	string Id { get; }

	IReadOnlyList<IBundle> Bundle { get; }

	IReadOnlyList<string> RemoveBundle { get; }
}
