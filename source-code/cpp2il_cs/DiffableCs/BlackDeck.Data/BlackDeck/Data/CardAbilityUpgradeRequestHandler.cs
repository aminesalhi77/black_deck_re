namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class CardAbilityUpgradeRequestHandler : DataHandlerBase<CardAbilityUpgradeRequest, CardAbilityUpgradeResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public CardAbilityUpgradeRequest request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(IDeckCard x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass0_1() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__1(IDeckCard x) { }

	}


	public CardAbilityUpgradeRequestHandler() { }

	protected virtual bool HandleRequest(CardAbilityUpgradeRequest request, IDataRequestContext context) { }

}

