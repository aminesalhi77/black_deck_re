namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class CardClassUpgradeRequestHandler : DataHandlerBase<CardClassUpgradeRequest, CardClassUpgradeRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public int classId; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelCardClass cd) { }

	}


	public CardClassUpgradeRequestHandler() { }

	protected virtual bool HandleRequest(CardClassUpgradeRequest request, IDataRequestContext context) { }

}

