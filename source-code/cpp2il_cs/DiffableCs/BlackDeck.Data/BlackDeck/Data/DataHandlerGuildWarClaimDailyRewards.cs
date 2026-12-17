namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildWarClaimDailyRewards : DataHandlerBase<DataRequestGuildWarClaimDailyRewards, DataResultGuildWarClaimDailyRewards>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelGuildWarDailyReward, ObscuredLong> <>9__0_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__0_5; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelItem, Int32> <>9__0_6; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__0_7; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDataModelItem, Int32> <>9__0_8; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__0_3; //Field offset: 0x30
		[Nullable(0)]
		public static Func<IDataModelItem, Int32> <>9__0_4; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal ObscuredLong <HandleRequest>b__0_1(DataModelGuildWarDailyReward r) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_3(IDataModelItem l) { }

		[NullableContext(0)]
		internal int <HandleRequest>b__0_4(IDataModelItem i) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_5(IDataModelItem l) { }

		[NullableContext(0)]
		internal int <HandleRequest>b__0_6(IDataModelItem i) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_7(IDataModelItem l) { }

		[NullableContext(0)]
		internal int <HandleRequest>b__0_8(IDataModelItem i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public string guildId; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelGuildWarDailyReward r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		[Nullable(0)]
		public IGuildWarDayliReward reward; //Field offset: 0x10

		public <>c__DisplayClass0_1() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__2(DataModelGuildWarDailyReward d) { }

	}


	public DataHandlerGuildWarClaimDailyRewards() { }

	protected virtual bool HandleRequest(DataRequestGuildWarClaimDailyRewards request, IDataRequestContext context) { }

}

