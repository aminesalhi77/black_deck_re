namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionBaseCard : PoolElement
{
	[SerializeField]
	private DownloadImage cardImage; //Field offset: 0x50
	private IFeatureGods _featureGods; //Field offset: 0x58

	public GuildWarBastionBaseCard() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public override void Setup(IDeckCard deckCard) { }

}

