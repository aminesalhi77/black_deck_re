namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MainMenuOfferItem : PoolElement
{
	[SerializeField]
	private TextMeshProUGUI timerText; //Field offset: 0x50
	[SerializeField]
	private DownloadImage iconBack; //Field offset: 0x58
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x60
	[SerializeField]
	private GameObject godFragmentState; //Field offset: 0x68
	[SerializeField]
	[Space]
	private ScaleAnim[] scaleAnims; //Field offset: 0x70
	[SerializeField]
	private RotationAnim rotationAnim; //Field offset: 0x78
	private IFeatureOffers _featureOffers; //Field offset: 0x80
	private IFeatureTimer _featureTimer; //Field offset: 0x88
	private IEventTime _eventTime; //Field offset: 0x90
	private IDataOfferActive _offerProgress; //Field offset: 0x98
	private IOfferConfig _offerConfig; //Field offset: 0xA0
	[Nullable(2)]
	private string _timerText; //Field offset: 0xA8

	public MainMenuOfferItem() { }

	public void OnClicked() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetEnableAllAnimations(bool isEnable) { }

	public void Setup(IDataOfferActive offer) { }

	private void UpdateUI() { }

}

