namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerAdReward : DataHandlerBase<DataRequestAdReward, DataResultAdReward>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataRequestAdReward request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelShopPack pack) { }

	}


	public DataHandlerAdReward() { }

	private void AddConsecutiveCount(ref DataModelAdRewardsPlaceCategory placeCategory) { }

	private void AddDayCount(ref DataModelAdRewardsPlaceCategory placeCategory) { }

	protected virtual bool HandleRequest(DataRequestAdReward request, IDataRequestContext context) { }

}

