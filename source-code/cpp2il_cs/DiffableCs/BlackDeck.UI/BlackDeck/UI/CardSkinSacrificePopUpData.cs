namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class CardSkinSacrificePopUpData : WindowData
{
	[CompilerGenerated]
	private readonly IDeckCard <DeckCard>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Action <Callback>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsDontShowSacrificeCardSkins>k__BackingField; //Field offset: 0x20

	public Action Callback
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDeckCard DeckCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsDontShowSacrificeCardSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CardSkinSacrificePopUpData(IDeckCard deckCard, Action callback, bool isDontShowSacrificeCardSkins) { }

	[CompilerGenerated]
	public Action get_Callback() { }

	[CompilerGenerated]
	public IDeckCard get_DeckCard() { }

	[CompilerGenerated]
	public bool get_IsDontShowSacrificeCardSkins() { }

}

