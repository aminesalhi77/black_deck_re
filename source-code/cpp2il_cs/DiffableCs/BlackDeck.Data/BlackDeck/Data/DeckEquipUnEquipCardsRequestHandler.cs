namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DeckEquipUnEquipCardsRequestHandler : DataHandlerBase<DeckEquipUnEquipRequest, DeckEquipUnEquipRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataFeatureCardCollection featureCardCollection; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal IDeckCard <HandleRequest>b__0(string cardId) { }

		[NullableContext(0)]
		internal IDeckCard <HandleRequest>b__1(string cardId) { }

	}


	public DeckEquipUnEquipCardsRequestHandler() { }

	protected virtual bool HandleRequest(DeckEquipUnEquipRequest request, IDataRequestContext context) { }

}

