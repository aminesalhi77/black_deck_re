namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class FragmentSummonRequestHandler : DataHandlerBase<FragmentSummonRequest, FragmentSummonRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public FragmentSummonRequest request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(IFragmentSummonCardConfig f) { }

	}


	public FragmentSummonRequestHandler() { }

	protected virtual bool HandleRequest(FragmentSummonRequest request, IDataRequestContext context) { }

}

