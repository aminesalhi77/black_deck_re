namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureSeason : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SerializedList`1<Int32>, IEnumerable`1<Int32>> <>9__8_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IConfigLiveOpsEvent, DateTime> <>9__8_2; //Field offset: 0x10
		[Nullable(0)]
		public static Comparison<DateTime> <>9__8_3; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IEnumerable<Int32> <GetCurrentWeek>b__8_0(SerializedList<Int32> list) { }

		[NullableContext(0)]
		internal DateTime <GetCurrentWeek>b__8_2(IConfigLiveOpsEvent liveOpsConfig) { }

		internal int <GetCurrentWeek>b__8_3(DateTime x, DateTime y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public IConfigLiveOpsEvent eventConfig; //Field offset: 0x10
		public DateTime currentDate; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal bool <GetCurrentWeek>b__1(IConfigLiveOpsEvent liveOpsConfig) { }

		internal bool <GetCurrentWeek>b__4(DateTime summonLiveOpsStartDate) { }

	}

	public readonly int DefaultWeek; //Field offset: 0x20
	private DataFeatureLiveOps _dataFeatureLiveOps; //Field offset: 0x28
	private DataFeatureTimer _dataFeatureTimer; //Field offset: 0x30
	public Dictionary<String, Int32> ShownNewWeekPopUps; //Field offset: 0x38

	public DataFeatureSeason() { }

	public List<String> GetAvailableSeasonSummonWeekPopUpIds() { }

	public Nullable<Int32> GetCurrentWeek(string seasonId) { }

	public bool IsNewWeekPopUpAvailable(string seasonId) { }

	[NullableContext(2)]
	public bool IsSeasonActiveAndUnlocked(string eventId) { }

	internal virtual void OnInitialize(IDataContext context) { }

}

