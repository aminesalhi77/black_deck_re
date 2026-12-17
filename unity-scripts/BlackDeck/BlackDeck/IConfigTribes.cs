using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigTribes
{
	string LocalizationPrefix { get; }

	IReadOnlyList<ITribe> AllTribes { get; }

	bool TryGetTribe(string tag, out ITribe tribe);

	bool TryGetTribe(IEnumerable<string> tags, out ITribe tribe);
}
