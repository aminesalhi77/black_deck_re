namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class LocalSeasonConfigProvider : ISeasonConfigProvider
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigLiveOpsEvent, Boolean> <>9__6_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<IConfigLiveOpsEvent, Boolean> <>9__14_3; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IConfigLiveOpsEvent, DateTime> <>9__14_4; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <GetCards>b__14_3(IConfigLiveOpsEvent e) { }

		[NullableContext(0)]
		internal DateTime <GetCards>b__14_4(IConfigLiveOpsEvent e) { }

		[NullableContext(0)]
		internal bool <GetSeasonConfigs>b__6_0(IConfigLiveOpsEvent x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public ISeasonCardSchedule schedule; //Field offset: 0x10
		public int currentWeek; //Field offset: 0x18
		[Nullable(0)]
		public LocalSeasonConfigProvider <>4__this; //Field offset: 0x20

		public <>c__DisplayClass14_0() { }

		[NullableContext(0)]
		internal int <GetCards>b__0(string cardId) { }

		[NullableContext(0)]
		internal DateTime <GetCards>b__1(string cardId) { }

		internal IConfigLiveOpsEvent <GetCards>g__GetSummonLiveOpsForCard|2(string cardId) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_1
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass14_1() { }

		[NullableContext(0)]
		internal bool <GetCards>b__5(IConfigLiveOpsEvent e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public LiveOpsEventType eventType; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal bool <GetSeasonEventsConfigsByType>b__0(IConfigLiveOpsEvent x) { }

	}

	[CompilerGenerated]
	private struct <GetSeasonConfigAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<IConfigSeason> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private AsyncOperationHandle<IConfigSeason> <op>5__2; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string LocalSeasonTextConfig = "LocalSeasonTextConfig"; //Field offset: 0x0
	private readonly IConfig _config; //Field offset: 0x10
	private readonly IFeatureLiveOps _featureLiveOps; //Field offset: 0x18
	private readonly DataFeatureSeason _dataFeatureSeason; //Field offset: 0x20
	private readonly Dictionary<String, List`1<IConfigLiveOpsEvent>> _seasonIdToSeasonEvents; //Field offset: 0x28

	public LocalSeasonConfigProvider(IConfig config, DataFeatureSeason dataFeatureSeason) { }

	private IReadOnlyList<IConfigCard> GetCards(String[] cardIds, int currentWeek, ISeasonCardSchedule schedule) { }

	public override IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek) { }

	public override IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek) { }

	public override IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId) { }

	public override IConfigLiveOpsEvent GetSeasonConfig(string seasonId) { }

	[AsyncStateMachine(typeof(<GetSeasonConfigAsync>d__7))]
	public override UniTask<IConfigSeason> GetSeasonConfigAsync(string seasonId) { }

	public override List<IConfigLiveOpsEvent> GetSeasonConfigs() { }

	public override IReadOnlyList<IConfigLiveOpsEvent> GetSeasonEventsConfigsByType(string seasonId, LiveOpsEventType eventType) { }

	private void InitIdToSeasonEventsDictionary() { }

}

