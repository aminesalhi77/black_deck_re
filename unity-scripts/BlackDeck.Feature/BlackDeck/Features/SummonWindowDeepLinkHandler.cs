using System.Collections.Generic;

namespace BlackDeck.Features;

public sealed class SummonWindowDeepLinkHandler : IDeepLinkHandler
{
	private IFeatureLiveOps _featureLiveOps;

	private IFeatureSummon _featureSummon;

	public void Initialize()
	{
	}

	public void Handle(IReadOnlyDictionary<string, string> parameters)
	{
	}
}
