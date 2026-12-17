namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal class DataPurchaseRequestOfferHandler : DataPurchaseRequestHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__2_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__2_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ApplyItems>b__2_0(IDataModelItem item) { }

		[NullableContext(0)]
		internal bool <ApplyItems>b__2_1(IDataModelItem item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public PurchaseRequestBase inRequest; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		[NullableContext(0)]
		internal bool <ApplyBoughtItems>b__0(DataModelOfferActive x) { }

	}


	public DataPurchaseRequestOfferHandler() { }

	protected virtual List<IDataEventBase> ApplyBoughtItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time) { }

	private List<IDataEventBase> ApplyItems(PurchaseRequestBase inRequest, IDataRequestContext context, IGameTime time, IGameRandom random) { }

	protected virtual IReadOnlyList<IDataModelItem> GetItems(PurchaseRequestBase inRequest, IDataRequestContext context) { }

	protected virtual IReadOnlyDictionary<ResourceType, Int32> GetPrice(PurchaseRequestBase inRequest, IDataRequestContext context) { }

}

