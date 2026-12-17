namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionCard : GuildWarBastionBaseCard
{
	[SerializeField]
	private Image heroFrame; //Field offset: 0x60

	public GuildWarBastionCard() { }

	public virtual void Setup(IDeckCard deckCard) { }

}

