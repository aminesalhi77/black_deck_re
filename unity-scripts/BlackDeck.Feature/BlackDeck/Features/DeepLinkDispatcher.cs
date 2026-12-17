using System;
using System.Collections.Generic;

namespace BlackDeck.Features;

public sealed class DeepLinkDispatcher
{
	private readonly Dictionary<string, IDeepLinkHandler> _handlers;

	private const string ACTION_OPEN = "open";

	private const string TARGET_SCREEN = "screen";

	public void Register(string key, IDeepLinkHandler handler)
	{
	}

	public void Dispatch(Uri uri)
	{
	}

	private Dictionary<string, string> ParseQueryParams(string query)
	{
		return null;
	}
}
