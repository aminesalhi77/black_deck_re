namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildBuyShopItem : DataHandlerBase<DataRequestGuildBuyShopItem, DataResultGuildBuyShopItem>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataRequestGuildBuyShopItem request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(IConfigGuildShopSlot s) { }

	}


	public DataHandlerGuildBuyShopItem() { }

	protected virtual bool HandleRequest(DataRequestGuildBuyShopItem request, IDataRequestContext context) { }

}

