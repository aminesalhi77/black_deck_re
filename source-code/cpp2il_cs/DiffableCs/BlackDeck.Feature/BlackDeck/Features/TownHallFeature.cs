namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class TownHallFeature : FeatureBase, IFeatureTownHall, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<ResourceType, Int32>, Boolean> <>9__14_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<ResourceType, Int32>, String> <>9__14_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetUpgradePriceString>b__14_0(KeyValuePair<ResourceType, Int32> kp) { }

		[NullableContext(0)]
		internal string <GetUpgradePriceString>b__14_1(KeyValuePair<ResourceType, Int32> kp) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(0)]
		public IReadOnlyDictionary<ResourceType, Int32> altPrice; //Field offset: 0x10
		[Nullable(0)]
		public TownHallFeature <>4__this; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		[NullableContext(0)]
		internal bool <IsCanShowAltPrice>b__0(KeyValuePair<ResourceType, Int32> value) { }

		[NullableContext(0)]
		internal bool <IsCanShowAltPrice>b__1(KeyValuePair<ResourceType, Int32> kp) { }

	}

	[CompilerGenerated]
	private struct <UpgradeTownHall>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TownHallFeature <>4__this; //Field offset: 0x18
		public FractionType fractionType; //Field offset: 0x20
		public bool altPrice; //Field offset: 0x24
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<TownHallUpgradeRequest> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action<FractionType> OnTownHallUpgraded; //Field offset: 0x10
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x18
	private DataFeatureTownHall _dataFeatureTownHall; //Field offset: 0x20

	public override event Action<FractionType> OnTownHallUpgraded
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public TownHallFeature() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <IsCanBuyUpgrade>b__19_0(KeyValuePair<ResourceType, Int32> kp) { }

	[CompilerGenerated]
	public override void add_OnTownHallUpgraded(Action<FractionType> value) { }

	public override int GetAlertsCount() { }

	public override int GetCurrentBonus(FractionType fractionType) { }

	public override int GetCurrentLevel(FractionType fractionType) { }

	private int GetMedalConversionRate(ResourceType from, ResourceType to) { }

	public override int GetNextLevelBonus(FractionType fractionType) { }

	private ResourceType GetResourceForLeague(Leagues league) { }

	public override ResourceType GetResourceTypeForUpgrade(FractionType fractionType) { }

	public override IReadOnlyDictionary<ResourceType, Int32> GetUpgradePrice(FractionType fractionType, bool altPrice) { }

	public override string GetUpgradePriceString(FractionType fractionType, bool altPrice) { }

	private void InvokeOnTownHallUpgraded(IEventBase eventBase) { }

	public override bool IsCanBuyUpgrade(FractionType fractionType, bool altPrice) { }

	public override bool IsCanShowAltPrice(FractionType fractionType) { }

	public override bool IsLock() { }

	public override bool IsMaxLevel(FractionType fractionType) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnTownHallUpgraded(Action<FractionType> value) { }

	[AsyncStateMachine(typeof(<UpgradeTownHall>d__9))]
	public override UniTask UpgradeTownHall(FractionType fractionType, bool altPrice) { }

}

