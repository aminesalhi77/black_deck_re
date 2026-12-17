namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildShopElement : PoolElement
{
	private const string _priceFormat = "<sprite name={0}> {1}"; //Field offset: 0x0
	private const string _localizeWindowsKey = "Windows.Guilds.GuildShop."; //Field offset: 0x0
	[SerializeField]
	private GameItem gameItem; //Field offset: 0x50
	[SerializeField]
	[Space]
	private GameObject buyButtonState; //Field offset: 0x58
	[SerializeField]
	private GameObject claimFreeButtonState; //Field offset: 0x60
	[SerializeField]
	private GameObject levelLockButtonState; //Field offset: 0x68
	[SerializeField]
	private GameObject limitLockButtonState; //Field offset: 0x70
	[SerializeField]
	[Space]
	private RectTransform levelLockButtonRect; //Field offset: 0x78
	[SerializeField]
	[Space]
	private TMP_Text limitText; //Field offset: 0x80
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x88
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0x90
	[SerializeField]
	private TMP_Text resetTimerText; //Field offset: 0x98
	[SerializeField]
	[Space]
	private CanvasGroup lockCanvasGroup; //Field offset: 0xA0
	private IFeatureTimer _featureTimer; //Field offset: 0xA8
	private IFeatureGuilds _featureGuilds; //Field offset: 0xB0
	private GuildShopDynamicController _gridController; //Field offset: 0xB8
	private IConfigGuildShopSlot _configGuildShopSlot; //Field offset: 0xC0
	private IDataModelItem _lootItem; //Field offset: 0xC8
	private GuildShopConfirmPurchasePopUp _popUp; //Field offset: 0xD0

	public GuildShopElement() { }

	public void BuyButtonOnClick() { }

	public virtual void OnCreate() { }

	private void OnTimerUpdated() { }

	public virtual void ResetElement() { }

	public void Setup(GuildShopDynamicController controller) { }

}

