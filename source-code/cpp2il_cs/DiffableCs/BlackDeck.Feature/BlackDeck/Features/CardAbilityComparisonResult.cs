namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal class CardAbilityComparisonResult : ICardAbilityComparisonResult
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public CardPropertyType property; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		[NullableContext(0)]
		internal bool <HasDifference>b__0(CardDifference d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public CardPropertyType property; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <GetDifference>b__0(CardDifference d) { }

	}

	[CompilerGenerated]
	private IConfigAbilityBase <FirstAbility>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IConfigAbilityBase <SecondAbility>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private List<CardDifference> <Differences>k__BackingField; //Field offset: 0x20

	private override IReadOnlyList<ICardDifference> BlackDeck.ICardAbilityComparisonResult.Differences
	{
		private get { } //Length: 8
	}

	private override IConfigAbilityBase BlackDeck.ICardAbilityComparisonResult.FirstAbility
	{
		private get { } //Length: 8
	}

	private override IConfigAbilityBase BlackDeck.ICardAbilityComparisonResult.SecondAbility
	{
		private get { } //Length: 8
	}

	public List<CardDifference> Differences
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IConfigAbilityBase FirstAbility
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IConfigAbilityBase SecondAbility
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public CardAbilityComparisonResult(IConfigAbilityBase firstAbility, IConfigAbilityBase secondAbility, List<CardDifference> differences) { }

	private override IReadOnlyList<ICardDifference> BlackDeck.ICardAbilityComparisonResult.get_Differences() { }

	private override IConfigAbilityBase BlackDeck.ICardAbilityComparisonResult.get_FirstAbility() { }

	private override IConfigAbilityBase BlackDeck.ICardAbilityComparisonResult.get_SecondAbility() { }

	[CompilerGenerated]
	public List<CardDifference> get_Differences() { }

	[CompilerGenerated]
	public IConfigAbilityBase get_FirstAbility() { }

	[CompilerGenerated]
	public IConfigAbilityBase get_SecondAbility() { }

	public override ICardDifference GetDifference(CardPropertyType property) { }

	public override bool HasDifference(CardPropertyType property) { }

	[CompilerGenerated]
	public void set_Differences(List<CardDifference> value) { }

	[CompilerGenerated]
	public void set_FirstAbility(IConfigAbilityBase value) { }

	[CompilerGenerated]
	public void set_SecondAbility(IConfigAbilityBase value) { }

}

