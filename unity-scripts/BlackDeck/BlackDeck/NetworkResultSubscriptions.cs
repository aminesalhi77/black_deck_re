using System;
using System.Collections.Generic;
using BlackDeck.Network;

namespace BlackDeck;

[Serializable]
public sealed class NetworkResultSubscriptions : NetworkBackendResult
{
	public IReadOnlyList<string> ProductsId { get; }

	public NetworkResultSubscriptions(IEnumerable<string> productsId)
	{
	}
}
