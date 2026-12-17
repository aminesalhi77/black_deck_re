namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardAttributePanel : MonoBehaviour
{
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x20
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x28
	[SerializeField]
	private List<StatPanel> attributes; //Field offset: 0x30
	private IFeatureLevelUpEquipment _featureLevelUpEquipment; //Field offset: 0x38
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x40
	private IDeckCard _deckCard; //Field offset: 0x48
	private IDataModelEquipment _equipment; //Field offset: 0x50

	public CardAttributePanel() { }

	private void OnEquipmentUpgradedHandler(IDeckCard card, bool isUpdateAutoEquipDeck) { }

	public void ResetElement() { }

	private void SetStatPanel(StatPanel statPanel, string attributeName, string from, string to) { }

	public void Setup(IDataModelEquipment equipment, IDeckCard deckCard) { }

	private void UpdateAttributes() { }

	private void UpdateCriticalChanceAttribute(IDeckCard deckCardNext) { }

	private void UpdateCriticalChanceText(float from, float to = 0) { }

	private void UpdateCriticalDamageAttribute(IDeckCard deckCardNext) { }

	private void UpdateCriticalDamageText(float from, float to = 0) { }

	private void UpdateStrengthAttribute(IDeckCard deckCardNext) { }

	private void UpdateStrengthText(string from, string to = null) { }

}

