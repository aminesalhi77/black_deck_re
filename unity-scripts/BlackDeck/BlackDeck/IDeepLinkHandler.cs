using System.Collections.Generic;

namespace BlackDeck;

public interface IDeepLinkHandler
{
	void Initialize();

	void Handle(IReadOnlyDictionary<string, string> parameters);
}
