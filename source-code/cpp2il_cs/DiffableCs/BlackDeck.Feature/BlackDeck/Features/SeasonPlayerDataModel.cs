namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class SeasonPlayerDataModel : ISeasonPlayerDataModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigLiveOpsEvent, String> <>9__3_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, IDataModelLiveOps>, IDataModelLiveOps> <>9__3_2; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelLiveOps, Boolean> <>9__3_3; //Field offset: 0x18
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Int32>, String> <>9__4_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, Int32>, Int32> <>9__4_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <GetActiveSeasonEvents>b__3_0(IConfigLiveOpsEvent config) { }

		[NullableContext(0)]
		internal IDataModelLiveOps <GetActiveSeasonEvents>b__3_2(KeyValuePair<String, IDataModelLiveOps> liveOpsPar) { }

		[NullableContext(0)]
		internal bool <GetActiveSeasonEvents>b__3_3(IDataModelLiveOps liveOps) { }

		[NullableContext(0)]
		internal string <GetNewWeekPopUpSavedData>b__4_0(KeyValuePair<String, Int32> s) { }

		[NullableContext(0)]
		internal int <GetNewWeekPopUpSavedData>b__4_1(KeyValuePair<String, Int32> s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public HashSet<String> seasonConfigIdHashSet; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		[NullableContext(0)]
		internal bool <GetActiveSeasonEvents>b__1(KeyValuePair<String, IDataModelLiveOps> liveOpsPair) { }

	}

	private readonly IData _data; //Field offset: 0x10
	private readonly ISeasonConfigProvider _configProvider; //Field offset: 0x18

	public SeasonPlayerDataModel(IData data, ISeasonConfigProvider configProvider) { }

	public override IReadOnlyList<IDataModelLiveOps> GetActiveSeasonEvents() { }

	public Dictionary<String, Int32> GetNewWeekPopUpSavedData() { }

	public void SaveNewWeekPopUpSavedData(Dictionary<String, Int32> shownNewWeekPopUps) { }

}

