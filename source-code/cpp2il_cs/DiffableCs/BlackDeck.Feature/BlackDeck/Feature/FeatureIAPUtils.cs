namespace BlackDeck.Feature;

[Nullable(0)]
[NullableContext(1)]
public static class FeatureIAPUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<Int32, Int64>, Int32> <>9__6_0; //Field offset: 0x8
		[Nullable(0)]
		public static Comparison<NetworkInventoryItem> <>9__6_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <UpdatePaymentStatistics>b__6_0(KeyValuePair<Int32, Int64> k) { }

		[NullableContext(0)]
		internal int <UpdatePaymentStatistics>b__6_1(NetworkInventoryItem a, NetworkInventoryItem b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public string productId; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		[NullableContext(0)]
		internal bool <GetCurrentPurchase>b__0(IDataOfferActive o) { }

	}

	[CompilerGenerated]
	private struct <UpdatePaymentStatistics>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<NetworkInventoryItem> inventory; //Field offset: 0x18
		[Nullable(0)]
		public IData data; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<SetStatisticsValueRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	private static DateTime ActiveDayEnd(DateTime activeDay) { }

	private static DateTime ActiveDayStart(DateTime activeDate) { }

	private static DateTime FromServerToLocal(long milliseconds) { }

	public static int GetActiveDaysFromSincePurchase(IReadOnlyDictionary<Int32, Int64> activeDays, List<NetworkInventoryItem> items) { }

	public static IDataPurchase GetCurrentPurchase(string productId, IInAppProductsConfig inAppProductsConfig) { }

	private static IFormatProvider GetNumberFormatInfoByCultureInfo(CultureInfo cultureInfo, string isoCurrencyCode) { }

	public static IFormatProvider GetNumberFormatInfoByIsoCurrencyCode(string isoCurrencyCode, SystemLanguage language) { }

	[NullableContext(2)]
	public static string GetPlacement() { }

	public static int GetSumDepoLastDays(IReadOnlyDictionary<Int32, Int64> activeDays, List<NetworkInventoryItem> items, int daysCount) { }

	[AsyncStateMachine(typeof(<UpdatePaymentStatistics>d__6))]
	public static UniTask UpdatePaymentStatistics(IData data, IReadOnlyList<NetworkInventoryItem> inventory, CancellationToken token) { }

}

