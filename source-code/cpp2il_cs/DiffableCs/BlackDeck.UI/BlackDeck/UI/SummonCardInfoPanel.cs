namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonCardInfoPanel : BaseElement
{
	[Nullable(2)]
	[SerializeField]
	private GameObject newLabelState; //Field offset: 0x30
	[SerializeField]
	private RectTransform starsRect; //Field offset: 0x38
	[SerializeField]
	private TMP_Text cardNameText; //Field offset: 0x40
	[SerializeField]
	private RarityLabelPanel rarityLabelPanel; //Field offset: 0x48
	[Nullable(2)]
	[SerializeField]
	private CardStarController _cardStarController; //Field offset: 0x50
	private IFeatureTimer _featureTimer; //Field offset: 0x58
	private bool _isUsingCustomStarController; //Field offset: 0x60

	public SummonCardInfoPanel() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCard configCard, bool isRarityLabel) { }

	public void SetupStars(int rarity, int maxRarity = 6) { }

}

