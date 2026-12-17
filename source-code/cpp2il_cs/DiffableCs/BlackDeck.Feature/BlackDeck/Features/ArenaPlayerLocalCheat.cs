namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class ArenaPlayerLocalCheat : IDataModelArenaPlayer
{
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Cups>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <Rank>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Position>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Avatar>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsDefendTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Leagues <League>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private IReadOnlyDictionary<FractionType, Int32> <Faction>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private IReadOnlyDictionary<CardClassType, Int32> <CardClasses>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCardClass> <cardClasses>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private IReadOnlyDictionary<String, Int32> <Traits>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private IReadOnlyList<IDataModelTrait> <traits>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> <CardSkins>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <CardsDefendData>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <CardsAttackData>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private int <DeckPowerDefend>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private int <HistoricalDeckPower>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private bool <Bot>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private PlayerDifficulty <Difficulty>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private long <LastSyncTime>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private long <TimeServer>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private bool <IsSubscription>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <Cards0>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <Cards1>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <Cards2>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <CardsGods0>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <CardsGods1>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <CardsGods2>k__BackingField; //Field offset: 0xD0
	private Single[] _altarsMultipliers; //Field offset: 0xD8

	[JsonProperty("Avatar")]
	public private override string Avatar
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Bot")]
	public private override bool Bot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("CardClasses")]
	private IReadOnlyList<IDataModelCardClass> cardClasses
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public private override IReadOnlyDictionary<CardClassType, Int32> CardClasses
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public private override IReadOnlyList<IDataModelCard> Cards0
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public private override IReadOnlyList<IDataModelCard> Cards1
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public private override IReadOnlyList<IDataModelCard> Cards2
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("CardsAttack")]
	public private override IReadOnlyList<IDataModelCard> CardsAttackData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("CardsDefend")]
	public private override IReadOnlyList<IDataModelCard> CardsDefendData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public private override IReadOnlyList<IDataModelCard> CardsGods0
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public private override IReadOnlyList<IDataModelCard> CardsGods1
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public private override IReadOnlyList<IDataModelCard> CardsGods2
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("CardSkins")]
	public private override IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> CardSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Cups")]
	public private override int Cups
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("DeckPowerDefend")]
	public private override int DeckPowerDefend
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Difficulty")]
	public private override PlayerDifficulty Difficulty
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Faction")]
	public private override IReadOnlyDictionary<FractionType, Int32> Faction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("HistoricalDeckPower")]
	public private override int HistoricalDeckPower
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Id")]
	public private override string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[JsonProperty("IsDefendTime")]
	public private override bool IsDefendTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("IsSubscription")]
	public private override bool IsSubscription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("LastSyncTime")]
	public private override long LastSyncTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("League")]
	public private override Leagues League
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Name")]
	public private override string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Position")]
	public private override int Position
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Rank")]
	public private override int Rank
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("TimeServer")]
	public private override long TimeServer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Traits")]
	private IReadOnlyList<IDataModelTrait> traits
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public private override IReadOnlyDictionary<String, Int32> Traits
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ArenaPlayerLocalCheat(IDataModelArenaPlayer other) { }

	public ArenaPlayerLocalCheat() { }

	public override bool Equals(IDataModelArenaPlayer other) { }

	[CompilerGenerated]
	public override string get_Avatar() { }

	[CompilerGenerated]
	public override bool get_Bot() { }

	[CompilerGenerated]
	private IReadOnlyList<IDataModelCardClass> get_cardClasses() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<CardClassType, Int32> get_CardClasses() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_Cards0() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_Cards1() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_Cards2() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsAttackData() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsDefendData() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsGods0() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsGods1() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsGods2() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> get_CardSkins() { }

	[CompilerGenerated]
	public override int get_Cups() { }

	[CompilerGenerated]
	public override int get_DeckPowerDefend() { }

	[CompilerGenerated]
	public override PlayerDifficulty get_Difficulty() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<FractionType, Int32> get_Faction() { }

	[CompilerGenerated]
	public override int get_HistoricalDeckPower() { }

	[CompilerGenerated]
	public override string get_Id() { }

	[CompilerGenerated]
	public override bool get_IsDefendTime() { }

	[CompilerGenerated]
	public override bool get_IsSubscription() { }

	[CompilerGenerated]
	public override long get_LastSyncTime() { }

	[CompilerGenerated]
	public override Leagues get_League() { }

	[CompilerGenerated]
	public override string get_Name() { }

	[CompilerGenerated]
	public override int get_Position() { }

	[CompilerGenerated]
	public override int get_Rank() { }

	[CompilerGenerated]
	public override long get_TimeServer() { }

	[CompilerGenerated]
	private IReadOnlyList<IDataModelTrait> get_traits() { }

	[CompilerGenerated]
	public override IReadOnlyDictionary<String, Int32> get_Traits() { }

	public override float GetAltarsMultiplier(CardPropertyMultiplierType multiplierType) { }

	public override int GetTraitLevel(IConfigCard card, string cardId) { }

	public override void LoadDecks(IReadOnlyList<String> deckIds, IReadOnlyList<NetworkPlayerDeck> decks) { }

	[CompilerGenerated]
	private void set_Avatar(string value) { }

	[CompilerGenerated]
	private void set_Bot(bool value) { }

	[CompilerGenerated]
	private void set_cardClasses(IReadOnlyList<IDataModelCardClass> value) { }

	[CompilerGenerated]
	private void set_CardClasses(IReadOnlyDictionary<CardClassType, Int32> value) { }

	[CompilerGenerated]
	private void set_Cards0(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_Cards1(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_Cards2(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_CardsAttackData(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_CardsDefendData(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_CardsGods0(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_CardsGods1(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_CardsGods2(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_CardSkins(IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> value) { }

	[CompilerGenerated]
	private void set_Cups(int value) { }

	[CompilerGenerated]
	private void set_DeckPowerDefend(int value) { }

	[CompilerGenerated]
	private void set_Difficulty(PlayerDifficulty value) { }

	[CompilerGenerated]
	private void set_Faction(IReadOnlyDictionary<FractionType, Int32> value) { }

	[CompilerGenerated]
	private void set_HistoricalDeckPower(int value) { }

	[CompilerGenerated]
	private void set_Id(string value) { }

	[CompilerGenerated]
	private void set_IsDefendTime(bool value) { }

	[CompilerGenerated]
	private void set_IsSubscription(bool value) { }

	[CompilerGenerated]
	private void set_LastSyncTime(long value) { }

	[CompilerGenerated]
	private void set_League(Leagues value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_Position(int value) { }

	[CompilerGenerated]
	private void set_Rank(int value) { }

	[CompilerGenerated]
	private void set_TimeServer(long value) { }

	[CompilerGenerated]
	private void set_traits(IReadOnlyList<IDataModelTrait> value) { }

	[CompilerGenerated]
	private void set_Traits(IReadOnlyDictionary<String, Int32> value) { }

	public void UpdateCardsDefendData(IReadOnlyList<IDataModelCard> cards) { }

	public void ValidateData() { }

}

