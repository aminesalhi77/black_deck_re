namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class BattlePassLootPopUp : BaseWindowWithData<BattlePassLootPopUpData>
{
	private const string localizationKey = "Windows.BattlePassWindow"; //Field offset: 0x0
	[SerializeField]
	private GameItemLabel lootLabel; //Field offset: 0x120
	[SerializeField]
	private RectTransform panelParent; //Field offset: 0x128
	[Header("Action panel")]
	[SerializeField]
	[Space]
	private GameObject levelLockButtonState; //Field offset: 0x130
	[SerializeField]
	private TMP_Text levelLockText; //Field offset: 0x138
	[SerializeField]
	private GameObject passLockButtonState; //Field offset: 0x140
	[Header("Ticket settings")]
	[SerializeField]
	[Space]
	private GameObject ticketButtonState; //Field offset: 0x148
	[SerializeField]
	private Sprite defaultPassSprite; //Field offset: 0x150
	[SerializeField]
	private Color defaultPassColor; //Field offset: 0x158
	[SerializeField]
	private Sprite premiumPassSprite; //Field offset: 0x168
	[SerializeField]
	private Color premiumPassColor; //Field offset: 0x170
	[SerializeField]
	private TMP_Text ticketText; //Field offset: 0x180
	[SerializeField]
	private Image ticketImage; //Field offset: 0x188
	[Header("VFX settings")]
	[SerializeField]
	[Space]
	private MinMaxGradient defaultGradient; //Field offset: 0x190
	[SerializeField]
	private MinMaxGradient premiumGradient; //Field offset: 0x1C8
	private ILocalization _localization; //Field offset: 0x200
	private IAssets _assets; //Field offset: 0x208
	private IUI _ui; //Field offset: 0x210
	private ILootPackages _lootPackages; //Field offset: 0x218
	private IModuleConfigCards _cards; //Field offset: 0x220
	private IFeatureBattlePass _featureBattlePass; //Field offset: 0x228
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0x230
	private IFeatureRewards _featureRewards; //Field offset: 0x238
	private PoolElement _contentPanel; //Field offset: 0x240

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public BattlePassLootPopUp() { }

	public virtual WindowType get_WindowType() { }

	private MinMaxGradient GetGradient() { }

	public virtual void OnCreate() { }

	public void OnGetClick() { }

	public void OnLockClick() { }

	protected virtual void OnOpen() { }

	public virtual void ResetElement() { }

	private void SetupCard() { }

	private void SetupItem() { }

	private void SetupPackage() { }

}

