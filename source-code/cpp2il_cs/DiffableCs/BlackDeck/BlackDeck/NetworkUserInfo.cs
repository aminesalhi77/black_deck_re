namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkUserInfo : IDataModelArenaPlayer, IEquatable<NetworkUserInfo>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<Int32, Int32>, FractionType> <>9__121_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<Int32, Int32>, Int32> <>9__121_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair`2<Int32, Int32>, CardClassType> <>9__121_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<KeyValuePair`2<Int32, Int32>, Int32> <>9__121_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal FractionType <LoadDeckBonuses>b__121_0(KeyValuePair<Int32, Int32> v) { }

		[NullableContext(0)]
		internal int <LoadDeckBonuses>b__121_1(KeyValuePair<Int32, Int32> v) { }

		[NullableContext(0)]
		internal CardClassType <LoadDeckBonuses>b__121_2(KeyValuePair<Int32, Int32> v) { }

		[NullableContext(0)]
		internal int <LoadDeckBonuses>b__121_3(KeyValuePair<Int32, Int32> v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass115_0
	{
		[Nullable(0)]
		public string deckId0; //Field offset: 0x10
		[Nullable(0)]
		public string deckId1; //Field offset: 0x18
		[Nullable(0)]
		public string deckId2; //Field offset: 0x20
		[Nullable(0)]
		public string deckId3; //Field offset: 0x28

		public <>c__DisplayClass115_0() { }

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
	private sealed class <>c__DisplayClass115_1
	{
		[Nullable(0)]
		public string deckId4; //Field offset: 0x10
		[Nullable(0)]
		public string deckId5; //Field offset: 0x18

		public <>c__DisplayClass115_1() { }

		[NullableContext(0)]
		internal bool <LoadDecks>b__4(NetworkPlayerDeck d) { }

		[NullableContext(0)]
		internal bool <LoadDecks>b__5(NetworkPlayerDeck d) { }

	}

	[JsonProperty("Id")]
	private string id; //Field offset: 0x10
	[JsonProperty("Name")]
	private string name; //Field offset: 0x18
	[JsonProperty("AvatarUrl")]
	private string avatarUrl; //Field offset: 0x20
	[JsonProperty("GuildRole")]
	private int guildRole; //Field offset: 0x28
	[JsonProperty("LastSyncTime")]
	private long lastSyncTime; //Field offset: 0x30
	[JsonProperty("Metadata")]
	private NetworkUserMetadata metadata; //Field offset: 0x38
	[JsonProperty("Subscription")]
	private bool subscription; //Field offset: 0x40
	[JsonProperty("IsChampion")]
	private bool isChampion; //Field offset: 0x41
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<IDataModelCard> <Cards0>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<IDataModelCard> <Cards1>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<IDataModelCard> <Cards2>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<IDataModelCard> <CardsGods0>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<IDataModelCard> <CardsGods1>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IReadOnlyList<IDataModelCard> <CardsGods2>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private long <TimeServer>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private IReadOnlyList<IDataModelCard> <CardsDefendData>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private IReadOnlyList<String> <DeadDefendCards>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private string <DefendDeckId>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private Single[] <AltarsMultipliers>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private int <AltarDamageReceived>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private bool <AltarDead>k__BackingField; //Field offset: 0xA4
	private Leagues _league; //Field offset: 0xA8
	private Dictionary<FractionType, Int32> _faction; //Field offset: 0xB0
	private Dictionary<CardClassType, Int32> _cardClasses; //Field offset: 0xB8
	private readonly Dictionary<String, List`1<NetworkPlayerDeckCardSkin>> _cardSkins; //Field offset: 0xC0
	private readonly Dictionary<String, Int32> _traits; //Field offset: 0xC8

	[JsonIgnore]
	public private int AltarDamageReceived
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public private bool AltarDead
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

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
	public int AvatarIndex
	{
		 get { } //Length: 44
	}

	[JsonIgnore]
	public override bool Bot
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyDictionary<CardClassType, Int32> CardClasses
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public private override IReadOnlyList<IDataModelCard> Cards0
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public private override IReadOnlyList<IDataModelCard> Cards1
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public private override IReadOnlyList<IDataModelCard> Cards2
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IDataModelCard> CardsAttackData
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public private override IReadOnlyList<IDataModelCard> CardsDefendData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public private override IReadOnlyList<IDataModelCard> CardsGods0
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public private override IReadOnlyList<IDataModelCard> CardsGods1
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public private override IReadOnlyList<IDataModelCard> CardsGods2
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> CardSkins
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int Cups
	{
		 get { } //Length: 124
	}

	[JsonIgnore]
	public private IReadOnlyList<String> DeadDefendCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	public override int DeckPowerDefend
	{
		 get { } //Length: 124
	}

	[JsonIgnore]
	public string DefendDeckId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	public override PlayerDifficulty Difficulty
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyDictionary<FractionType, Int32> Faction
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public GuildRole GuildRole
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int HistoricalDeckPower
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override string Id
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public bool IsChampion
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsDefendTime
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsSubscription
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override long LastSyncTime
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override Leagues League
	{
		 get { } //Length: 408
	}

	[JsonIgnore]
	public NetworkUserMetadata Metadata
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override string Name
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int Position
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int Rank
	{
		 get { } //Length: 124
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
		 get { } //Length: 8
	}

	public NetworkUserInfo(string id, string name, string avatarUrl, int guildRole, NetworkUserMetadata metadata) { }

	[JsonConstructor]
	public NetworkUserInfo() { }

	public NetworkUserInfo(NetworkUserInfo other) { }

	public override bool Equals(NetworkUserInfo other) { }

	public override bool Equals(IDataModelArenaPlayer other) { }

	[CompilerGenerated]
	public int get_AltarDamageReceived() { }

	[CompilerGenerated]
	public bool get_AltarDead() { }

	[CompilerGenerated]
	private Single[] get_AltarsMultipliers() { }

	public override string get_Avatar() { }

	public int get_AvatarIndex() { }

	public override bool get_Bot() { }

	public override IReadOnlyDictionary<CardClassType, Int32> get_CardClasses() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_Cards0() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_Cards1() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_Cards2() { }

	public override IReadOnlyList<IDataModelCard> get_CardsAttackData() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsDefendData() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsGods0() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsGods1() { }

	[CompilerGenerated]
	public override IReadOnlyList<IDataModelCard> get_CardsGods2() { }

	public override IReadOnlyDictionary<String, List`1<NetworkPlayerDeckCardSkin>> get_CardSkins() { }

	public override int get_Cups() { }

	[CompilerGenerated]
	public IReadOnlyList<String> get_DeadDefendCards() { }

	public override int get_DeckPowerDefend() { }

	[CompilerGenerated]
	public string get_DefendDeckId() { }

	public override PlayerDifficulty get_Difficulty() { }

	public override IReadOnlyDictionary<FractionType, Int32> get_Faction() { }

	public GuildRole get_GuildRole() { }

	public override int get_HistoricalDeckPower() { }

	public override string get_Id() { }

	public bool get_IsChampion() { }

	public override bool get_IsDefendTime() { }

	public override bool get_IsSubscription() { }

	public override long get_LastSyncTime() { }

	public override Leagues get_League() { }

	public NetworkUserMetadata get_Metadata() { }

	public override string get_Name() { }

	public override int get_Position() { }

	public override int get_Rank() { }

	[CompilerGenerated]
	public override long get_TimeServer() { }

	public override IReadOnlyDictionary<String, Int32> get_Traits() { }

	public override float GetAltarsMultiplier(CardPropertyMultiplierType multiplierType) { }

	public override int GetTraitLevel(IConfigCard card, string cardId) { }

	public void LoadCardsDefend(NetworkPlayerDeck deck) { }

	private void LoadCardSkins(List<NetworkPlayerDeck> decks) { }

	private void LoadDeckBonuses(NetworkPlayerDeck deck) { }

	private void LoadDeckGodsBonuses(NetworkPlayerDeck deck) { }

	public override void LoadDecks(IReadOnlyList<String> deckIds, IReadOnlyList<NetworkPlayerDeck> decks) { }

	private void LoadTraits(List<NetworkPlayerDeck> decks) { }

	[OnDeserialized]
	private void OnDeserializingMethod(StreamingContext context) { }

	[CompilerGenerated]
	private void set_AltarDamageReceived(int value) { }

	[CompilerGenerated]
	private void set_AltarDead(bool value) { }

	[CompilerGenerated]
	private void set_AltarsMultipliers(Single[] value) { }

	[CompilerGenerated]
	private void set_Cards0(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_Cards1(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_Cards2(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_CardsDefendData(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_CardsGods0(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_CardsGods1(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_CardsGods2(IReadOnlyList<IDataModelCard> value) { }

	[CompilerGenerated]
	private void set_DeadDefendCards(IReadOnlyList<String> value) { }

	[CompilerGenerated]
	public void set_DefendDeckId(string value) { }

	[CompilerGenerated]
	private void set_TimeServer(long value) { }

	private void UpdateCardSkins(NetworkPlayerDeck deck) { }

	private void UpdateTraits(NetworkPlayerDeck deck) { }

}

