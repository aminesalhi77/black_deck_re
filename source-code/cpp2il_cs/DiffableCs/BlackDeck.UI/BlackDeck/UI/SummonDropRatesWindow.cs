namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonDropRatesWindow : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<SummonRarityType, List`1<IDataSummonItem>>, SummonRarityType> <>9__24_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataSummonItem, SummonRarityType> <>9__24_2; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair`2<SummonRarityType, List`1<IDataSummonItem>>, SummonRarityType[]> <>9__24_1; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataSummonItem, SummonRarityType> <>9__25_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IGrouping`2<SummonRarityType, IDataSummonItem>, SummonRarityType> <>9__25_1; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IGrouping`2<SummonRarityType, IDataSummonItem>, List`1<IDataSummonItem>> <>9__25_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal SummonRarityType <CreateRarityBySummonRarityMap>b__24_0(KeyValuePair<SummonRarityType, List`1<IDataSummonItem>> item) { }

		[NullableContext(0)]
		internal SummonRarityType[] <CreateRarityBySummonRarityMap>b__24_1(KeyValuePair<SummonRarityType, List`1<IDataSummonItem>> item) { }

		[NullableContext(0)]
		internal SummonRarityType <CreateRarityBySummonRarityMap>b__24_2(IDataSummonItem i) { }

		[NullableContext(0)]
		internal SummonRarityType <CreateSummonByRarityMap>b__25_0(IDataSummonItem item) { }

		[NullableContext(0)]
		internal SummonRarityType <CreateSummonByRarityMap>b__25_1(IGrouping<SummonRarityType, IDataSummonItem> item) { }

		[NullableContext(0)]
		internal List<IDataSummonItem> <CreateSummonByRarityMap>b__25_2(IGrouping<SummonRarityType, IDataSummonItem> item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public SummonDropRateTitle panel; //Field offset: 0x10
		[Nullable(0)]
		public Func<DynamicElement`2<SummonDropRateCardUI, SummonDropRateDynamicController>, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		[NullableContext(0)]
		internal bool <OnPanelOpenChanged>b__0(DynamicElement<SummonDropRateCardUI, SummonDropRateDynamicController> dynamicElement) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public IEnumerator<SummonRarityType> enumerator; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		[NullableContext(0)]
		internal bool <GetGuaranteedSummonCount>b__0(IDataSummonItem i) { }

		[NullableContext(0)]
		internal bool <GetGuaranteedSummonCount>b__1(IDataSummonItem i) { }

	}

	[Header("SummonDropRatesWindow")]
	[SerializeField]
	private SummonDropRateGrid summonDropRateGrid; //Field offset: 0x118
	[SerializeField]
	private EffectScroll effectScroll; //Field offset: 0x120
	[SerializeField]
	private RectTransform scrollContent; //Field offset: 0x128
	[SerializeField]
	private DownloadImage chipIcon; //Field offset: 0x130
	[SerializeField]
	private TMP_Text guaranteedChanceText; //Field offset: 0x138
	private readonly List<SummonDropRateTitle> _titles; //Field offset: 0x140
	private readonly List<SummonDropRateContent> _contents; //Field offset: 0x148
	private IAssets _assets; //Field offset: 0x150
	private IUI _ui; //Field offset: 0x158
	private IModuleConfigCards _cardConfig; //Field offset: 0x160
	private IConfig _config; //Field offset: 0x168
	private IFeatureSummon _featureSummon; //Field offset: 0x170
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x178
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x180

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public SummonDropRatesWindow() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private SummonDropRateDynamicController <AddRarityGroup>b__19_0(IConfigCard card) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private IConfigCard <Setup>b__18_0(string cardId) { }

	private void AddRarityGroup(RarityType rarityType, SummonRarityType summonRarityType, float chance, bool isIncreasedChances, IList<IConfigCard> cards, bool isUnfolded) { }

	private Dictionary<SummonRarityType, Single> CreateChancesByRarityMap(string summonType) { }

	private static Dictionary<SummonRarityType, SummonRarityType[]> CreateRarityBySummonRarityMap(Dictionary<SummonRarityType, List`1<IDataSummonItem>> summonByRarityMap) { }

	private Dictionary<SummonRarityType, List`1<IDataSummonItem>> CreateSummonByRarityMap(IDataSummonPanelConfig summonTypeConfig) { }

	public virtual WindowType get_WindowType() { }

	private ValueTuple<Int32, Int32> GetGuaranteedSummonCount(string summonType, IReadOnlyList<IDataSummonItem> summonItems) { }

	public virtual void OnCreate() { }

	private void OnPanelOpenChanged(SummonDropRateTitle panel) { }

	private void OpenCardInfo(IConfigCard cardConfig) { }

	public virtual void ResetElement() { }

	public void Setup(string summonType) { }

	private void SetupPanel(SummonDropRateTitle title, RarityType rarityType, SummonRarityType summonRarityType, float chance, bool isIncreasedChances, bool isUnfolded, SummonDropRateContent content) { }

}

