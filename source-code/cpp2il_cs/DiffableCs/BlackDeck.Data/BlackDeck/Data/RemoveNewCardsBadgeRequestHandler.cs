namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class RemoveNewCardsBadgeRequestHandler : DataHandlerBase<RemoveNewCardsBadgeRequest, RemoveNewCardsRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataModelCard card; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(string c) { }

	}


	public RemoveNewCardsBadgeRequestHandler() { }

	protected virtual bool HandleRequest(RemoveNewCardsBadgeRequest request, IDataRequestContext context) { }

}

