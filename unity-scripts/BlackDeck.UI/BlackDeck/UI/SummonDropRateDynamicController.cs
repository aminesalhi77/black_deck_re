using System;

namespace BlackDeck.UI;

public class SummonDropRateDynamicController
{
	public IConfigCard Card { get; }

	public Action<IConfigCard> Callback { get; }

	public SummonDropRateDynamicController(IConfigCard card, Action<IConfigCard> callback)
	{
	}
}
