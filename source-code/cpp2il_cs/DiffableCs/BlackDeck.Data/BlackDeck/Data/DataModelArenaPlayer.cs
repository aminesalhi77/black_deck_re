namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelArenaPlayer : DataModelBase, IDataModelArenaPlayer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<Int32, Int32>, FractionType> <>9__93_4; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<Int32, Int32>, Int32> <>9__93_5; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal FractionType <LoadDecks>b__93_4(KeyValuePair<Int32, Int32> v) { }

		[NullableContext(0)]
		internal int <LoadDecks>b__93_5(KeyValuePair<Int32, Int32> v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public int classId; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <get_CardClasses>b__0(DataModelCardClass cc) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass93_0
	{
		[Nullable(0)]
		public string deckId0; //Field offset: 0x10
		[Nullable(0)]
		public string deckId1; //Field offset: 0x18
		[Nullable(0)]
		public string deckId2; //Field offset: 0x20
		[Nullable(0)]
		public string deckId3; //Field offset: 0x28

		public <>c__DisplayClass93_0() { }

		[NullableContext(0)]
		internal bool <LoadDecks>b__0(NetworkPlayerDeck d) { }

		[NullableContext(0)]
		internal bool <LoadDecks>b__1(NetworkPlayerDeck d) { }

		[NullableContext(0)]
		internal bool <LoadDecks>b__2(NetworkPlayerDeck d) { }

		[NullableContext(0)]
		internal bool <LoadDecks>b__3(NetworkPlayerDeck d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass93_1
	{
		[Nullable(0)]
		public string deckId4; //Field offset: 0x10
		[Nullable(0)]
		public string deckId5; //Field offset: 0x18

		public <>c__DisplayClass93_1() { }

		[NullableContext(0)]
		internal bool <LoadDecks>b__6(NetworkPlayerDeck d) { }

		[NullableContext(0)]
		internal bool <LoadDecks>b__7(NetworkPlayerDeck d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass97_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10
		[Nullable(0)]
		public Func<DataModelTrait, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass97_0() { }

		[NullableContext(0)]
		internal bool <GetTraitLevel>b__0(DataModelTrait trait) { }

	}

	[CompilerGenerated]
	private long <TimeServer>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <Cards0>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <Cards1>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <Cards2>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <CardsGods0>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <CardsGods1>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <CardsGods2>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Single[] <AltarsMultipliers>k__BackingField; //Field offset: 0x48
	[JsonProperty("Id")]
	internal string id; //Field offset: 0x50
	[JsonProperty("Name")]
	internal string name; //Field offset: 0x58
	[JsonProperty("Avatar")]
	internal string avatar; //Field offset: 0x60
	[JsonProperty("Rank")]
	internal ObscuredInt rank; //Field offset: 0x68
	[JsonProperty("Position")]
	internal ObscuredInt position; //Field offset: 0x7C
	[JsonProperty("Bot")]
	internal ObscuredBool bot; //Field offset: 0x90
	[JsonProperty("Cups")]
	public ObscuredInt cups; //Field offset: 0x9C
	[JsonProperty("League")]
	internal Leagues league; //Field offset: 0xB0
	[JsonProperty("Faction")]
	internal Dictionary<FractionType, ObscuredInt> faction; //Field offset: 0xB8
	[JsonProperty("CardsAttack")]
	internal List<DataModelCard> cardsAttackData; //Field offset: 0xC0
	[JsonProperty("CardsDefend")]
	internal List<DataModelCard> cardsDefendData; //Field offset: 0xC8
	[JsonProperty("DeckPowerDefend")]
	public ObscuredInt deckPowerDefend; //Field offset: 0xD0
	[JsonProperty("HistoricalDeckPower")]
	public ObscuredInt historicalDeckPower; //Field offset: 0xE4
	[JsonProperty("IsDefendTime")]
	public ObscuredBool isDefendTime; //Field offset: 0xF8
	[JsonProperty("Difficulty")]
	public PlayerDifficulty difficulty; //Field offset: 0x104
	[JsonProperty("LastSyncTime")]
	private ObscuredLong lastSyncTime; //Field offset: 0x108
	[JsonProperty("Subscription")]
	private ObscuredBool subscription; //Field offset: 0x130
	[JsonProperty("CardClasses")]
	private List<DataModelCardClass> cardClasses; //Field offset: 0x140
	[JsonProperty("Traits")]
	private List<DataModelTrait> traits; //Field offset: 0x148
	[JsonProperty("CardSkins")]
	private Dictionary<String, List`1<NetworkPlayerDeckCardSkin>> cardSkins; //Field offset: 0x150

	[JsonIgnore]
	private Single[] AltarsMultipliers
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public override string Avatar
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "avatar")]
	public string avatarProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override bool Bot
	{
		 get { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "bot")]
	public bool botProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	public override IReadOnlyDictionary<CardClassType, Int32> CardClasses
	{
		 get { } //Length: 1716
	}

	[JsonIgnore]
	[ProtoMember(18, Name = "cardClasses")]
	public List<DataModelCardClass> cardClassesProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> Cards0
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> Cards1
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> Cards2
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> CardsAttackData
	{
		 get { } //Length: 116
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "cardsAttackData")]
	public List<DataModelCard> cardsAttackDataProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> CardsDefendData
	{
		 get { } //Length: 116
	}

	[JsonIgnore]
	[ProtoMember(11, Name = "cardsDefendData")]
	public List<DataModelCard> cardsDefendDataProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> CardsGods0
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> CardsGods1
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> CardsGods2
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> CardSkins
	{
		 get { } //Length: 456
	}

	[JsonIgnore]
	[ProtoMember(20, Name = "cardSkins")]
	public Dictionary<String, List`1<NetworkPlayerDeckCardSkin>> cardSkinsProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	[JsonIgnore]
	public override int Cups
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "cups")]
	public int cupsProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	public override int DeckPowerDefend
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(12, Name = "deckPowerDefend")]
	public int deckPowerDefendProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	public override PlayerDifficulty Difficulty
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(15, Name = "difficulty")]
	public int difficultyProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyDictionary<FractionType, Int32> Faction
	{
		 get { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "faction")]
	public IDictionary<Int32, Int32> factionProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	public override int HistoricalDeckPower
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(13, Name = "historicalDeckPower")]
	public int historicalDeckPowerProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	public override string Id
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "id")]
	public string idProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsDefendTime
	{
		 get { } //Length: 20
	}

	[JsonIgnore]
	[ProtoMember(14, Name = "isDefendTime")]
	public bool isDefendTimeProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	public override bool IsSubscription
	{
		 get { } //Length: 20
	}

	[JsonIgnore]
	public override long LastSyncTime
	{
		 get { } //Length: 52
	}

	[JsonIgnore]
	[ProtoMember(16, Name = "lastSyncTime")]
	public long lastSyncTimeProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	public override Leagues League
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "league")]
	public int leagueProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override string Name
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "name")]
	public string nameProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override int Position
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "position")]
	public int positionProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	public override int Rank
	{
		 get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "rank")]
	public int rankProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(17, Name = "subscription")]
	public bool subscriptionProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	public private override long TimeServer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyDictionary<String, Int32> Traits
	{
		 get { } //Length: 504
	}

	[JsonIgnore]
	[ProtoMember(19, Name = "traits")]
	public List<DataModelTrait> traitsProto
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public DataModelArenaPlayer() { }

	public override bool Equals(IDataModelArenaPlayer other) { }

	[CompilerGenerated]
	private Single[] get_AltarsMultipliers() { }

	public override string get_Avatar() { }

	public string get_avatarProto() { }

	public override bool get_Bot() { }

	public bool get_botProto() { }

	public override IReadOnlyDictionary<CardClassType, Int32> get_CardClasses() { }

	public List<DataModelCardClass> get_cardClassesProto() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_Cards0() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_Cards1() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_Cards2() { }

	public override IReadOnlyList<IDataModelCard> get_CardsAttackData() { }

	public List<DataModelCard> get_cardsAttackDataProto() { }

	public override IReadOnlyList<IDataModelCard> get_CardsDefendData() { }

	public List<DataModelCard> get_cardsDefendDataProto() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsGods0() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsGods1() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsGods2() { }

	public override IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> get_CardSkins() { }

	public Dictionary<String, List`1<NetworkPlayerDeckCardSkin>> get_cardSkinsProto() { }

	public override int get_Cups() { }

	public int get_cupsProto() { }

	public override int get_DeckPowerDefend() { }

	public int get_deckPowerDefendProto() { }

	public override PlayerDifficulty get_Difficulty() { }

	public int get_difficultyProto() { }

	public override IReadOnlyDictionary<FractionType, Int32> get_Faction() { }

	public IDictionary<Int32, Int32> get_factionProto() { }

	public override int get_HistoricalDeckPower() { }

	public int get_historicalDeckPowerProto() { }

	public override string get_Id() { }

	public string get_idProto() { }

	public override bool get_IsDefendTime() { }

	public bool get_isDefendTimeProto() { }

	public override bool get_IsSubscription() { }

	public override long get_LastSyncTime() { }

	public long get_lastSyncTimeProto() { }

	public override Leagues get_League() { }

	public int get_leagueProto() { }

	public override string get_Name() { }

	public string get_nameProto() { }

	public override int get_Position() { }

	public int get_positionProto() { }

	public override int get_Rank() { }

	public int get_rankProto() { }

	public bool get_subscriptionProto() { }

	[CompilerGenerated]
	public override long get_TimeServer() { }

	public override IReadOnlyDictionary<String, Int32> get_Traits() { }

	public List<DataModelTrait> get_traitsProto() { }

	public override float GetAltarsMultiplier(CardPropertyMultiplierType multiplierType) { }

	public override int GetTraitLevel(IConfigCard card, string cardId) { }

	private void LoadCardSkins(List<NetworkPlayerDeck> decks) { }

	public override void LoadDecks(IReadOnlyList<String> deckIds, IReadOnlyList<NetworkPlayerDeck> decks) { }

	private void LoadTraits(List<NetworkPlayerDeck> decks) { }

	[OnDeserialized]
	public void OnDeserializingMethod(StreamingContext context) { }

	[CompilerGenerated]
	private void set_AltarsMultipliers(Single[] value) { }

	public void set_avatarProto(string value) { }

	public void set_botProto(bool value) { }

	public void set_cardClassesProto(List<DataModelCardClass> value) { }

	[CompilerGenerated]
	public void set_Cards0(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	public void set_Cards1(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	public void set_Cards2(IReadOnlyList<IDataModelCard> value) { }

	public void set_cardsAttackDataProto(List<DataModelCard> value) { }

	public void set_cardsDefendDataProto(List<DataModelCard> value) { }

	[CompilerGenerated]
	public void set_CardsGods0(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	public void set_CardsGods1(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	public void set_CardsGods2(IReadOnlyList<IDataModelCard> value) { }

	public void set_cardSkinsProto(Dictionary<String, List`1<NetworkPlayerDeckCardSkin>> value) { }

	public void set_cupsProto(int value) { }

	public void set_deckPowerDefendProto(int value) { }

	public void set_difficultyProto(int value) { }

	public void set_factionProto(IDictionary<Int32, Int32> value) { }

	public void set_historicalDeckPowerProto(int value) { }

	public void set_idProto(string value) { }

	public void set_isDefendTimeProto(bool value) { }

	public void set_lastSyncTimeProto(long value) { }

	public void set_leagueProto(int value) { }

	public void set_nameProto(string value) { }

	public void set_positionProto(int value) { }

	public void set_rankProto(int value) { }

	public void set_subscriptionProto(bool value) { }

	[CompilerGenerated]
	private void set_TimeServer(long value) { }

	public void set_traitsProto(List<DataModelTrait> value) { }

	internal void Update(DataModelArenaPlayer enemyInfo, bool setAttack, bool setDefend) { }

}

