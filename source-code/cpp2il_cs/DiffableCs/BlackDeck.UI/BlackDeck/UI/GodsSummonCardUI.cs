namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsSummonCardUI : SummonCardBaseUI
{
	private const float GOD_SHARD_ICON_POS = 130; //Field offset: 0x0
	private const float BASE_CARD_SHARD_SIZE = 180; //Field offset: 0x0
	private const float SIMPLE_CARD_SHARD_SIZE = 380; //Field offset: 0x0
	private const float ALTAR_SHARD_ICON_POS = 160; //Field offset: 0x0
	[SerializeField]
	[Space]
	private AttackTypeIcon attackTypeIcon; //Field offset: 0xE0
	[SerializeField]
	[Space]
	private CanvasGroup mainCanvasGroup; //Field offset: 0xE8
	[SerializeField]
	[Space]
	private GameObject nameState; //Field offset: 0xF0
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0xF8
	[SerializeField]
	[Space]
	private CanvasGroup godCardLightGold; //Field offset: 0x100
	[SerializeField]
	private CanvasGroup altarCardLightGold; //Field offset: 0x108
	[SerializeField]
	[Space]
	private GameObject abilitiesIconBar; //Field offset: 0x110
	[SerializeField]
	private List<DownloadImage> abilitiesIcons; //Field offset: 0x118
	[SerializeField]
	private TMP_Text strengthText; //Field offset: 0x120
	[SerializeField]
	private GameObject newLabel; //Field offset: 0x128
	[SerializeField]
	[Space]
	private RectTransform shardIconRect; //Field offset: 0x130
	[SerializeField]
	private GodCardState godCardState; //Field offset: 0x138
	[SerializeField]
	private AltarCardState altarCardState; //Field offset: 0x140
	[SerializeField]
	[Space]
	private GameObject[] altarInactiveItems; //Field offset: 0x148
	[SerializeField]
	private Image godShadow; //Field offset: 0x150
	[SerializeField]
	private Image altarShadow; //Field offset: 0x158
	private IFeatureGods _featureGods; //Field offset: 0x160
	[Nullable(2)]
	private IConfigCard _cardConfig; //Field offset: 0x168
	[Nullable(2)]
	private IDeckCard _deckCard; //Field offset: 0x170
	private int _id; //Field offset: 0x178
	private bool _simpleIcon; //Field offset: 0x17C
	private bool _isMaxPreview; //Field offset: 0x17D
	private ISummonItem _summonItem; //Field offset: 0x180
	private SummonSnapScroll _scroll; //Field offset: 0x188
	private Tween _gateTween; //Field offset: 0x190

	public GodsSummonCardUI() { }

	[CompilerGenerated]
	private void <ShowBySummoningGate>g__Action|40_0() { }

	public void GoToObject() { }

	public virtual void HideBySummoningGate(bool fast = false) { }

	public virtual void OnCreate() { }

	public void OnInfoButtonClick() { }

	protected virtual bool RarityFrameVisible() { }

	public virtual void ResetElement() { }

	public virtual void SetActive(bool fast = false) { }

	private void SetCardName(string cardName, int amount, bool showShardIcon = false) { }

	public virtual void SetInactive(bool fast = false) { }

	private void Setup(IConfigCard cardConfig, int id = -1, SummonSnapScroll scroll = null, int amount = 0, bool simpleIcon = false) { }

	public virtual void Setup(ISummonItem summonItem, int id = -1, SummonSnapScroll scroll = null, bool isFoil = false, bool isLevelCapped = true, bool showUpgrade = false, bool showName = true, bool simpleIcon = false, bool isRarityLabel = false) { }

	private void SetupAbilitiesIcons(IReadOnlyList<IConfigAbilityBase> abilities) { }

	private void SetupAltarLight() { }

	private void SetupDeckCard(IDeckCard deckCard, int amount = 0) { }

	private void SetupGodLight() { }

	private void SetupGodShardItem(IConfigCard configCard, int amount, int id = -1, SummonSnapScroll scroll = null, bool _ = false, bool simpleIcon = false) { }

	protected virtual void SetupImage(string imageId) { }

	private void SetupResourcesItem(ResourceType resourceType, int amount, int id = -1, SummonSnapScroll scroll = null) { }

	public virtual void ShowBySummoningGate(bool isLight = true) { }

	public void ShowBySummoningResult() { }

	private void StopGateTween() { }

}

