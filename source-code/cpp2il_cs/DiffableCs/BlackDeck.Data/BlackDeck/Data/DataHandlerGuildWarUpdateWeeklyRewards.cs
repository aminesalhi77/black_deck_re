namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildWarUpdateWeeklyRewards : DataHandlerBase<DataRequestGuildWarUpdateWeeklyRewards, DataResultGuildWarUpdateWeeklyRewards>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelGuildWarSeasonReward, ObscuredInt> <>9__0_2; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DataModelGuildWarSeasonReward, ObscuredInt> <>9__0_3; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal ObscuredInt <HandleRequest>b__0_2(DataModelGuildWarSeasonReward r) { }

		[NullableContext(0)]
		internal ObscuredInt <HandleRequest>b__0_3(DataModelGuildWarSeasonReward r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataRequestGuildWarUpdateWeeklyRewards request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelGuildWarSeasonReward sr) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__1(DataModelGuildWarSeasonReward sr) { }

	}


	public DataHandlerGuildWarUpdateWeeklyRewards() { }

	protected virtual bool HandleRequest(DataRequestGuildWarUpdateWeeklyRewards request, IDataRequestContext context) { }

}

