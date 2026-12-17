namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureFragmentSummon : FeatureBase, IFeatureFragmentSummon, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		[NullableContext(0)]
		internal bool <GetShardPrice>b__0(IFragmentSummonCardConfig f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		[NullableContext(0)]
		internal bool <Transition>b__0(IFragmentSummonCardConfig f) { }

	}

	[CompilerGenerated]
	private Action<IConfigCard> OnFragmentSummon; //Field offset: 0x10
	private DataFeatureFragmentSummon _dataFeatureFragmentSummon; //Field offset: 0x18

	public override event Action<IConfigCard> OnFragmentSummon
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public FeatureFragmentSummon() { }

	[CompilerGenerated]
	public override void add_OnFragmentSummon(Action<IConfigCard> value) { }

	public override int GetAlerts() { }

	public override IReadOnlyList<IFragmentSummonCardConfig> GetAvailableIdsCardConfigs() { }

	public override IConfigCard GetCardConfig(string gameItemId) { }

	public override string GetCardId(string gameItemId) { }

	public override string GetPriceString(IConfigCard configCard, string format, bool highlightDeficit) { }

	public override int GetShardCount(string cardId) { }

	public override string GetShardId(string cardId) { }

	public override int GetShardPrice(string cardId) { }

	private void InvokeFragmentSummon(IEventBase eventBase) { }

	public override bool IsCardLimit(string cardId) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	[CompilerGenerated]
	public override void remove_OnFragmentSummon(Action<IConfigCard> value) { }

	public override void Summon(string cardId) { }

	public override void Transition(string cardId) { }

}

