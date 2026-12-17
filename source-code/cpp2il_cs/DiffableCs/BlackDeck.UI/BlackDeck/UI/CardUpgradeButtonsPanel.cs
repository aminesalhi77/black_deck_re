namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardUpgradeButtonsPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		[Nullable(0)]
		public IDeckCard deckCard; //Field offset: 0x10

		public <>c__DisplayClass50_0() { }

		[NullableContext(0)]
		internal bool <IsLockEquipState>b__0(string t) { }

	}

	[SerializeField]
	private GameObject levelUpButton; //Field offset: 0x30
	[SerializeField]
	private GameObject evolveButton; //Field offset: 0x38
	[SerializeField]
	private GameObject ascensionButton; //Field offset: 0x40
	[SerializeField]
	private GameObject equipButton; //Field offset: 0x48
	[SerializeField]
	private GameObject unEquipButton; //Field offset: 0x50
	[SerializeField]
	private GameObject makeFoilButton; //Field offset: 0x58
	[SerializeField]
	private GameObject promoteButton; //Field offset: 0x60
	[SerializeField]
	private GameObject traitButtonState; //Field offset: 0x68
	[SerializeField]
	[Space]
	private GameObject levelUpLockedButton; //Field offset: 0x70
	[SerializeField]
	private GameObject evolveLockedButton; //Field offset: 0x78
	[SerializeField]
	private GameObject ascensionLockedButton; //Field offset: 0x80
	[SerializeField]
	private GameObject equipLockedButton; //Field offset: 0x88
	[SerializeField]
	private GameObject unEquipLockedButton; //Field offset: 0x90
	[SerializeField]
	private GameObject makeFoilLockedButton; //Field offset: 0x98
	[SerializeField]
	[Space]
	private TMP_Text levelUpLockedText; //Field offset: 0xA0
	[SerializeField]
	private TMP_Text evolveLockedText; //Field offset: 0xA8
	[SerializeField]
	private TMP_Text ascensionLockedText; //Field offset: 0xB0
	[SerializeField]
	private TMP_Text makeFoilLockedText; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private GameObject unEquipNormalState; //Field offset: 0xC0
	[SerializeField]
	private RectTransform unEquipLockSparingPit; //Field offset: 0xC8
	[SerializeField]
	private RectTransform evolveLockSparingPit; //Field offset: 0xD0
	[SerializeField]
	private RectTransform levelUpLockSparingPit; //Field offset: 0xD8
	[SerializeField]
	[Space]
	private GameObject levelUpNotification; //Field offset: 0xE0
	[SerializeField]
	private GameObject promoteNotification; //Field offset: 0xE8
	[SerializeField]
	private GameObject ascensionNotification; //Field offset: 0xF0
	[SerializeField]
	private GameObject evolveNotification; //Field offset: 0xF8
	[SerializeField]
	private GameObject foilNotification; //Field offset: 0x100
	[SerializeField]
	private GameObject traitNotification; //Field offset: 0x108
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x110
	private IFeatureFoil _featureFoil; //Field offset: 0x118
	private IFeatureCardAscension _featureCardAscension; //Field offset: 0x120
	private IFeatureCardEvolve _featureCardEvolve; //Field offset: 0x128
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x130
	private IFeatureGods _featureGods; //Field offset: 0x138
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x140
	private IFeatureCardTraits _featureCardTraits; //Field offset: 0x148
	private IFeatureRank _featureRank; //Field offset: 0x150
	private bool _isGods; //Field offset: 0x158
	private bool _isLevelUpLock; //Field offset: 0x159
	private bool _isEvolveLock; //Field offset: 0x15A
	private IRankLock _levelUpLockRank; //Field offset: 0x160
	private IRankLock _evolveLockRank; //Field offset: 0x168
	private IRankLock _ascendLockRank; //Field offset: 0x170
	private IRankLock _foilLockRank; //Field offset: 0x178
	private bool _isLockSparringPit; //Field offset: 0x180
	private bool _isEquipLockFaction; //Field offset: 0x181
	private bool _isEquipLockHero; //Field offset: 0x182

	public CardUpgradeButtonsPanel() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <Setup>b__49_0(ICardBase card) { }

	public void EvolveLockSparingPitClick() { }

	private bool IsLockEquipState(IDeckCard deckCard, bool checkEquipHero, IReadOnlyList<String> checkEquipTags) { }

	private bool IsLockUnEquipState(IDeckCard deckCard, bool checkUnEquipHero) { }

	public void LevelUpLockSparingPitClick() { }

	public void OnAscensionLockedButtonClicked() { }

	public virtual void OnCreate() { }

	public void OnEquipLockedButtonClicked() { }

	public void OnEvolveLockedButtonClicked() { }

	public void OnLevelUpLockedButtonClicked() { }

	public void OnMakeFoilLockedButtonClicked() { }

	public void OnUnEquipLockedButtonClicked() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard, bool checkEquipHero, bool checkUnEquipHero, IReadOnlyList<String> checkEquipTags) { }

	public void UnEquipLockSparingPitClick() { }

}

