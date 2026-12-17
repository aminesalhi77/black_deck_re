namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class OfferDynamicPanel : PoolElement
{
	[CompilerGenerated]
	private Action OnCloseOffer; //Field offset: 0x50
	[SerializeField]
	private GameObject offerState; //Field offset: 0x58
	[SerializeField]
	private GameObject doubleOfferState; //Field offset: 0x60
	[SerializeField]
	private GameObject chainOfferState; //Field offset: 0x68
	[SerializeField]
	private GameObject calendarOfferState; //Field offset: 0x70
	[SerializeField]
	private GameObject multiOfferState; //Field offset: 0x78
	[SerializeField]
	private GameObject noAdsOfferState; //Field offset: 0x80
	[SerializeField]
	private OfferPanel offerPanel; //Field offset: 0x88
	[SerializeField]
	private DoubleOfferPanel doubleOfferPanel; //Field offset: 0x90
	[SerializeField]
	private ChainOfferPanel chainOfferPanel; //Field offset: 0x98
	[SerializeField]
	private CalendarOfferPanel calendarOfferPanel; //Field offset: 0xA0
	[SerializeField]
	private MultiOfferPanel multiOfferPanel; //Field offset: 0xA8
	[SerializeField]
	private NoAdsOfferPanel noAdsOfferPanel; //Field offset: 0xB0
	[SerializeField]
	private MoneyBoxOfferPanel moneyBoxOfferPanel; //Field offset: 0xB8
	[SerializeField]
	private BattlePassOfferPanel premiumBattlePassOfferPanel; //Field offset: 0xC0
	[SerializeField]
	private BattlePassOfferPanel defaultBattlePassOfferPanel; //Field offset: 0xC8
	[SerializeField]
	private ProgressionOfferPanel progressionOfferPanel; //Field offset: 0xD0
	[SerializeField]
	private GrowthFundOfferPanel growthFundOfferPanel; //Field offset: 0xD8
	private IFeatureOffers _featureOffers; //Field offset: 0xE0
	private IDataOfferActive _progress; //Field offset: 0xE8
	private SourceType _source; //Field offset: 0xF0
	private IOfferConfig _config; //Field offset: 0xF8
	private Vector2 _defaultRectSize; //Field offset: 0x100

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	[Nullable(2)]
	public string OfferId
	{
		[NullableContext(2)]
		 get { } //Length: 172
	}

	public OfferDynamicPanel() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetActiveOfferHeight>b__31_0(BaseOfferPanel r) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <UpdateActiveOffers>b__32_0(IDataOfferActive o) { }

	[CompilerGenerated]
	public void add_OnCloseOffer(Action value) { }

	[NullableContext(2)]
	public string get_OfferId() { }

	public float GetActiveOfferHeight() { }

	private void OnClose() { }

	public virtual void OnCreate() { }

	public void Refresh() { }

	[CompilerGenerated]
	public void remove_OnCloseOffer(Action value) { }

	public virtual void ResetElement() { }

	public void Setup(IDataOfferActive progress, SourceType source) { }

	private void UpdateActiveOffers() { }

}

