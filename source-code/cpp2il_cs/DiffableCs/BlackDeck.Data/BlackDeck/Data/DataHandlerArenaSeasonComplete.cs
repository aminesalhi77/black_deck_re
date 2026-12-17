namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerArenaSeasonComplete : DataHandlerBase<DataRequestArenaSeasonComplete, DataResultArenaSeasonComplete>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataRequestArenaSeasonComplete request; //Field offset: 0x10
		public DateTime serverTime; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelArenaLog log) { }

		internal bool <HandleRequest>b__1(IDataModelArenaLog l) { }

	}


	public DataHandlerArenaSeasonComplete() { }

	protected virtual bool HandleRequest(DataRequestArenaSeasonComplete request, IDataRequestContext context) { }

}

