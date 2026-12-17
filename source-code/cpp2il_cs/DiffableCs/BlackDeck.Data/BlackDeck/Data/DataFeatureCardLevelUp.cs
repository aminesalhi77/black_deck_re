namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureCardLevelUp : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		[NullableContext(0)]
		internal bool <GetCardExpForAfterBattle>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal bool <GetCardExpForCampaignStage>b__0(IDeckCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal bool <GetCardExpForDungeonStage>b__0(IDeckCard c) { }

	}

	private DataFeatureCardCollection _featureCardCollection; //Field offset: 0x20
	private DataFeatureCardLevelCap _featureCardLevelCap; //Field offset: 0x28

	public DataFeatureCardLevelUp() { }

	private int ExpSum(IDeckCard card, int level) { }

	public Dictionary<String, ICardLevelProgress> GetCardExpForAfterBattle(IDataCardUpgradeAfterBattleConfig upgradeAfterBattle, IGameTime gameTime, bool isWin, IReadOnlyList<String> cards) { }

	public Dictionary<String, ICardLevelProgress> GetCardExpForCampaignStage(int level, int difficulty, bool isWin, IReadOnlyList<String> cards, IGameTime gameTime, int countExpBunus = 1) { }

	public Dictionary<String, ICardLevelProgress> GetCardExpForDungeonStage(string eventId, int level, bool isWin, IReadOnlyList<String> cards, IGameTime gameTime, int countExpBunus = 1) { }

	public ICardLevelProgress GetCardLevelProgress(int totalExp, IDeckCard card) { }

	public ICardLevelProgress GetCardLevelProgress(IDeckCard card, int craftedExp) { }

	public int GetCardTotalExp(IDeckCard card) { }

	public IExpCard GetExpCard(ResourceType resource, int amount) { }

	public int GetExpFromSacrificeCard(IDeckCard upgradeCard, ICardBase sacrificeCard) { }

	public int GetExpFromSacrificeResource(IDeckCard upgradeCard, ResourceType resource) { }

	public int GetLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards) { }

	public ResourceType GetLevelUpPriceResourceType() { }

	private bool IsXpBoost(IGameTime time) { }

	internal virtual void OnInitialize(IDataContext context) { }

}

