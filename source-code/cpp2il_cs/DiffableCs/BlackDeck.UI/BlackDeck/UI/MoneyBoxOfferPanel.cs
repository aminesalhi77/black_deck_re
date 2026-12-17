namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MoneyBoxOfferPanel : BaseOfferPanel
{
	private const string PiggyBankKey = "PiggyBank"; //Field offset: 0x0
	private const string PiggyBankIdString = "piggy_bank"; //Field offset: 0x0
	private const string FormatCoin = "<sprite name=Coin> {0}"; //Field offset: 0x0
	private const string FormatGem = "<sprite name=Gem> {0}"; //Field offset: 0x0
	private const string LoadingKey = "Windows.Offers.Loading"; //Field offset: 0x0
	[CompilerGenerated]
	private Action OnCloseOffer; //Field offset: 0xB8
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0xC8
	[SerializeField]
	private UIGradient background; //Field offset: 0xD0
	[SerializeField]
	private MoneyBoxProgressBar progressBar; //Field offset: 0xD8
	[SerializeField]
	private GameObject timerState; //Field offset: 0xE0
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0xE8
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0xF0
	[SerializeField]
	private GameObject saleState; //Field offset: 0xF8
	[SerializeField]
	private TMP_Text oldPriceText; //Field offset: 0x100
	[SerializeField]
	private TMP_Text saleText; //Field offset: 0x108
	[SerializeField]
	private GameObject buyButtonActiveState; //Field offset: 0x110
	[SerializeField]
	private GameObject buyButtonInactiveState; //Field offset: 0x118
	private IFeatureIAP _featureIAP; //Field offset: 0x120
	private IFeatureTimer _featureTimer; //Field offset: 0x128
	private IFeatureMoneyBox _featureMoneyBox; //Field offset: 0x130
	private IEventTime _eventTime; //Field offset: 0x138
	private bool _isActive; //Field offset: 0x140

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public MoneyBoxOfferPanel() { }

	[CompilerGenerated]
	public void add_OnCloseOffer(Action value) { }

	public void OnBuyTap() { }

	[CompilerGenerated]
	public void remove_OnCloseOffer(Action value) { }

	public virtual void ResetElement() { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	private void ShowInfo(RectTransform rect, string id) { }

	private void UpdateTimer() { }

}

