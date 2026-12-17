namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerGodsLevelUp : DataHandlerBase<DataRequestGodsLevelUp, DataResultGodsLevelUp>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataRequestGodsLevelUp request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelCard c) { }

	}


	public DataHandlerGodsLevelUp() { }

	protected virtual bool HandleRequest(DataRequestGodsLevelUp request, IDataRequestContext context) { }

}

