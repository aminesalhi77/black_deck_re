namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildWarClaimWeeklyRewards : DataHandlerBase<DataRequestGuildWarClaimWeeklyRewards, DataResultGuildWarClaimWeeklyRewards>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelItem, Boolean> <>9__0_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DataModelItem, Int32> <>9__0_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_1(DataModelItem l) { }

		[NullableContext(0)]
		internal int <HandleRequest>b__0_2(DataModelItem i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataRequestGuildWarClaimWeeklyRewards request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelGuildWarSeasonReward r) { }

	}


	public DataHandlerGuildWarClaimWeeklyRewards() { }

	protected virtual bool HandleRequest(DataRequestGuildWarClaimWeeklyRewards request, IDataRequestContext context) { }

}

