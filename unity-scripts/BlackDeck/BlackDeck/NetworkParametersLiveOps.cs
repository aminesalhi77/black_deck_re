using System;
using System.Collections.Generic;

namespace BlackDeck;

[Serializable]
public sealed class NetworkParametersLiveOps : NetworkParametersBase
{
	public IReadOnlyList<string> LiveOps;
}
