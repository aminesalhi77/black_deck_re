namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class StagePanelDungeon : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__25_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__29_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelItem, Boolean> <>9__29_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SetEnemiesCards>b__25_0(IDeckCard card) { }

		[NullableContext(0)]
		internal bool <SetPossibleLoot>b__29_0(IDataModelItem x) { }

		[NullableContext(0)]
		internal bool <SetPossibleLoot>b__29_1(IDataModelItem x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		[Nullable(0)]
		public string title; //Field offset: 0x10
		[Nullable(0)]
		public string textInfo; //Field offset: 0x18
		[Nullable(0)]
		public LevelSelectLoot obj; //Field offset: 0x20

		public <>c__DisplayClass36_0() { }

		internal void <AddPackItems>g__Action|0() { }

	}

	private const string Localization = "Windows.LevelSelect."; //Field offset: 0x0
	[SerializeField]
	[Space]
	private TMP_Text costText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text powerCount; //Field offset: 0x58
	[SerializeField]
	private TMP_Text stageName; //Field offset: 0x60
	[SerializeField]
	[Space]
	private GameObject block; //Field offset: 0x68
	[SerializeField]
	private GameObject fadeMask; //Field offset: 0x70
	[SerializeField]
	[Space]
	private DefaultButton button; //Field offset: 0x78
	[SerializeField]
	[Space]
	private RectTransform cardsRoot; //Field offset: 0x80
	[SerializeField]
	private GridLayoutGroup cardsGrid; //Field offset: 0x88
	[SerializeField]
	private RectTransform lootRoot; //Field offset: 0x90
	[SerializeField]
	[Space]
	private List<Image> panelBackground; //Field offset: 0x98
	[SerializeField]
	private List<Sprite> panelBackgroundImages; //Field offset: 0xA0
	[SerializeField]
	[Space]
	private GameObject selectedState; //Field offset: 0xA8
	[SerializeField]
	[Space]
	private GameObject debugInfoState; //Field offset: 0xB0
	[SerializeField]
	private TMP_Text enemyPowerDebugInfo; //Field offset: 0xB8
	private IFeatureResources _featureResources; //Field offset: 0xC0
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0xC8
	private IFeatureRewards _featureRewards; //Field offset: 0xD0
	private bool _isActive; //Field offset: 0xD8
	private Action _action; //Field offset: 0xE0
	private StageInfoCardUI _bossCardUI; //Field offset: 0xE8
	private readonly List<LevelSelectLoot> _items; //Field offset: 0xF0
	private bool _isSelected; //Field offset: 0xF8

	public StagePanelDungeon() { }

	private void AddPackItems(IReadOnlyList<IDataModelItem> items, ref int count, string spriteName, string dungeonId, int posId, Color color) { }

	private void AddPacksByRarity(IReadOnlyList<IDataModelItem> items, ref int count, string spriteName, string dungeonId, int posId) { }

	private void ClearBossCard() { }

	private void ClearItems() { }

	private int GetAccessoriesCode(IEnumerable<IDataModelItem> items) { }

	private LevelSelectLoot GetLevelSelectLootTypeUI(string tag, ref int count) { }

	private string GetLootAccessoriesSprite(IEnumerable<IDataModelItem> items) { }

	private string GetTooltipLocalizationKey(IEnumerable<IDataModelItem> items) { }

	private bool IsShowItem(IDataModelItem currencyItem) { }

	public void OnButtonClick() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetAction(Action action) { }

	private void SetActive() { }

	public void SetCost(ResourceType energy, int cost) { }

	public void SetEnemiesCards(List<IDeckCard> cards) { }

	private void SetInactive() { }

	public void SetLabel(string text) { }

	public void SetPossibleLoot(IReadOnlyList<IDataModelItem> currencyItems, Dictionary<ResourceType, ValueTuple`2<Int32, Int32>> currencyCounts, IReadOnlyList<IDataModelItem> equipmentItems, string dungeonId, int posId) { }

	public void SetSelected(bool isSelected) { }

	public void SetState(bool state) { }

	private void UpdateDebug(List<IDeckCard> cards) { }

}

