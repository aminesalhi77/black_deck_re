namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerAssignCardSkin : DataHandlerBase<DataRequestAssignCardSkin, DataRequestAssignCardSkinResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataRequestAssignCardSkin request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal bool <HandleRequest>b__0(DataModelCardSkin s) { }

	}


	public DataHandlerAssignCardSkin() { }

	protected virtual bool HandleRequest(DataRequestAssignCardSkin request, IDataRequestContext context) { }

}

