namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinsWindowData : WindowData
{
	[CompilerGenerated]
	private readonly IDeckCard <DeckCard>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<IConfigCardSkin> <CardSkinConfigs>k__BackingField; //Field offset: 0x18

	public IReadOnlyList<IConfigCardSkin> CardSkinConfigs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDeckCard DeckCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CardSkinsWindowData(IDeckCard deckCard, IReadOnlyList<IConfigCardSkin> cardSkinConfigs) { }

	[CompilerGenerated]
	public IReadOnlyList<IConfigCardSkin> get_CardSkinConfigs() { }

	[CompilerGenerated]
	public IDeckCard get_DeckCard() { }

}

