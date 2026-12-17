namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CodexCardUI : CardBaseUI
{
	[SerializeField]
	[Space]
	private UnitTypeIcon unitTypeIcon; //Field offset: 0x90
	[SerializeField]
	private AttackTypeIcon attackTypeIcon; //Field offset: 0x98
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0xA0
	[SerializeField]
	[Space]
	private GameObject notFoundState; //Field offset: 0xA8
	[SerializeField]
	private GameObject rewardState; //Field offset: 0xB0
	[SerializeField]
	private ScaleAnim rewardScaleAnim; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private FoilCardIcon foilCardIcon; //Field offset: 0xC0
	[SerializeField]
	[Space]
	private CodexCardSkinInfoPanel cardSkinInfoPanel; //Field offset: 0xC8
	private IFeatureCodex _featureCodex; //Field offset: 0xD0
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0xD8
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0xE0
	private IDeckCard _deckCard; //Field offset: 0xE8
	private IConfigCard _cardConfig; //Field offset: 0xF0
	private bool _isSupportCardSkins; //Field offset: 0xF8

	public CodexCardUI() { }

	public virtual void OnCreate() { }

	public void OnTap() { }

	protected virtual bool RarityFrameVisible() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCard cardConfig) { }

	private void UpdateState() { }

}

