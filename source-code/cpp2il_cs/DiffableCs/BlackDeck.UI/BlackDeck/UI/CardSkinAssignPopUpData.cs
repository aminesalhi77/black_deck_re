namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinAssignPopUpData : WindowData
{
	[CompilerGenerated]
	private readonly IDeckCard <DeckCard>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IConfigCardSkin <CardSkin>k__BackingField; //Field offset: 0x18

	public IConfigCardSkin CardSkin
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDeckCard DeckCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CardSkinAssignPopUpData(IDeckCard deckCard, IConfigCardSkin cardSkin) { }

	[CompilerGenerated]
	public IConfigCardSkin get_CardSkin() { }

	[CompilerGenerated]
	public IDeckCard get_DeckCard() { }

}

