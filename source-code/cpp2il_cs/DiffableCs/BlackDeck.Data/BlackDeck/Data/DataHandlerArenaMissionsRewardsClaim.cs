namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerArenaMissionsRewardsClaim : DataHandlerBase<DataRequestArenaMissionsRewardsClaim, DataResultArenaMissionsRewardsClaim>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelMission, Boolean> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0_0(DataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		[Nullable(0)]
		public KeyValuePair<Int32, ObscuredInt> rewardPair; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass0_0 CS$<>8__locals1; //Field offset: 0x28

		public <>c__DisplayClass0_1() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__1(DataModelMission m) { }

	}


	public DataHandlerArenaMissionsRewardsClaim() { }

	protected virtual bool HandleRequest(DataRequestArenaMissionsRewardsClaim request, IDataRequestContext context) { }

}

