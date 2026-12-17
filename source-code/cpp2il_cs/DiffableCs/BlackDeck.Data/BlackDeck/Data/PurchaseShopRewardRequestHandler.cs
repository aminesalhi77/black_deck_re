namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class PurchaseShopRewardRequestHandler : DataHandlerBase<PurchaseShopRewardRequest, PurchaseShopRewardRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public PurchaseShopRewardRequest request; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		[NullableContext(0)]
		internal bool <CheckPacksStock>b__0(DataModelShopPack pack) { }

	}


	public PurchaseShopRewardRequestHandler() { }

	private void CheckPacksStock(IConfigShopPack config, PurchaseShopRewardRequest request, IDataRequestContext context) { }

	private static DateTime DateTimeFindNextDay(DayOfWeek value, DateTime startTime) { }

	private IEnumerable<DataModelItem> GenerateLoot(IGameItemGroup gameItemGroup, IConfig config, int amount, int rank, IGameRandom random) { }

	private IEnumerable<IDataModelItem> GetLoot(PurchaseShopRewardRequest request, IDataRequestContext context, IConfigShopPack config) { }

	private static DateTime GetNextMonthly(DateTime startTime) { }

	protected virtual bool HandleRequest(PurchaseShopRewardRequest request, IDataRequestContext context) { }

	private bool IsStamina(IDataModelItem dataModelItem) { }

}

