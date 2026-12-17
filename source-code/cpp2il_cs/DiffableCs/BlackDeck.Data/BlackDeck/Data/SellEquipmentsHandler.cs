namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class SellEquipmentsHandler : DataHandlerBase<SellEquipmentsRequest, DataSellEquipmentsRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal int <HandleRequest>b__0(IDataModelEquipment equipment) { }

	}


	public SellEquipmentsHandler() { }

	protected virtual bool HandleRequest(SellEquipmentsRequest request, IDataRequestContext context) { }

}

