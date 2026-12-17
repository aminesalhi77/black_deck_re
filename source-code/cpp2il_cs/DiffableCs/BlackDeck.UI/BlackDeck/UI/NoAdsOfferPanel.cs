namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class NoAdsOfferPanel : BaseOfferPanel
{
	private const string LoadingKey = "Windows.Offers.Loading"; //Field offset: 0x0
	[CompilerGenerated]
	private Action OnCloseOffer; //Field offset: 0xB8
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0xC8
	[SerializeField]
	[Space]
	private TMP_Text priceText; //Field offset: 0xD0
	[SerializeField]
	private GameObject saleState; //Field offset: 0xD8
	[SerializeField]
	private TMP_Text oldPriceText; //Field offset: 0xE0
	[SerializeField]
	private TMP_Text saleText; //Field offset: 0xE8
	[SerializeField]
	private GameObject buyState; //Field offset: 0xF0
	[SerializeField]
	private GameObject purchasedState; //Field offset: 0xF8
	[SerializeField]
	private GameObject disableState; //Field offset: 0x100
	[SerializeField]
	[Space]
	private ColorLineReward colorLineReward; //Field offset: 0x108
	[SerializeField]
	[Space]
	private GameObject colorState; //Field offset: 0x110
	[SerializeField]
	private GameObject gradientState; //Field offset: 0x118
	[SerializeField]
	private Image colorImage; //Field offset: 0x120
	[SerializeField]
	private UIGradient gradientImage; //Field offset: 0x128
	private IFeatureIAP _featureIAP; //Field offset: 0x130
	private IFeatureRewards _featureRewards; //Field offset: 0x138

	public event Action OnCloseOffer
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public NoAdsOfferPanel() { }

	[CompilerGenerated]
	public void add_OnCloseOffer(Action value) { }

	public void OnBuyTap() { }

	public virtual void OnCreate() { }

	[CompilerGenerated]
	public void remove_OnCloseOffer(Action value) { }

	public virtual void ResetElement() { }

	private void SetBuyState() { }

	private void SetPurchasedState() { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

	private void SetupColor() { }

}

