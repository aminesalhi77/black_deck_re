namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardSkinOfferPanel : BaseOfferPanel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public CardSkinOfferPanel <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IConfigCardSkin skinConfig; //Field offset: 0x18
		[Nullable(0)]
		public IDataModelItem firstReward; //Field offset: 0x20

		public <>c__DisplayClass23_0() { }

		internal void <Setup>b__0() { }

		[NullableContext(0)]
		internal bool <Setup>b__1(IDataModelItem r) { }

	}

	[SerializeField]
	private Image bgImage; //Field offset: 0xB8
	[SerializeField]
	private CardSkinNamePanel namePanel; //Field offset: 0xC0
	[SerializeField]
	private CardSkinItem cardSkinItem; //Field offset: 0xC8
	[SerializeField]
	private Transform rewardsRoot; //Field offset: 0xD0
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0xD8
	[SerializeField]
	private GameObject saleState; //Field offset: 0xE0
	[SerializeField]
	private TMP_Text oldPriceText; //Field offset: 0xE8
	[SerializeField]
	private TMP_Text saleText; //Field offset: 0xF0
	[SerializeField]
	private GameObject inStockState; //Field offset: 0xF8
	[SerializeField]
	private TMP_Text inStockText; //Field offset: 0x100
	[SerializeField]
	private GameObject timerState; //Field offset: 0x108
	[SerializeField]
	private RectTransform buyButtonTransform; //Field offset: 0x110
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x118
	[SerializeField]
	private float buyButtonDefaultY; //Field offset: 0x120
	[SerializeField]
	private float buyButtonCentredY; //Field offset: 0x124
	private IFeatureTimer _featureTimer; //Field offset: 0x128
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x130
	private readonly List<OfferItem> _rewards; //Field offset: 0x138
	private IEventTime _eventTime; //Field offset: 0x140
	private bool _isInStock; //Field offset: 0x148
	private bool _isTimerState; //Field offset: 0x149
	private IAssets _assets; //Field offset: 0x150

	public CardSkinOfferPanel() { }

	private void CardSkinItemButtonAction(IConfigCardSkin configCardSkin) { }

	public void OnBuyTap() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	private void UpdateStockState() { }

	private void UpdateTimer() { }

	private void UpdateTimerState(IDataOfferActive progress) { }

}

