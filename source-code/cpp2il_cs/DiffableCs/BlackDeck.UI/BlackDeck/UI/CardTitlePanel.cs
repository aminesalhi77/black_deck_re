namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardTitlePanel : BaseElement
{
	[SerializeField]
	private GameObject nameState; //Field offset: 0x30
	[SerializeField]
	private GameObject nameFoilState; //Field offset: 0x38
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x40
	[SerializeField]
	private TMP_Text nameFoilText; //Field offset: 0x48
	[SerializeField]
	private AttackTypeIcon attackTypeIcon; //Field offset: 0x50
	[SerializeField]
	private AttackTypeInfoElement attackTypeInfoElement; //Field offset: 0x58
	[SerializeField]
	private AttackTypeIcon attackTypeFoilIcon; //Field offset: 0x60
	[SerializeField]
	private AttackTypeInfoElement attackTypeFoilInfoElement; //Field offset: 0x68
	[SerializeField]
	private FractionIcon fractionIcon; //Field offset: 0x70
	private IDeckCard _cardData; //Field offset: 0x78
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x80

	public CardTitlePanel() { }

	public virtual void ResetElement() { }

	public void Setup(IFeatureCardCollection featureCardCollection, IDeckCard cardData) { }

	public void UpdateInfo() { }

}

