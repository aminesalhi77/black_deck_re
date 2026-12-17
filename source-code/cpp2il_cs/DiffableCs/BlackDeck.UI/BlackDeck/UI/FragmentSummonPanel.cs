namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FragmentSummonPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<IConfigCard> <>9__24_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Int32, Int32> <>9__26_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <GetCardsConfigs>b__24_0(IConfigCard c1, IConfigCard c2) { }

		internal int <GetCardsGroupsByRank>b__26_0(int x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public int rank; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		[NullableContext(0)]
		internal bool <GetCardsGroupsByRank>b__1(IFragmentSummonCardConfig c) { }

	}

	[SerializeField]
	private RectTransform contentTransform; //Field offset: 0x30
	[SerializeField]
	private FragmentSummonDynamicGrid fragmentSummonGrid; //Field offset: 0x38
	[SerializeField]
	private FilterStateButton filterStateButton; //Field offset: 0x40
	[SerializeField]
	private FragmentSummonFilterCardPopUp filterCardPopUp; //Field offset: 0x48
	[SerializeField]
	private GameObject noItemsPanel; //Field offset: 0x50
	private IFragmentSummonConfig _fragmentSummonConfig; //Field offset: 0x58
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x60
	private Dictionary<Int32, IEnumerable`1<IFragmentSummonCardConfig>> _cardsGroup; //Field offset: 0x68
	private List<FragmentSummonDynamicGridController> _dynamicGridControllers; //Field offset: 0x70
	private IReadOnlyList<IFragmentSummonCardConfig> _cards; //Field offset: 0x78
	private List<IFragmentSummonCardConfig> _filtered; //Field offset: 0x80
	private List<IFragmentSummonCardConfig> _unlockedCards; //Field offset: 0x88
	private List<IFragmentSummonCardConfig> _completedCards; //Field offset: 0x90
	private List<IFragmentSummonCardConfig> _lockedCards; //Field offset: 0x98
	private readonly float _gridHeaderHeight; //Field offset: 0xA0
	private readonly float _gridBaseHeight; //Field offset: 0xA4
	private readonly int _gridConstraintCount; //Field offset: 0xA8

	public FragmentSummonPanel() { }

	private float CalculateGridElementHeight(int totalCardsCount) { }

	private void FilterChanged(FilterChanges changes) { }

	private List<IConfigCard> GetCardsConfigs(IEnumerable<IFragmentSummonCardConfig> cardsConfigsByRank) { }

	private void GetCardsGroupsByRank(IReadOnlyList<IFragmentSummonCardConfig> cards) { }

	public virtual void OnCreate() { }

	private void OnFilterPopUpClose() { }

	public void OnFilterTap() { }

	private void PrepareGridControllers() { }

	public void Refresh(string cardId) { }

	private void Refresh(FilterChanges changes) { }

	public virtual void ResetElement() { }

	public void Setup() { }

	private void SetupFilterButton() { }

}

