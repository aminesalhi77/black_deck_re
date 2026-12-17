namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CardSkinShopDynamicGrid : DynamicGrid<CardSkinShopDynamicView, CardSkinShopDynamicController>
{
	[CompilerGenerated]
	private Action <FilterTapAction>k__BackingField; //Field offset: 0x178

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public private Action FilterTapAction
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public CardSkinShopDynamicGrid() { }

	protected virtual DynamicElement<CardSkinShopDynamicView, CardSkinShopDynamicController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

	[CompilerGenerated]
	private Action get_FilterTapAction() { }

	[CompilerGenerated]
	public void set_FilterTapAction(Action value) { }

}

