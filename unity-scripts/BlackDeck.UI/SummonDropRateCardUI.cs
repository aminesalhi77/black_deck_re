using System;
using BlackDeck;
using BlackDeck.UI;

public class SummonDropRateCardUI : CardFakeUI
{
	private IConfigCard _cardConfig;

	private Action<IConfigCard> _onCardClicked;

	protected override bool RarityFrameVisible()
	{
		return false;
	}

	public void Setup(IConfigCard? cardConfig, Action<IConfigCard>? onCardClicked)
	{
	}

	public void OnClick()
	{
	}
}
