namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureSummon : FeatureBase, IFeatureSummon, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<SummonCardRequest> <>9__24_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataSummonItem, SummonRarityType> <>9__37_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair`2<SummonRarityType, Single>, Single> <>9__37_3; //Field offset: 0x18
		[Nullable(0)]
		public static Func<ISummonIndex, Boolean> <>9__37_5; //Field offset: 0x20
		[Nullable(0)]
		public static Func<KeyValuePair`2<SummonRarityType, Single>, Single> <>9__38_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal float <GetMultipliedSummonDropRates>b__38_1(KeyValuePair<SummonRarityType, Single> pair) { }

		[NullableContext(0)]
		internal SummonRarityType <GetRawSummonDropRates>b__37_1(IDataSummonItem item) { }

		[NullableContext(0)]
		internal float <GetRawSummonDropRates>b__37_3(KeyValuePair<SummonRarityType, Single> pair) { }

		[NullableContext(0)]
		internal bool <GetRawSummonDropRates>b__37_5(ISummonIndex i) { }

		internal void <Summon>b__24_0(SummonCardRequest request) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		public SummonRarityType rarity; //Field offset: 0x10

		public <>c__DisplayClass35_0() { }

		[NullableContext(0)]
		internal bool <CalculateChances>b__0(IDataSummonItem item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		[Nullable(0)]
		public FeatureSummon <>4__this; //Field offset: 0x10
		public SummonRarityType minRarity; //Field offset: 0x18

		public <>c__DisplayClass37_0() { }

		[NullableContext(0)]
		internal RarityType <GetRawSummonDropRates>b__0(IDataSummonItem item) { }

		[NullableContext(0)]
		internal bool <GetRawSummonDropRates>b__2(KeyValuePair<SummonRarityType, Single> pair) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		public SummonRarityType minRarity; //Field offset: 0x10

		public <>c__DisplayClass38_0() { }

		[NullableContext(0)]
		internal bool <GetMultipliedSummonDropRates>b__0(KeyValuePair<SummonRarityType, Single> pair) { }

	}

	[CompilerGenerated]
	private struct <SendRequest>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public FeatureSummon <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public SummonCardRequest request; //Field offset: 0x20
		private int <summonCounter>5__2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<SummonCardRequest> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Action<IDataEventSummon> OnSummon; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Is3DChip>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <CanPurchaseChipsViaGems>k__BackingField; //Field offset: 0x19
	private UniTask _summonTask; //Field offset: 0x20
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x30
	private IFeatureResources _featureResources; //Field offset: 0x38
	private DataFeatureSummon _dataFeatureSummon; //Field offset: 0x40
	private Dictionary<String, Dictionary`2<SummonRarityType, Single>> _cachedRawDropChances; //Field offset: 0x48

	public override event Action<IDataEventSummon> OnSummon
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public private override bool CanPurchaseChipsViaGems
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private override bool Is3DChip
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public FeatureSummon() { }

	[CompilerGenerated]
	internal static float <GetRawSummonDropRates>g__GetBaseChance|37_4(IDataSummonItem summonItem) { }

	[CompilerGenerated]
	private void <OnInitialized>b__17_0() { }

	[CompilerGenerated]
	public override void add_OnSummon(Action<IDataEventSummon> value) { }

	private IReadOnlyList<Single> CalculateChances(string summonType, SummonRarityType[] rarities) { }

	public override bool CheckSummonChipPrice(string summonType, int amount) { }

	public override bool CheckSummonPrice(string summonType, bool isPriceGem, int amount) { }

	public override bool CheckSummonPrice10(string summonType) { }

	[CompilerGenerated]
	public override bool get_CanPurchaseChipsViaGems() { }

	[CompilerGenerated]
	public override bool get_Is3DChip() { }

	public override int GetChipPrice(string summonType) { }

	public override Dictionary<SummonRarityType, Single> GetMultipliedSummonDropRates(string summonType) { }

	public override IReadOnlyList<IDataSummonCard> GetPossibleCards(string summonType) { }

	public override string GetRarityName(SummonRarityType rarity) { }

	public override string GetRarityStringColor(RarityType rarity) { }

	public override RarityType GetRarityType(SummonRarityType summonRarityType) { }

	public override IReadOnlyDictionary<SummonRarityType, Single> GetRawSummonDropRates(string summonType) { }

	public override string GetSummonChipCurrency(string summonType) { }

	public override Dictionary<SummonRarityType, Single> GetSummonDropRates(string summonType) { }

	public override IDataSummonItem GetSummonItem(string summonType, SummonRarityType rarity) { }

	public override IDataSummonPanelConfig GetSummonPanelConfig(string summonType) { }

	public override int GetSummonPrice(string summonType) { }

	public override int GetSummonPrice10(string summonType) { }

	public override int GetSummonPriceCustom(string summonType, int summonCount) { }

	private void InvokeOnSummon(IEventBase eventBase) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[NullableContext(2)]
	private void OnRemoteConfigUpdated(SayKitRemoteConfig config) { }

	public override IBaseWindow OpenSummonWindow(int tabIndex = 0, string tab = "") { }

	[CompilerGenerated]
	public override void remove_OnSummon(Action<IDataEventSummon> value) { }

	[AsyncStateMachine(typeof(<SendRequest>d__40))]
	private UniTask SendRequest(SummonCardRequest request) { }

	[CompilerGenerated]
	private void set_CanPurchaseChipsViaGems(bool value) { }

	[CompilerGenerated]
	private void set_Is3DChip(bool value) { }

	public override void Summon(string summonType, int amount, bool isChips = false, bool isRewardAd = false) { }

}

