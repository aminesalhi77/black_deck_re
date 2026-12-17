namespace BlackDeck.Features;

[UsedImplicitly]
public class FeatureGodsSummon : FeatureBase, IFeatureGodsSummon, IFeature
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IConfigGodsSummonDropType, Boolean> <>9__5_0; //Field offset: 0x8
		public static Func<IDeckCard, BigNumber> <>9__5_2; //Field offset: 0x10
		public static Func<IDeckCard, String> <>9__5_3; //Field offset: 0x18
		public static Func<IConfigGodsSummonDropType, Boolean> <>9__5_1; //Field offset: 0x20
		public static Func<IDeckCard, BigNumber> <>9__5_4; //Field offset: 0x28
		public static Func<IDeckCard, String> <>9__5_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <GetTopPowerIds>b__5_0(IConfigGodsSummonDropType d) { }

		internal bool <GetTopPowerIds>b__5_1(IConfigGodsSummonDropType d) { }

		internal BigNumber <GetTopPowerIds>b__5_2(IDeckCard g) { }

		internal string <GetTopPowerIds>b__5_3(IDeckCard c) { }

		internal BigNumber <GetTopPowerIds>b__5_4(IDeckCard g) { }

		internal string <GetTopPowerIds>b__5_5(IDeckCard c) { }

	}

	[CompilerGenerated]
	private struct <Summon>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		public AsyncUniTaskMethodBuilder<IReadOnlyList`1<ISummonItem>> <>t__builder; //Field offset: 0x8
		public FeatureGodsSummon <>4__this; //Field offset: 0x20
		public int amount; //Field offset: 0x28
		public ResourceType resource; //Field offset: 0x2C
		public int price; //Field offset: 0x30
		public CancellationToken token; //Field offset: 0x38
		private DataRequestGodsSummon <request>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<DataRequestGodsSummon> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(1)]
	private IFeatureGods _featureGods; //Field offset: 0x10
	[Nullable(1)]
	private IFeatureTutorial _featureTutorial; //Field offset: 0x18
	private bool _isSummonProcess; //Field offset: 0x20

	public FeatureGodsSummon() { }

	public override bool CheckSummonGemPrice(int amount) { }

	public override bool CheckSummonGemPrice10() { }

	public override int GetSummonGemPrice() { }

	public override int GetSummonGemPrice10() { }

	[NullableContext(1)]
	public List<String> GetTopPowerIds() { }

	public virtual void OnInitialized() { }

	[AsyncStateMachine(typeof(<Summon>d__4))]
	public override UniTask<IReadOnlyList`1<ISummonItem>> Summon(int amount, ResourceType resource, int price, CancellationToken token) { }

}

