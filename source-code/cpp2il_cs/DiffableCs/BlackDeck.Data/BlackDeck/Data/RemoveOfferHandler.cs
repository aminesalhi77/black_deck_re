namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class RemoveOfferHandler : DataHandlerBase<RemoveOfferRequest, RemoveOfferResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public RemoveOfferRequest request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelOfferActive o) { }

	}


	public RemoveOfferHandler() { }

	protected virtual bool HandleRequest(RemoveOfferRequest request, IDataRequestContext context) { }

}

