using System;

namespace BlackDeck.UI;

public class CardSkinShopDynamicElement : DynamicElement<CardSkinShopDynamicView, CardSkinShopDynamicController>
{
	private readonly Action _filterTapAction;

	public CardSkinShopDynamicElement(Action filterTapAction)
	{
	}

	protected override void OnSetupView(CardSkinShopDynamicView view)
	{
	}

	protected override void OnResetView(CardSkinShopDynamicView view)
	{
	}
}
