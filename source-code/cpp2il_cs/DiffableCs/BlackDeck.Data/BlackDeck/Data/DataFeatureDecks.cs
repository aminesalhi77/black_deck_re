namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureDecks : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Int64> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal long <GetDeckPower>b__8_0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public IDataModelDeck deck; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		[NullableContext(0)]
		internal bool <GetDeckLeaderCard>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IReadOnlyList<String> tags; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		[NullableContext(0)]
		internal IEnumerable<String> <IsCardMatchingTag>b__0(string cardTags) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_1
	{
		[Nullable(0)]
		public string cardTags; //Field offset: 0x10

		public <>c__DisplayClass11_1() { }

		[NullableContext(0)]
		internal bool <IsCardMatchingTag>b__1(string tag) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public string cardTags; //Field offset: 0x10
		[Nullable(0)]
		public Func<String, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		[NullableContext(0)]
		internal bool <GetCardsMatchingTag>b__0(string tag) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal bool <GetDeckCards>b__0(IDeckCard c) { }

	}

	private DataFeatureCardCollection _featureCardCollection; //Field offset: 0x20

	public int HeroesPoolCount
	{
		 get { } //Length: 164
	}

	public int UnitsPoolCount
	{
		 get { } //Length: 164
	}

	public DataFeatureDecks() { }

	public int get_HeroesPoolCount() { }

	public int get_UnitsPoolCount() { }

	private List<IDeckCard> GetCardsMatchingTag(IEnumerable<IDeckCard> cards, IReadOnlyList<String> tags) { }

	public IReadOnlyList<IDeckCard> GetDeckCards(string deckId, IReadOnlyList<String> availableCardTags = null) { }

	public IDeckCard GetDeckLeaderCard(string deckId, IReadOnlyList<String> availableCardTags = null) { }

	public BigNumber GetDeckPower(string deckId) { }

	public int GetFreeHeroSlots() { }

	public int GetFreeUnitsSlots() { }

	public bool IsCardMatchingTag(IDeckCard card, IReadOnlyList<String> tags) { }

	internal virtual void OnInitialize(IDataContext context) { }

}

