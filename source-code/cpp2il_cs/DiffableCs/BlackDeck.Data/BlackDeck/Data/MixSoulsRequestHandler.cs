namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class MixSoulsRequestHandler : DataHandlerBase<MixSoulsRequest, MixSoulsResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public MixSoulsRequest request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(ISoulCraftPrice p) { }

	}


	public MixSoulsRequestHandler() { }

	protected virtual bool HandleRequest(MixSoulsRequest request, IDataRequestContext context) { }

}

