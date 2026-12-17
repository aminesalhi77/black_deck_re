namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardInfoPanel : PoolElement
{
	[CompilerGenerated]
	private static Action<IDeckCard> OnUpgradeSkills; //Field offset: 0x0
	private const float AutoEquipmentDuration = 0.3; //Field offset: 0x0
	[SerializeField]
	private DownloadImage cardIcon; //Field offset: 0x50
	[SerializeField]
	private CardTitlePanel cardTitlePanel; //Field offset: 0x58
	[SerializeField]
	private CardSkinNamePanel cardSkinNamePanel; //Field offset: 0x60
	[SerializeField]
	private CardSkinInfoPanel cardSkinInfoPanel; //Field offset: 0x68
	[SerializeField]
	private UnitTypeIcon unitTypeIcon; //Field offset: 0x70
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x78
	[SerializeField]
	private LevelPanel levelPanel; //Field offset: 0x80
	[SerializeField]
	private RarityPanel rarityPanel; //Field offset: 0x88
	[SerializeField]
	private InfoBlock infoBlock; //Field offset: 0x90
	[SerializeField]
	private CardInfoStatsPanel cardInfoStatsPanel; //Field offset: 0x98
	[SerializeField]
	private FractionIcon fractionIcon; //Field offset: 0xA0
	[SerializeField]
	private TraitIcon traitIcon; //Field offset: 0xA8
	[SerializeField]
	private DownloadImage classIcon; //Field offset: 0xB0
	[SerializeField]
	private InfoElement classInfoElement; //Field offset: 0xB8
	[SerializeField]
	private InfoElement traitInfoElement; //Field offset: 0xC0
	[SerializeField]
	private GameObject fractionIconState; //Field offset: 0xC8
	[SerializeField]
	private GameObject skillUpgradeButtonState; //Field offset: 0xD0
	[SerializeField]
	private GameObject skillUpgradeButtonLockState; //Field offset: 0xD8
	[SerializeField]
	private GameObject classState; //Field offset: 0xE0
	[SerializeField]
	private GameObject traitState; //Field offset: 0xE8
	[SerializeField]
	private GameObject traitLockState; //Field offset: 0xF0
	[SerializeField]
	private GameObject traitInfoState; //Field offset: 0xF8
	[SerializeField]
	private GameObject traitStarParticlesState; //Field offset: 0x100
	[SerializeField]
	private TMP_Text skillUpgradeLockedText; //Field offset: 0x108
	[SerializeField]
	private GameObject alertState; //Field offset: 0x110
	[SerializeField]
	private ScaleAnim alertScaleAnim; //Field offset: 0x118
	[SerializeField]
	private Image zoomImage; //Field offset: 0x120
	[SerializeField]
	[Space]
	private FoilCardIcon foilCardIcon; //Field offset: 0x128
	[SerializeField]
	private GameObject foilState; //Field offset: 0x130
	[SerializeField]
	[Space]
	private GameObject favoritePanel; //Field offset: 0x138
	[SerializeField]
	private SwapStateButton setFavoriteButton; //Field offset: 0x140
	[SerializeField]
	[Space]
	private TribeIcon tribeIcon; //Field offset: 0x148
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x150
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x158
	private IFeatureCodex _featureCodex; //Field offset: 0x160
	private IFeatureFoil _featureFoil; //Field offset: 0x168
	private IFeatureCardTraits _featureCardTraits; //Field offset: 0x170
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x178
	private IFeatureBattle _featureBattle; //Field offset: 0x180
	private IFeatureRank _featureRank; //Field offset: 0x188
	private IDeckCard _deckCard; //Field offset: 0x190
	private CardInfoViewMode _viewMode; //Field offset: 0x198
	private IRankLock _skillUpgradeLockRank; //Field offset: 0x1A0
	private bool _isShowRewardState; //Field offset: 0x1A8
	private bool _isSupportFoil; //Field offset: 0x1A9
	private bool _isSupportSkins; //Field offset: 0x1AA
	private Tween _strengthTween; //Field offset: 0x1B0
	private Tween _strengthFoilTween; //Field offset: 0x1B8
	private Tween _powerTween; //Field offset: 0x1C0

	public static event Action<IDeckCard> OnUpgradeSkills
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public CardInfoPanel() { }

	[CompilerGenerated]
	private void <StartAutoEquipmentAnimations>b__68_0() { }

	[CompilerGenerated]
	private void <StartAutoEquipmentAnimations>b__68_1() { }

	[CompilerGenerated]
	private void <StartAutoEquipmentAnimations>b__68_2() { }

	[CompilerGenerated]
	public static void add_OnUpgradeSkills(Action<IDeckCard> value) { }

	private void OnCardChanged(IDeckCard deckCard, bool isUpdateAutoEquipDeck) { }

	public void OnCardIconTap() { }

	public virtual void OnCreate() { }

	private void OnEquipUnEquipEquipmentChanged(IReadOnlyList<IDataModelEquipment> arg1, IReadOnlyList<IDataModelEquipment> arg2, string arg3, bool arg4, EquipUnEquipEquipmentEventSource source) { }

	public void OnSetFavoriteTap() { }

	public void OnSkillUpgradeLockedButtonClicked() { }

	public void OnTotalStatInfoShow() { }

	public void OnUpgradeSkillsTap() { }

	private void OpenCardBigIconPopUp() { }

	private void RefreshCardSkinInfo(bool isRewardState) { }

	private void RefreshInfo() { }

	[CompilerGenerated]
	public static void remove_OnUpgradeSkills(Action<IDeckCard> value) { }

	private void ResetAutoEquipmentAnimations() { }

	public virtual void ResetElement() { }

	public void SetShowRewardState(bool isShowRewardState) { }

	public void Setup(IDeckCard deckCard, CardInfoViewMode viewMode) { }

	private void StartAutoEquipmentAnimations() { }

	public void UpdateAutoEquip() { }

	private void UpdateFavoritePanel() { }

	public void UpdateUpgradeSkillsNotification() { }

}

