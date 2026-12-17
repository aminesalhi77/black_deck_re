namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsCardInfoPanel : PoolElement
{
	[SerializeField]
	private CardTitlePanel cardTitlePanel; //Field offset: 0x50
	[SerializeField]
	private UnitTypeIcon unitTypeIcon; //Field offset: 0x58
	[SerializeField]
	private GodCard godCard; //Field offset: 0x60
	[SerializeField]
	private GodStars stars; //Field offset: 0x68
	[SerializeField]
	private CardSkillsPanel upgradeSkillsPanel; //Field offset: 0x70
	[SerializeField]
	private CardInfoStatsPanel cardInfoStatsPanel; //Field offset: 0x78
	[SerializeField]
	private TMP_Text healthText; //Field offset: 0x80
	[SerializeField]
	private TMP_Text factorText; //Field offset: 0x88
	[SerializeField]
	private TMP_Text activeSkillLevelText; //Field offset: 0x90
	[SerializeField]
	private TMP_Text activeSkillText; //Field offset: 0x98
	[SerializeField]
	private GameObject godState; //Field offset: 0xA0
	[SerializeField]
	private GameObject altarState; //Field offset: 0xA8
	[SerializeField]
	private GameObject skillsState; //Field offset: 0xB0
	[SerializeField]
	private GameObject godGoodState; //Field offset: 0xB8
	[SerializeField]
	private GameObject godBadState; //Field offset: 0xC0
	[SerializeField]
	private RectTransform totalStatInfoTransform; //Field offset: 0xC8
	[SerializeField]
	private RectTransform infoButtonRect; //Field offset: 0xD0
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0xD8
	private IFeatureCardInfo _featureCardInfo; //Field offset: 0xE0
	private IDeckCard _deckCard; //Field offset: 0xE8
	private bool _isGod; //Field offset: 0xF0
	private IAbilitiesObjects _skillData; //Field offset: 0xF8
	private AbilitySlot _slotType; //Field offset: 0x100
	private int _level; //Field offset: 0x104
	private bool _isOneLevel; //Field offset: 0x108

	public GodsCardInfoPanel() { }

	private void OnCardChanged(IDeckCard deckCard, bool isUpdateAutoEquipDeck) { }

	public void OnCardIconTap() { }

	public virtual void OnCreate() { }

	public void OnInfoTap() { }

	public void OnTotalStatInfoShow() { }

	private void RefreshInfo() { }

	public virtual void ResetElement() { }

	public void SetAltarCurrentHealth(int altarCurrentHealth) { }

	public void Setup(IDeckCard deckCard, CardInfoViewMode viewMode) { }

}

