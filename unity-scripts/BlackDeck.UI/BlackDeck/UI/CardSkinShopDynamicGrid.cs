using System;

namespace BlackDeck.UI;

public class CardSkinShopDynamicGrid : DynamicGrid<CardSkinShopDynamicView, CardSkinShopDynamicController>
{
	public Action FilterTapAction { private get; set; }

	protected override string ElementPoolTag => null;

	protected override DynamicElement<CardSkinShopDynamicView, CardSkinShopDynamicController> CreateDynamicElement()
	{
		return null;
	}
}
