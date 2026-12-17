namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class OfferCardSkinState : BaseElement
{
	[SerializeField]
	private CardSkinNamePanel namePanel; //Field offset: 0x30
	[SerializeField]
	private CardSkinBigItem cardSkinBigItem; //Field offset: 0x38
	[SerializeField]
	[Space]
	private TMP_Text firstStatText; //Field offset: 0x40
	[SerializeField]
	private TMP_Text secondStatText; //Field offset: 0x48
	private ILocalization _localization; //Field offset: 0x50
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x58

	public OfferCardSkinState() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCardSkin skinConfig) { }

	private void SetupStatText(TMP_Text statText, AbilityStatsType statType, float statValue) { }

}

