namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureCardCollection : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		[NullableContext(0)]
		internal bool <GetCard>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IEnumerable<String> cardIds; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		[NullableContext(0)]
		internal bool <GetCards>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		[Nullable(0)]
		public DataFeatureCardCollection <>4__this; //Field offset: 0x10
		public BattleTeamType team; //Field offset: 0x18
		[Nullable(0)]
		public IDataModelArenaPlayer arenaPlayer; //Field offset: 0x20

		public <>c__DisplayClass32_0() { }

		[NullableContext(0)]
		internal IDeckCard <CreateDeckCards>b__0(IDataModelCard d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		[Nullable(0)]
		public DataFeatureCardCollection <>4__this; //Field offset: 0x10
		public bool isNotCollected; //Field offset: 0x18
		public BattleTeamType team; //Field offset: 0x1C
		[Nullable(0)]
		public IDataModelArenaPlayer arenaPlayer; //Field offset: 0x20

		public <>c__DisplayClass33_0() { }

		[NullableContext(0)]
		internal IDeckCard <CreateDeckCardsGods>b__0(IDataModelCard d) { }

	}

	[CompilerGenerated]
	private IReadOnlyList<IDeckCard> <Cards>k__BackingField; //Field offset: 0x20
	private DataFeatureArena _dataFeatureArena; //Field offset: 0x28

	public private IReadOnlyList<IDeckCard> Cards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int HeroesPoolCount
	{
		 get { } //Length: 164
	}

	public bool IsHeroesMaxPool
	{
		 get { } //Length: 48
	}

	public bool IsUnitsMaxPool
	{
		 get { } //Length: 48
	}

	public int MaxHeroesPoolAmount
	{
		 get { } //Length: 404
	}

	public int MaxUnitsPoolAmount
	{
		 get { } //Length: 404
	}

	public int UnitsPoolCount
	{
		 get { } //Length: 164
	}

	public DataFeatureCardCollection() { }

	public IDeckCard CreateDeckCard(IDeckCard inCard) { }

	public IDeckCard CreateDeckCard(IDataModelCard dataDeckCard, BattleTeamType team = 0, IDataModelArenaPlayer arenaPlayer = null, bool isDead = false) { }

	public IDeckCard CreateDeckCard(string name, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<Int32> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, BattleTeamType team = 0, bool inCage = false, int foilLevel = 0, bool isSupportFoil = true, IDataModelArenaPlayer arenaPlayer = null, string cardId = "", int traitLevel = 0, string skinId = null) { }

	public IDeckCard CreateDeckCard(IStageCardsConfig inCard) { }

	public IDeckCard CreateDeckCardGods(string name, bool isNotCollected, BattleTeamType team = 0) { }

	public IDeckCard CreateDeckCardGods(IDeckCard inCard, bool isNotCollected) { }

	public IDeckCard CreateDeckCardGods(IDataModelCard dataDeckCard, bool isNotCollected, BattleTeamType team = 0, IDataModelArenaPlayer arenaPlayer = null) { }

	public IDeckCard CreateDeckCardGuildBoss(IStageCardsConfig inCard, BattleTeamType team = 1) { }

	public IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, BattleTeamType team = 1, IDataModelArenaPlayer arenaPlayer = null) { }

	public IReadOnlyList<IDeckCard> CreateDeckCardsGods(IReadOnlyList<IDataModelCard> dataDeckCards, bool isNotCollected, BattleTeamType team = 1, IDataModelArenaPlayer arenaPlayer = null) { }

	public IDeckCard CreateMaxDeckCardGods(string name, bool isNotCollected) { }

	[CompilerGenerated]
	public IReadOnlyList<IDeckCard> get_Cards() { }

	public int get_HeroesPoolCount() { }

	public bool get_IsHeroesMaxPool() { }

	public bool get_IsUnitsMaxPool() { }

	public int get_MaxHeroesPoolAmount() { }

	public int get_MaxUnitsPoolAmount() { }

	public int get_UnitsPoolCount() { }

	public IDeckCard GetCard(string cardId) { }

	public List<IDeckCard> GetCards(IEnumerable<String> cardIds) { }

	public IDeckCard GetDeckCard(IDataModelCard dataDeckCard, BattleTeamType team = 0, IDataModelArenaPlayer arenaPlayer = null, bool inCage = false, IStageCardsConfig stageCardConfig = null, bool isSupportFoil = true, bool isDead = false, bool isNotCollected = false, int traitLevel = 0, string skinId = null) { }

	private DataDeckCardLocal GetDeckCardLocal(string configId, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<Int32> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, int foilLevel = 0, string cardId = "") { }

	public IExpCard GetResourceCard(ResourceType resourceType, int amount, bool isMergeResource = false) { }

	internal virtual void OnInitialize(IDataContext context) { }

	[CompilerGenerated]
	private void set_Cards(IReadOnlyList<IDeckCard> value) { }

	public void SetCards(IReadOnlyList<IDeckCard> cards) { }

}

