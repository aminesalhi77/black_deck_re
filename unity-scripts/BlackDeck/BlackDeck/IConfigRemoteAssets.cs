using System.Collections;
using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigRemoteAssets : IEnumerable<(string, string)>, IEnumerable
{
	bool TryGetSpriteMock(string key, out string value);
}
