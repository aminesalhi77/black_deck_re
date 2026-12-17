namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class ArenaPlayerLocal : IDataModelArenaPlayer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<FractionType, FractionType> <>9__31_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, IDataModelCard> <>9__37_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, IDataModelCard> <>9__39_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IDataModelCard <get_CardsAttackData>b__39_0(IDeckCard card) { }

		[NullableContext(0)]
		internal IDataModelCard <get_CardsDefendData>b__37_0(IDeckCard card) { }

		internal FractionType <get_Faction>b__31_0(FractionType value) { }

	}

	protected IDataContext _context; //Field offset: 0x10
	protected IDataPlayer _player; //Field offset: 0x18
	protected IConfig _config; //Field offset: 0x20
	private DataFeatureDecks _dataFeatureDecks; //Field offset: 0x28
	private DataFeatureTownHall _dataFeatureTownHall; //Field offset: 0x30

	[JsonProperty("Avatar")]
	public override string Avatar
	{
		 get { } //Length: 188
	}

	[JsonProperty("Bot")]
	public override bool Bot
	{
		 get { } //Length: 8
	}

	[JsonProperty("CardClasses")]
	private IReadOnlyList<IDataModelCardClass> cardClasses
	{
		private get { } //Length: 280
	}

	[JsonIgnore]
	public override IReadOnlyDictionary<CardClassType, Int32> CardClasses
	{
		 get { } //Length: 1636
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> Cards0
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> Cards1
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> Cards2
	{
		 get { } //Length: 8
	}

	[JsonProperty("CardsAttack")]
	public override IReadOnlyList<IDataModelCard> CardsAttackData
	{
		 get { } //Length: 1104
	}

	[JsonProperty("CardsDefend")]
	public override IReadOnlyList<IDataModelCard> CardsDefendData
	{
		 get { } //Length: 1196
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> CardsGods0
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> CardsGods1
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> CardsGods2
	{
		 get { } //Length: 8
	}

	[JsonProperty("CardSkins")]
	public override IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> CardSkins
	{
		 get { } //Length: 2160
	}

	[JsonProperty("Cups")]
	public override int Cups
	{
		 get { } //Length: 280
	}

	[JsonProperty("DeckPowerDefend")]
	public override int DeckPowerDefend
	{
		 get { } //Length: 380
	}

	[JsonProperty("Difficulty")]
	public override PlayerDifficulty Difficulty
	{
		 get { } //Length: 8
	}

	[JsonProperty("Faction")]
	public override IReadOnlyDictionary<FractionType, Int32> Faction
	{
		 get { } //Length: 456
	}

	[JsonProperty("HistoricalDeckPower")]
	public override int HistoricalDeckPower
	{
		 get { } //Length: 164
	}

	[JsonProperty("Id")]
	public override string Id
	{
		 get { } //Length: 160
	}

	[JsonIgnore]
	[JsonProperty("IsDefendTime")]
	public override bool IsDefendTime
	{
		 get { } //Length: 8
	}

	public override bool IsSubscription
	{
		 get { } //Length: 184
	}

	[JsonProperty("LastSyncTime")]
	public override long LastSyncTime
	{
		 get { } //Length: 4
	}

	[JsonProperty("League")]
	public override Leagues League
	{
		 get { } //Length: 284
	}

	[JsonProperty("Name")]
	public override string Name
	{
		 get { } //Length: 164
	}

	[JsonProperty("Position")]
	public override int Position
	{
		 get { } //Length: 284
	}

	[JsonProperty("Rank")]
	public override int Rank
	{
		 get { } //Length: 164
	}

	[JsonProperty("TimeServer")]
	public override long TimeServer
	{
		 get { } //Length: 344
	}

	[JsonProperty("Traits")]
	private IReadOnlyList<IDataModelTrait> traits
	{
		private get { } //Length: 280
	}

	[JsonIgnore]
	public override IReadOnlyDictionary<String, Int32> Traits
	{
		 get { } //Length: 1300
	}

	public ArenaPlayerLocal(IDataContext context) { }

	[CompilerGenerated]
	private int <get_Faction>b__31_1(FractionType value) { }

	public override bool Equals(IDataModelArenaPlayer other) { }

	public override string get_Avatar() { }

	public override bool get_Bot() { }

	private IReadOnlyList<IDataModelCardClass> get_cardClasses() { }

	public override IReadOnlyDictionary<CardClassType, Int32> get_CardClasses() { }

	public override IReadOnlyList<IDataModelCard> get_Cards0() { }

	public override IReadOnlyList<IDataModelCard> get_Cards1() { }

	public override IReadOnlyList<IDataModelCard> get_Cards2() { }

	public override IReadOnlyList<IDataModelCard> get_CardsAttackData() { }

	public override IReadOnlyList<IDataModelCard> get_CardsDefendData() { }

	public override IReadOnlyList<IDataModelCard> get_CardsGods0() { }

	public override IReadOnlyList<IDataModelCard> get_CardsGods1() { }

	public override IReadOnlyList<IDataModelCard> get_CardsGods2() { }

	public override IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> get_CardSkins() { }

	public override int get_Cups() { }

	public override int get_DeckPowerDefend() { }

	public override PlayerDifficulty get_Difficulty() { }

	public override IReadOnlyDictionary<FractionType, Int32> get_Faction() { }

	public override int get_HistoricalDeckPower() { }

	public override string get_Id() { }

	public override bool get_IsDefendTime() { }

	public override bool get_IsSubscription() { }

	public override long get_LastSyncTime() { }

	public override Leagues get_League() { }

	public override string get_Name() { }

	public override int get_Position() { }

	public override int get_Rank() { }

	public override long get_TimeServer() { }

	private IReadOnlyList<IDataModelTrait> get_traits() { }

	public override IReadOnlyDictionary<String, Int32> get_Traits() { }

	public override float GetAltarsMultiplier(CardPropertyMultiplierType multiplierType) { }

	public override int GetTraitLevel(IConfigCard card, string cardId) { }

	public void LoadCardsDefend(NetworkPlayerDeck deck) { }

	public override void LoadDecks(IReadOnlyList<String> deckIds, IReadOnlyList<NetworkPlayerDeck> decks) { }

}

