namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinItem : PoolElement
{
	[SerializeField]
	private DefaultButton button; //Field offset: 0x50
	[SerializeField]
	[Space]
	private DownloadImage skinImage; //Field offset: 0x58
	[SerializeField]
	[Space]
	private GameObject gemAlertState; //Field offset: 0x60
	[SerializeField]
	private Image borderRarityImage; //Field offset: 0x68
	[SerializeField]
	private Image hangerImage; //Field offset: 0x70
	[SerializeField]
	private Image glowImage; //Field offset: 0x78
	[SerializeField]
	[Space]
	private TMP_Text levelText; //Field offset: 0x80
	[Nullable(2)]
	private Action _buttonAction; //Field offset: 0x88
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x90

	public CardSkinItem() { }

	public void CleanLevel() { }

	public void OnButtonTap() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	private void SetupButton(Action buttonAction = null) { }

	private void SetupColor(RarityType rarityType, bool isGlowEnabled) { }

	public void SetupDefaultState(IDeckCard deckCard, bool isCodexReward, Action buttonAction = null) { }

	private void SetupSkinSprite(string spriteId) { }

	public void SetupSkinState(IConfigCardSkin skinConfig, bool isGlowEnabled, Action buttonAction = null) { }

	public void UpdateLevel(int level) { }

}

