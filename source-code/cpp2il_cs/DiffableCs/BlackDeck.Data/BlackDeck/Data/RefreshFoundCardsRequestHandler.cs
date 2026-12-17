namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class RefreshFoundCardsRequestHandler : DataHandlerBase<RefreshFoundCardsRequest, RefreshFoundCardsRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public HashSet<String> foundCards; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public HashSet<String> newFoundCards; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelCard c) { }

	}


	public RefreshFoundCardsRequestHandler() { }

	protected virtual bool HandleRequest(RefreshFoundCardsRequest request, IDataRequestContext context) { }

}

