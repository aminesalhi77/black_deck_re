namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class CardAscensionRequestHandler : DataHandlerBase<CardAscensionRequest, CardAscensionResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(IAscensionPrice p) { }

	}


	public CardAscensionRequestHandler() { }

	protected virtual bool HandleRequest(CardAscensionRequest request, IDataRequestContext context) { }

}

