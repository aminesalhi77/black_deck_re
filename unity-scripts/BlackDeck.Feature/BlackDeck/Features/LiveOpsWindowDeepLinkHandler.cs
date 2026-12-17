using System.Collections.Generic;

namespace BlackDeck.Features;

public class LiveOpsWindowDeepLinkHandler : IDeepLinkHandler
{
	private IFeatureLiveOps _featureLiveOps;

	public void Initialize()
	{
	}

	public void Handle(IReadOnlyDictionary<string, string> parameters)
	{
	}
}
