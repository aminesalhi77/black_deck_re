namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FuseTabContent : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		[Nullable(0)]
		public IDeckCard card; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		[NullableContext(0)]
		internal bool <OnCurrentCardChanged>b__0(IConfigFuseCard x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		[Nullable(0)]
		public IConfigCard card; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		internal void <MainFuseButtonClick>b__1() { }

	}

	[SerializeField]
	private SummonSnapScroll summonSnapScroll; //Field offset: 0x30
	[SerializeField]
	[Space]
	private List<FuseSubCard> fuseSubCards; //Field offset: 0x38
	[SerializeField]
	[Space]
	private SwapStateButton fuseButton; //Field offset: 0x40
	[SerializeField]
	private GameObject limitedTimeState; //Field offset: 0x48
	[SerializeField]
	[Space]
	private List<FuseSubCard> fuseSubSlots; //Field offset: 0x50
	[SerializeField]
	private GameObject fuseSubSlotsRoot; //Field offset: 0x58
	[SerializeField]
	[Space]
	private SwapStateButton subFuseButton; //Field offset: 0x60
	[SerializeField]
	private RectTransform triangle; //Field offset: 0x68
	[SerializeField]
	[Space]
	private CanvasGroup limitedCanvasGroup; //Field offset: 0x70
	[SerializeField]
	private GameObject limitPanelRoot; //Field offset: 0x78
	[SerializeField]
	private TextMeshProUGUI limitText; //Field offset: 0x80
	private IFeatureAlerts _featureAlerts; //Field offset: 0x88
	private IFeatureFuse _featureFuse; //Field offset: 0x90
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x98
	private List<IConfigCard> _configsFuseCards; //Field offset: 0xA0
	private IReadOnlyList<IConfigFuseCard> _fuseCards; //Field offset: 0xA8
	private IConfigFuseCard _mainFuseSelect; //Field offset: 0xB0
	private FuseSubCard _selected; //Field offset: 0xB8
	private int _id; //Field offset: 0xC0
	private UniTask _fuse; //Field offset: 0xC8
	private Tween _fadetweenTween; //Field offset: 0xD8

	public FuseTabContent() { }

	[CompilerGenerated]
	internal static void <MainFuseButtonClick>g__Action|28_0(IConfigCard card) { }

	[CompilerGenerated]
	private void <SubFuseButtonCLick>g__Action|29_0() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <UpdateCardsHandler>b__27_0(IConfigFuseCard mainFuse) { }

	public void MainFuseButtonClick() { }

	public virtual void OnCreate() { }

	private void OnCurrentCardChanged(int id) { }

	private void OnFuseRefreshed() { }

	private void OnSelectedCardChanged(string mainFuseId, int slotIndex, string cardFullId) { }

	private void OnSelectSubFuse(FuseSubCard selected) { }

	private void RefreshElement() { }

	public virtual void ResetElement() { }

	public void Setup() { }

	public void SubFuseButtonCLick() { }

	private void UpdateCardsHandler() { }

	private void UpdateSubFuseCardSlots() { }

	private void UpdateTrianglePosition() { }

}

