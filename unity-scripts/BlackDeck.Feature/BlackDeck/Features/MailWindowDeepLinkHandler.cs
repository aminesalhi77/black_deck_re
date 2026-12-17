using System.Collections.Generic;

namespace BlackDeck.Features;

public sealed class MailWindowDeepLinkHandler : IDeepLinkHandler
{
	private IFeatureMail _featureMail;

	public void Initialize()
	{
	}

	public void Handle(IReadOnlyDictionary<string, string> parameters)
	{
	}
}
