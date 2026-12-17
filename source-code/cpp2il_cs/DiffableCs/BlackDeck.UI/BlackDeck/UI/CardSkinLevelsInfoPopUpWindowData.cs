namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinLevelsInfoPopUpWindowData : WindowData
{
	[CompilerGenerated]
	private readonly IDeckCard <DeckCard>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IConfigCardSkin <CardSkin>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsInfoState>k__BackingField; //Field offset: 0x20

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

	public bool IsInfoState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CardSkinLevelsInfoPopUpWindowData(IDeckCard deckCard, IConfigCardSkin cardSkin, bool isInfoState) { }

	[CompilerGenerated]
	public IConfigCardSkin get_CardSkin() { }

	[CompilerGenerated]
	public IDeckCard get_DeckCard() { }

	[CompilerGenerated]
	public bool get_IsInfoState() { }

}

