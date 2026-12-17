namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class CardEvolveRequestHandler : DataHandlerBase<CardEvolveRequest, CardEvolveResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public CardEvolveRequest request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(IDeckCard x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		[Nullable(0)]
		public string sacrificeCardId; //Field offset: 0x10

		public <>c__DisplayClass0_1() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__1(IDeckCard x) { }

	}


	public CardEvolveRequestHandler() { }

	protected virtual bool HandleRequest(CardEvolveRequest request, IDataRequestContext context) { }

}

