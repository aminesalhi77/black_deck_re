namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardUIUpgradeAfterBattle : PoolElement
{
	[SerializeField]
	private TMP_Text addExpText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text maxLevelText; //Field offset: 0x58
	[SerializeField]
	private StarsPanel starsPanel; //Field offset: 0x60
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x68
	[SerializeField]
	private ExpProgressPanel levelProgressSlider; //Field offset: 0x70
	[SerializeField]
	private TMP_Text levelUpText; //Field offset: 0x78
	[SerializeField]
	private ParticlePlay levelUpFX; //Field offset: 0x80
	[SerializeField]
	[Space]
	private CardFakeUI card; //Field offset: 0x88
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x90
	[SerializeField]
	private GameObject damageState; //Field offset: 0x98
	[SerializeField]
	private Slider damageSlider; //Field offset: 0xA0
	[SerializeField]
	private TMP_Text damageText; //Field offset: 0xA8
	private ICardLevelProgress _cardLevelProgress; //Field offset: 0xB0
	private IDeckCard _deckCard; //Field offset: 0xB8
	private bool _isSetUp; //Field offset: 0xC0
	private int _cardRank; //Field offset: 0xC4
	private int _maxLevel; //Field offset: 0xC8
	private Sequence _sequence; //Field offset: 0xD0

	public CardUIUpgradeAfterBattle() { }

	[CompilerGenerated]
	private void <AddLevelUpFX>b__21_0() { }

	private void AddLevelUpFX(Sequence parentSequence) { }

	public void OnTap() { }

	public void PlayAddExpAnimations(float delay) { }

	public virtual void ResetElement() { }

	private void SetMaxLevelState() { }

	public void Setup(IDeckCard deckCard, ICardLevelProgress cardProgress, int damageMax, bool isShowDamage) { }

}

