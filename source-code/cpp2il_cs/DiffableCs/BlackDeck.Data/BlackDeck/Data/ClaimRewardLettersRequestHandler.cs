namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class ClaimRewardLettersRequestHandler : DataHandlerBase<ClaimRewardLettersRequest, ClaimRewardLettersRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelItem, DataModelItem> <>9__0_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal DataModelItem <HandleRequest>b__0_1(DataModelItem l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ulong letterId; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelLetter l) { }

	}


	public ClaimRewardLettersRequestHandler() { }

	protected virtual bool HandleRequest(ClaimRewardLettersRequest request, IDataRequestContext context) { }

}

