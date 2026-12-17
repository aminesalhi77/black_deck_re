namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigLiveOpsSummonRaw : ConfigLiveOpsSummon
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Comparison<LiveOpsSummonProbabilityRaw> <>9__3_0; //Field offset: 0x8
		[Nullable(0)]
		public static Comparison<LiveOpsSummonCardsRaw> <>9__3_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <OnAfterDeserialize>b__3_0(LiveOpsSummonProbabilityRaw x, LiveOpsSummonProbabilityRaw y) { }

		[NullableContext(0)]
		internal int <OnAfterDeserialize>b__3_1(LiveOpsSummonCardsRaw x, LiveOpsSummonCardsRaw y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public LiveOpsSummonProbabilityRaw probability; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal bool <CreteSummonPanels>b__0(LiveOpsSummonCardsRaw x) { }

	}

	[SerializeField]
	private LiveOpsSummonProbabilityRaw[] summonProbability; //Field offset: 0x88
	[SerializeField]
	private LiveOpsSummonCardsRaw[] summonCards; //Field offset: 0x90
	[SerializeField]
	private string summonCurrency; //Field offset: 0x98

	public ConfigLiveOpsSummonRaw() { }

	private DataSummonItem CreteSummonPanel(LiveOpsSummonProbabilityRaw probability, LiveOpsSummonCardsRaw card) { }

	private DataSummonPanelConfig CreteSummonPanels(LiveOpsSummonProbabilityRaw[] probabilitys, LiveOpsSummonCardsRaw[] cards) { }

	public virtual void OnAfterDeserialize() { }

}

