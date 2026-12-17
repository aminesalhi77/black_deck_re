namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal class CardComparisonResult : ICardComparisonResult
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
	private IDeckCard <FirstCard>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IDeckCard <SecondCard>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private List<CardDifference> <Differences>k__BackingField; //Field offset: 0x20

	private override IReadOnlyList<ICardDifference> BlackDeck.ICardComparisonResult.Differences
	{
		private get { } //Length: 8
	}

	private override IDeckCard BlackDeck.ICardComparisonResult.FirstCard
	{
		private get { } //Length: 8
	}

	private override IDeckCard BlackDeck.ICardComparisonResult.SecondCard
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

	public IDeckCard FirstCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IDeckCard SecondCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public CardComparisonResult(IDeckCard firstCard, IDeckCard secondCard, List<CardDifference> differences) { }

	private override IReadOnlyList<ICardDifference> BlackDeck.ICardComparisonResult.get_Differences() { }

	private override IDeckCard BlackDeck.ICardComparisonResult.get_FirstCard() { }

	private override IDeckCard BlackDeck.ICardComparisonResult.get_SecondCard() { }

	[CompilerGenerated]
	public List<CardDifference> get_Differences() { }

	[CompilerGenerated]
	public IDeckCard get_FirstCard() { }

	[CompilerGenerated]
	public IDeckCard get_SecondCard() { }

	public override ICardDifference GetDifference(CardPropertyType property) { }

	public override bool HasDifference(CardPropertyType property) { }

	[CompilerGenerated]
	public void set_Differences(List<CardDifference> value) { }

	[CompilerGenerated]
	public void set_FirstCard(IDeckCard value) { }

	[CompilerGenerated]
	public void set_SecondCard(IDeckCard value) { }

}

