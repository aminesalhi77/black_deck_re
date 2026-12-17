namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CardSkinShopDynamicElement : DynamicElement<CardSkinShopDynamicView, CardSkinShopDynamicController>
{
	private readonly Action _filterTapAction; //Field offset: 0x40

	public CardSkinShopDynamicElement(Action filterTapAction) { }

	protected virtual void OnResetView(CardSkinShopDynamicView view) { }

	protected virtual void OnSetupView(CardSkinShopDynamicView view) { }

}

