namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinsInspectPopUpData : WindowData
{
	[CompilerGenerated]
	private readonly IDeckCard <DeckCard>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CardSkinsInspectMode <CardSkinsInspectMode>k__BackingField; //Field offset: 0x18

	public CardSkinsInspectMode CardSkinsInspectMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDeckCard DeckCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CardSkinsInspectPopUpData(IDeckCard deckCard, CardSkinsInspectMode cardSkinsInspectMode) { }

	[CompilerGenerated]
	public CardSkinsInspectMode get_CardSkinsInspectMode() { }

	[CompilerGenerated]
	public IDeckCard get_DeckCard() { }

}

