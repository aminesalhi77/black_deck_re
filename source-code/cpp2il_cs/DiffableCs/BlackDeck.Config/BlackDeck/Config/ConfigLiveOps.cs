namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LiveOpsConfig", menuName = "ScriptableObject/LiveOps/LiveOpsConfig", order = 103)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigLiveOps : BaseConfig, IConfigLiveOps, IAutoConfigurable, IAutoValidatable, IConfigServer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ConfigLiveOpsEvent, Boolean> <>9__19_2; //Field offset: 0x8
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"GroupId", "BackgroundImage"})]
		public static Func<ConfigLiveOpsEvent, ValueTuple`2<String, String>> <>9__19_3; //Field offset: 0x10
		[Nullable(0)]
		public static Func<ConfigLiveOpsEvent, String> <>9__28_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<ConfigLiveOpsEvent, Boolean> <>9__31_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<ConfigLiveOpsEvent, Boolean> <>9__36_0; //Field offset: 0x28
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Config", "StartDate"})]
		public static Func<ConfigLiveOpsEvent, ValueTuple`2<ConfigLiveOpsEvent, DateTime>> <>9__36_5; //Field offset: 0x30
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Config", "StartDate"})]
		public static Comparison<ValueTuple`2<ConfigLiveOpsEvent, DateTime>> <>9__36_6; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <get_GroupToLiveOpsIdMap>b__28_1(ConfigLiveOpsEvent liveOpsConfig) { }

		[NullableContext(0)]
		internal bool <IsValidLiveOpsVersion>b__31_0(ConfigLiveOpsEvent e) { }

		[NullableContext(0)]
		internal bool <ProcessGroups>b__19_2(ConfigLiveOpsEvent liveOpsConfig) { }

		[NullableContext(0)]
		internal ValueTuple<String, String> <ProcessGroups>b__19_3(ConfigLiveOpsEvent liveOpsConfig) { }

		[NullableContext(0)]
		internal bool <ProcessSeasonEvents>b__36_0(ConfigLiveOpsEvent liveOpsConfig) { }

		[NullableContext(0)]
		internal ValueTuple<ConfigLiveOpsEvent, DateTime> <ProcessSeasonEvents>b__36_5(ConfigLiveOpsEvent config) { }

		[NullableContext(0)]
		internal int <ProcessSeasonEvents>b__36_6(ValueTuple<ConfigLiveOpsEvent, DateTime> x, ValueTuple<ConfigLiveOpsEvent, DateTime> y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public List<LiveOpsEventType> blockAlertTypes; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal ConfigLiveOpsGroup <ProcessGroups>b__4(ValueTuple<String, String> data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public ConfigLiveOpsGroup group; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		[NullableContext(0)]
		internal bool <get_GroupToLiveOpsIdMap>b__0(ConfigLiveOpsEvent liveOpsConfig) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		[Nullable(0)]
		public string subId; //Field offset: 0x10
		public int version; //Field offset: 0x18

		public <>c__DisplayClass31_0() { }

		[NullableContext(0)]
		internal bool <IsValidLiveOpsVersion>b__1(ConfigLiveOpsEvent e) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass36_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public List<ConfigLiveOpsEvent> allEvents; //Field offset: 0x0

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_1
	{
		[Nullable(0)]
		public string relatedEventId; //Field offset: 0x10

		public <>c__DisplayClass36_1() { }

		[NullableContext(0)]
		internal bool <ProcessSeasonEvents>b__3(ConfigLiveOpsEvent c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_2
	{
		[Nullable(0)]
		public ConfigLiveOpsEvent seasonEvent; //Field offset: 0x10

		public <>c__DisplayClass36_2() { }

		[NullableContext(0)]
		internal bool <ProcessSeasonEvents>b__4(ConfigLiveOpsEvent liveOpsConfig) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_3
	{
		[Nullable(0)]
		public SerializedList<Int32> serializedWeeks; //Field offset: 0x10

		public <>c__DisplayClass36_3() { }

		internal void <ProcessSeasonEvents>b__7(int id) { }

	}

	[CompilerGenerated]
	private sealed class <GetLiveOpsIdsByGroup>d__32 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		private string groupId; //Field offset: 0x28
		[Nullable(0)]
		public string <>3__groupId; //Field offset: 0x30
		[Nullable(0)]
		public ConfigLiveOps <>4__this; //Field offset: 0x38
		private bool <isRegular>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Enumerator<ConfigLiveOpsEvent> <>7__wrap2; //Field offset: 0x48

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetLiveOpsIdsByGroup>d__32(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private const string regularGroupId = "Regular"; //Field offset: 0x0
	[JsonIgnore]
	[SerializeField]
	internal List<ConfigLiveOpsEvent> liveOps; //Field offset: 0x18
	[JsonIgnore]
	[SerializeField]
	internal List<ConfigLiveOpsGroup> groups; //Field offset: 0x20
	[JsonIgnore]
	[SerializeField]
	internal int calculatingMinutes; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, IConfigLiveOpsEvent> _liveOpsCache; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, IConfigMission> _missionsCache; //Field offset: 0x38
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private Dictionary<Int32, IConfigMission> _missionsIndexCache; //Field offset: 0x40
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, IConfigLiveOpsGroup> _liveOpsGroupCache; //Field offset: 0x48
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, IConfigLiveOpsGroup> _liveOpsGroupMap; //Field offset: 0x50
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 1})]
	private Dictionary<String, List`1<String>> _groupToLiveOpsIdMap; //Field offset: 0x58

	[JsonIgnore]
	public override int CalculatingMinutes
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IConfigLiveOpsGroup> Groups
	{
		 get { } //Length: 8
	}

	private IReadOnlyDictionary<String, List`1<String>> GroupToLiveOpsIdMap
	{
		private get { } //Length: 1000
	}

	[JsonIgnore]
	public override IReadOnlyList<IConfigLiveOpsEvent> LiveOps
	{
		 get { } //Length: 8
	}

	private IDictionary<String, IConfigLiveOpsEvent> LiveOpsCache
	{
		private get { } //Length: 464
	}

	private IReadOnlyDictionary<String, IConfigLiveOpsGroup> LiveOpsGroupCache
	{
		private get { } //Length: 740
	}

	private IReadOnlyDictionary<String, IConfigLiveOpsGroup> LiveOpsGroupMap
	{
		private get { } //Length: 500
	}

	[JsonIgnore]
	public override string RegularGroupId
	{
		 get { } //Length: 64
	}

	public ConfigLiveOps() { }

	[CompilerGenerated]
	internal static ConfigLiveOpsGroup <ProcessGroups>g__CreateRegularGroup|19_1() { }

	[CompilerGenerated]
	internal static IEnumerable<ConfigLiveOpsGroup> <ProcessGroups>g__CreateSeasonGroups|19_0(IEnumerable<ConfigLiveOpsEvent> events) { }

	[CompilerGenerated]
	internal static void <ProcessSeasonEvents>g__ProcessRelatedEvents|36_1(ConfigLiveOpsEvent seasonEvent, ref <>c__DisplayClass36_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static void <ProcessSeasonEvents>g__ProcessSummonEventWeeks|36_2(ConfigLiveOpsEvent seasonEvent, ref <>c__DisplayClass36_0 unnamed_param_1) { }

	public override int get_CalculatingMinutes() { }

	public override IReadOnlyList<IConfigLiveOpsGroup> get_Groups() { }

	private IReadOnlyDictionary<String, List`1<String>> get_GroupToLiveOpsIdMap() { }

	public override IReadOnlyList<IConfigLiveOpsEvent> get_LiveOps() { }

	private IDictionary<String, IConfigLiveOpsEvent> get_LiveOpsCache() { }

	private IReadOnlyDictionary<String, IConfigLiveOpsGroup> get_LiveOpsGroupCache() { }

	private IReadOnlyDictionary<String, IConfigLiveOpsGroup> get_LiveOpsGroupMap() { }

	public override string get_RegularGroupId() { }

	public override IConfigLiveOpsEvent GetLiveOps(string eventId) { }

	public override IConfigLiveOpsGroup GetLiveOpsGroup(string eventId) { }

	[IteratorStateMachine(typeof(<GetLiveOpsIdsByGroup>d__32))]
	public override IEnumerable<String> GetLiveOpsIdsByGroup(string groupId) { }

	[NullableContext(2)]
	public override IReadOnlyList<String> GetLiveOpsIdsByGroupId(string groupId) { }

	public override IConfigMission GetMission(int index) { }

	public override IConfigMission GetMission(string missionId) { }

	public override JToken GetServerJson() { }

	public override void Initialize(IDataPlayer playerData) { }

	public override bool IsValidLiveOpsVersion(string subId, int version) { }

	public override void OverrideEventsDateTime(IEnumerable<String> eventIds, SerializableDateTimeUtc dateTime, int duration) { }

	private void ProcessGroups(List<ConfigLiveOpsEvent> configLiveOpsEvents) { }

	private void ProcessSeasonEvents(List<ConfigLiveOpsEvent> allEvents) { }

	public override void UpdateConfig(bool strict) { }

}

