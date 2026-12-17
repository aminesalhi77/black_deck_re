namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinBigItem : BaseElement
{
	[SerializeField]
	private DownloadImage skinImage; //Field offset: 0x30
	[SerializeField]
	[Space]
	private Image borderRarityImage; //Field offset: 0x38
	[SerializeField]
	private Image hangerImage; //Field offset: 0x40
	[SerializeField]
	private Image glowImage; //Field offset: 0x48
	[SerializeField]
	[Space]
	private TMP_Text rarityText; //Field offset: 0x50
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x58
	private IConfigCardSkin _skinConfig; //Field offset: 0x60
	private ILocalization _localization; //Field offset: 0x68

	public CardSkinBigItem() { }

	public void OnCardTap() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCardSkin skinConfig) { }

	private void SetupColor(RarityType rarityType) { }

	private void SetupSkinSprite(string spriteId) { }

}

