namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardUIUpgradeArtifactsItem : PoolElement
{
	[SerializeField]
	private StarsPanel starsPanel; //Field offset: 0x50
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x58
	[SerializeField]
	[Space]
	private DownloadImage cardIcon; //Field offset: 0x60
	[SerializeField]
	private PanelCardRarity panelCardRarity; //Field offset: 0x68
	[SerializeField]
	private ArtifactsPictogram artifactsPictogram; //Field offset: 0x70
	private ICardLevelProgress _cardLevelProgress; //Field offset: 0x78
	private IDeckCard _deckCard; //Field offset: 0x80

	public CardUIUpgradeArtifactsItem() { }

	[CompilerGenerated]
	[NullableContext(2)]
	private IBaseWindow <OnClickHandler>b__9_0() { }

	public void OnClickHandler() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard) { }

}

