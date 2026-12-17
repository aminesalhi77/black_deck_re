namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinInspectPanel : PoolElement
{
	[SerializeField]
	private CardSkinInspectStatsPanel inspectStatsPanel; //Field offset: 0x50
	[SerializeField]
	[Space]
	private GameObject highlightState; //Field offset: 0x58
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x60

	public CardSkinInspectPanel() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetupDefaultSkinPanel(IDeckCard deckCard, CardSkinState skinState) { }

	public void SetupSimpleSkinState(IDeckCard deckCard, NetworkPlayerDeckCardSkin playerDeckCardSkin) { }

	public void SetupSkinPanel(IDeckCard deckCard, IConfigCardSkin skinConfig, CardSkinState skinState) { }

}

