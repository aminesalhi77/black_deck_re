namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarVictoryDefeatCard : PoolElement
{
	[SerializeField]
	private DownloadImage cardIcon; //Field offset: 0x50
	[SerializeField]
	private Image heroFrameImage; //Field offset: 0x58
	[SerializeField]
	private GameObject isKilledState; //Field offset: 0x60
	[SerializeField]
	private TMP_Text pointsFromKill; //Field offset: 0x68
	private IDeckCard _deckCard; //Field offset: 0x70

	public GuildWarVictoryDefeatCard() { }

	public void OnClickHandler() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard, ICardLevelProgress cardProgress) { }

}

