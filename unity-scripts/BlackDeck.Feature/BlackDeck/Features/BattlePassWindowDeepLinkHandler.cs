using System.Collections.Generic;

namespace BlackDeck.Features;

public sealed class BattlePassWindowDeepLinkHandler : IDeepLinkHandler
{
	private IFeatureBattlePass _featureBattlePass;

	public void Initialize()
	{
	}

	public void Handle(IReadOnlyDictionary<string, string> parameters)
	{
	}
}
