namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerUpdateCircleTimer : DataHandlerBase<DataRequestUpdateCircleTimer, DataResultUpdateCircleTimer>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, ObscuredInt>, Boolean> <>9__1_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, ObscuredInt>, Boolean> <>9__1_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__1_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDeckCard, BigNumber> <>9__1_3; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__1_4; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDeckCard, BigNumber> <>9__1_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <UpdateGodsTopStatistics>b__1_0(KeyValuePair<String, ObscuredInt> pair) { }

		[NullableContext(0)]
		internal bool <UpdateGodsTopStatistics>b__1_1(KeyValuePair<String, ObscuredInt> pair) { }

		[NullableContext(0)]
		internal bool <UpdateGodsTopStatistics>b__1_2(IDeckCard c) { }

		[NullableContext(0)]
		internal BigNumber <UpdateGodsTopStatistics>b__1_3(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <UpdateGodsTopStatistics>b__1_4(IDeckCard c) { }

		[NullableContext(0)]
		internal BigNumber <UpdateGodsTopStatistics>b__1_5(IDeckCard c) { }

	}


	public DataHandlerUpdateCircleTimer() { }

	protected virtual bool HandleRequest(DataRequestUpdateCircleTimer request, IDataRequestContext context) { }

	private void UpdateGodsTopStatistics(IDataRequestContext context, DataPlayer player, IGameRandom random) { }

}

